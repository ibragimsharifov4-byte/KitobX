using Microsoft.AspNetCore.SignalR;
using WebApi.Hubs;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System.Text;

public class EventWorker(IServiceScopeFactory scopes, IConfiguration config, IHubContext<ChatHub> hub, ILogger<EventWorker> log) : BackgroundService
{
    public volatile bool Connected;
    const string Queue = "marketplace";
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (config["Broker:Host"] == null) return;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory { HostName = config["Broker:Host"]!, UserName = "kitobx", Password = config["Broker:Password"]!, AutomaticRecoveryEnabled = false };
                await using var connection = await factory.CreateConnectionAsync(ct);
                await using var channel = await connection.CreateChannelAsync(new CreateChannelOptions(true, true), ct);
                await channel.QueueDeclareAsync("failed", true, false, false, cancellationToken: ct);
                await channel.QueueDeclareAsync(Queue, true, false, false, new Dictionary<string, object?>
                {
                    ["x-queue-type"] = "quorum", ["x-delivery-limit"] = 5,
                    ["x-dead-letter-exchange"] = "", ["x-dead-letter-routing-key"] = "failed"
                }, cancellationToken: ct);
                Connected = true;
                while (!ct.IsCancellationRequested)
                {
                    using var scope = scopes.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<KitobXDbContext>();
                    await using var tx = await db.Database.BeginTransactionAsync(ct);
                    var ids = await db.Database.SqlQueryRaw<long>("SELECT id AS \"Value\" FROM marketplace_events WHERE sent IS NULL ORDER BY id LIMIT 30 FOR UPDATE SKIP LOCKED").ToListAsync(ct);
                    foreach (var id in ids)
                    {
                        await channel.BasicPublishAsync("", Queue, true, new BasicProperties { Persistent = true }, Encoding.UTF8.GetBytes(id.ToString()), ct);
                        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE marketplace_events SET sent=now() WHERE id={id}", ct);
                    }
                    await tx.CommitAsync(ct);
                    for (int i = 0; i < 40; i++)
                    {
                        var msg = await channel.BasicGetAsync(Queue, false, ct);
                        if (msg == null) break;
                        var eventId = long.Parse(Encoding.UTF8.GetString(msg.Body.Span));
                        await Handle(db, eventId, ct);
                        var recipient = await db.Database.SqlQuery<string>($"""
                            SELECT n."UserId" AS "Value" FROM marketplace_events e
                            JOIN "Notifications" n ON n."Id"=e.resource
                            WHERE e.id={eventId} AND e.kind='NotificationCreated'
                            """).SingleOrDefaultAsync(ct);
                        if (recipient != null) await hub.Clients.User(recipient).SendAsync("activity", ct);
                        await channel.BasicAckAsync(msg.DeliveryTag, false, ct);
                    }
                    await Task.Delay(1500, ct);
                }
            }
            catch (Exception e) when (!ct.IsCancellationRequested)
            {
                Connected = false;
                log.LogWarning("Event delivery paused {Reason}", e.GetType().Name);
                await Task.Delay(5000, ct);
            }
        }
    }

    public static Task<int> Handle(KitobXDbContext db, long id, CancellationToken ct) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            WITH event AS (
              UPDATE marketplace_events SET handled=now() WHERE id={id} AND handled IS NULL RETURNING kind,resource
            )
            INSERT INTO "Notifications" ("UserId","Text","CreatedAt","Type","IsRead")
            SELECT f."UserId", CASE WHEN e.kind='BookPriceChanged' THEN 'Цена снизилась · ' ELSE 'Снова доступна · ' END || b."Title", now(), 0, false
            FROM event e JOIN "Favorites" f ON f."BookListingId"=e.resource
            JOIN "BookListings" l ON l."Id"=e.resource JOIN "Books" b ON b."Id"=l."BookId"
            WHERE l."Status"=0 AND (e.kind='BookPriceChanged' OR (e.kind IN ('ReservationExpired','Released')
              AND NOT EXISTS (SELECT 1 FROM "Reservations" r WHERE r."ListingId"=e.resource AND r."ClosedAt" IS NULL AND r."ExpiresAt">now())))
            """, ct);
}
