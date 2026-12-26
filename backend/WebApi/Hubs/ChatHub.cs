using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Hubs;

[Authorize]
public class ChatHub(KitobXDbContext db) : Hub
{
    public async Task Typing(int id)
    {
        var now = DateTime.UtcNow;
        if (Context.Items.TryGetValue("last", out var value) && value is DateTime last && now < last.AddSeconds(2)) return;
        Context.Items["last"] = now;
        var ids = await db.ConversationParticipants.Where(x => x.ConversationId == id)
            .Select(x => x.UserId).ToListAsync(Context.ConnectionAborted);
        if (Context.UserIdentifier is string me && ids.Contains(me))
            await Clients.Users(ids.Where(x => x != me)).SendAsync("typing", id);
    }
}
