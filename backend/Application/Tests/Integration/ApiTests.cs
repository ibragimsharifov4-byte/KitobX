using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Domain.Entities;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;

public class TestHost : WebApplicationFactory<Program>, IAsyncLifetime
{
    readonly Testcontainers.PostgreSql.PostgreSqlContainer postgres =
        new Testcontainers.PostgreSql.PostgreSqlBuilder("postgres:17-alpine").WithDatabase("kitobx_tests").Build();
    public Task InitializeAsync() => postgres.StartAsync();
    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await postgres.DisposeAsync();
    }
    public const string Password = "QA-only-9!aB";
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", postgres.GetConnectionString());
        builder.UseSetting("Admin:Email", "admin@example.test");
        builder.UseSetting("Admin:Password", Password);
        builder.UseSetting("Jwt:Key", Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
        builder.UseSetting("Jwt:Issuer", "KitobXTests");
        builder.UseSetting("Jwt:Audience", "KitobXTests");
        builder.UseSetting("ApplyMigrations", "true");
    }
}

public class ApiTests(TestHost host) : IClassFixture<TestHost>
{
    static async Task<JsonElement> Data(HttpResponseMessage response)
    {
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(response.IsSuccessStatusCode && json.GetProperty("statusCode").GetInt32() < 400, json.GetProperty("message").GetString());
        return json.GetProperty("data");
    }

    async Task<HttpClient> Login(string? email = null)
    {
        var client = host.CreateClient();
        var password = TestHost.Password;
        if (email == null)
        {
            email = Guid.NewGuid() + "@example.test";
            await Data(await client.PostAsJsonAsync("/api/auth/register", new { email, password, fullName = "Reader" }));
        }
        var token = await Data(await client.PostAsJsonAsync("/api/auth/login", new { email, password }));
        client.DefaultRequestHeaders.Authorization = new("Bearer", token.GetString());
        return client;
    }

    [Fact]
    public async Task ProfileAndDashboardPermissions()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.CreateClient().GetAsync("/api/community/me")).StatusCode);
        using var reader = await Login();
        await Data(await reader.GetAsync("/api/community/me"));
        Assert.Equal(HttpStatusCode.Forbidden, (await reader.GetAsync("/api/community/admin")).StatusCode);
        using var admin = await Login("admin@example.test");
        await Data(await admin.GetAsync("/api/community/admin"));
    }

    [Fact]
    public async Task RecoveryRejectsInvalidToken()
    {
        var res = await host.CreateClient().PostAsJsonAsync("/api/auth/reset-password", new { userId = "missing", code = "invalid", password = TestHost.Password });
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, json.GetProperty("statusCode").GetInt32());
    }

    [Fact]
    public async Task PagingAndVersioning()
    {
        using var client = host.CreateClient();
        var page = await Data(await client.GetAsync("/api/v1/booklistings/page?search=test&sort=popular"));
        Assert.Equal(20, page.GetProperty("pageSize").GetInt32());
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/books/page?pageSize=101")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/swagger/v1/swagger.json")).StatusCode);
        using var admin = await Login("admin@example.test");
        await Data(await admin.GetAsync("/api/v1/community/admin/page"));
        await Data(await admin.GetAsync("/api/v1/community/activity"));
        await Data(await admin.GetAsync("/api/v1/handovers/page"));
    }

    [Fact]
    public async Task BrowserSessionRequiresHeaderAndLogoutClearsCookie()
    {
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Add("X-KitobX","browser");
        var result = await Data(await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@example.test", password = TestHost.Password }));
        Assert.StartsWith("session:", result.GetString());
        await Data(await client.GetAsync("/api/v1/community/me"));
        client.DefaultRequestHeaders.Remove("X-KitobX");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/community/me")).StatusCode);
        client.DefaultRequestHeaders.Add("X-KitobX","browser");
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/community/me")).StatusCode);
    }

    [Fact]
    public async Task LockAndResetInvalidateExistingToken()
    {
        using var reader = await Login();
        using var admin = await Login("admin@example.test");
        var id = Id(reader);
        await Data(await admin.PostAsync("/api/community/admin/users/" + id + "/true", null));
        Assert.Equal(HttpStatusCode.Unauthorized, (await reader.GetAsync("/api/community/me")).StatusCode);
        await Data(await admin.PostAsync("/api/community/admin/users/" + id + "/false", null));
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var person = await users.FindByIdAsync(id);
        var code = await users.GeneratePasswordResetTokenAsync(person!);
        var reset = new { userId = id, code, password = "New-Password123!" };
        await Data(await reader.PostAsJsonAsync("/api/auth/reset-password", reset));
        Assert.Equal(HttpStatusCode.Unauthorized, (await reader.GetAsync("/api/community/me")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await reader.PostAsJsonAsync("/api/auth/reset-password", reset)).StatusCode);
    }

    static string Id(HttpClient client) => new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler()
        .ReadJwtToken(client.DefaultRequestHeaders.Authorization!.Parameter).Claims.Single(x => x.Type.EndsWith("nameidentifier")).Value;

    static async Task<HttpResponseMessage> Publish(HttpClient client, string title, bool corrupt = false)
    {
        var category = (await Data(await client.GetAsync("/api/categories")))[0].GetProperty("id").GetInt32();
        var genre = (await Data(await client.GetAsync("/api/genres")))[0].GetProperty("id").GetInt32();
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(title), "book.title");
        form.Add(new StringContent(category.ToString()), "book.categoryId");
        form.Add(new StringContent(genre.ToString()), "book.genreId");
        form.Add(new StringContent("Reader"), "book.authorName");
        form.Add(new StringContent("Dushanbe"), "listing.city");
        form.Add(new StringContent("12.5"), "listing.price");
        var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");
        form.Add(new ByteArrayContent(png), "photos", "first.png");
        form.Add(new ByteArrayContent(corrupt ? new byte[15] : png), "photos", "second.png");
        return await client.PostAsync("/api/v1/bookimages/publish", form);
    }

    [Fact]
    public async Task InvalidSecondPhotoLeavesNoBook()
    {
        using var owner = await Login();
        var title = Guid.NewGuid().ToString();
        Assert.Equal(HttpStatusCode.BadRequest, (await Publish(owner, title, true)).StatusCode);
        var books = await Data(await owner.GetAsync("/api/books/page?title=" + title));
        Assert.Equal(0, books.GetProperty("totalRecords").GetInt32());
    }

    [Fact]
    public async Task PublishFilterOwnershipLikesAndFavorites()
    {
        using var owner = await Login();
        using var reader = await Login();
        var title = Guid.NewGuid().ToString();
        var response = await Publish(owner, title);
        var id = (await Data(response)).GetInt32();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var page = await Data(await reader.GetAsync("/api/booklistings/page?search=" + title + "&city=Dushanbe&minPrice=10&maxPrice=13"));
        var row = Assert.Single(page.GetProperty("items").EnumerateArray());
        Assert.Equal(2, row.GetProperty("photos").GetArrayLength());
        var bookId = row.GetProperty("bookId").GetInt32();
        var url = "/api/booklistings/" + id;
        var update = new { bookId, city = "Dushanbe", price = 23 };
        Assert.False((await reader.PutAsJsonAsync(url, update)).IsSuccessStatusCode);
        await Data(await owner.PutAsJsonAsync(url, update));
        foreach (var _ in Enumerable.Range(0, 2))
        {
            await Data(await reader.PostAsJsonAsync("/api/booklikes", new { bookId }));
            await Data(await reader.PostAsJsonAsync("/api/favorites", new { bookListingId = id }));
            await Data(await reader.PostAsync(url + "/view", null));
        }
        var detail = await Data(await reader.GetAsync(url));
        Assert.Equal(1, detail.GetProperty("likesCount").GetInt32());
        Assert.Equal(1, detail.GetProperty("viewsCount").GetInt32());
        Assert.Single((await Data(await reader.GetAsync("/api/favorites"))).EnumerateArray());
    }

    [Fact]
    public async Task ChatAndConcurrentHandover()
    {
        using var owner = await Login();
        using var reader = await Login();
        using var stranger = await Login();
        var listingId = (await Data(await Publish(owner, "Exchange"))).GetInt32();
        var conversationId = (await Data(await owner.PostAsJsonAsync("/api/conversations", new { title = "Book" }))).GetInt32();
        await Data(await owner.PostAsJsonAsync("/api/conversationparticipants", new { conversationId, userId = Id(reader) }));
        var msg = new { conversationId, text = "Test" };
        var mid = (await Data(await reader.PostAsJsonAsync("/api/messages", msg))).GetInt32();
        var url = "/api/messages/page?conversationId=" + conversationId;
        Assert.Equal(0, (await Data(await stranger.GetAsync(url))).GetProperty("totalRecords").GetInt32());
        Assert.Equal(1, (await Data(await owner.GetAsync(url))).GetProperty("totalRecords").GetInt32());
        Assert.Equal(0, (await Data(await owner.GetAsync(url + "&afterId=" + mid))).GetProperty("totalRecords").GetInt32());
        Assert.False((await stranger.PutAsJsonAsync("/api/messages/" + mid, msg)).IsSuccessStatusCode);
        var deal = new { listingId, conversationId, kind = 0 };
        async Task<string> Start() => "/api/handovers/" + (await Data(await owner.PostAsJsonAsync("/api/handovers", deal))).GetInt32();
        var first = await Start();
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync(first + "/confirm", null)).StatusCode);
        await Data(await owner.PostAsync(first + "/cancel", null));
        var second = await Start();
        var review = new { score = 5, comment = "OK" };
        Assert.False((await reader.PostAsJsonAsync(second + "/review", review)).IsSuccessStatusCode);
        var replies = await Task.WhenAll(reader.PostAsync(second + "/confirm", null), reader.PostAsync(second + "/confirm", null));
        Assert.Single(replies, x => x.IsSuccessStatusCode);
        Assert.Single(replies, x => x.StatusCode == HttpStatusCode.Conflict);
        await Data(await reader.PostAsJsonAsync(second + "/review", review));
        Assert.False((await owner.DeleteAsync("/api/booklistings/" + listingId)).IsSuccessStatusCode);
    }

    [Fact]
    public async Task RepeatedLoginFailuresLockAccount()
    {
        using var client = await Login();
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var person = await users.FindByIdAsync(Id(client));
        var email = person!.Email;
        for (int i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Invalid" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestHost.Password })).StatusCode);
    }

    [Fact]
    public async Task ExpiredJwtIsRejected()
    {
        using var client = await Login();
        var original = client.DefaultRequestHeaders.Authorization!.Parameter;
        var jwt = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var config = host.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var expired = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"],
            jwt.ReadJwtToken(original).Claims.Where(c => c.Type is not ("aud" or "exp" or "iss")),
            expires: DateTime.UtcNow.AddMinutes(-10), signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(key, "HS256"));
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt.WriteToken(expired));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/community/me")).StatusCode);
    }

    [Fact]
    public async Task RemindersCanRunTwice()
    {
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.KitobXDbContext>();
        using var owner = await Login();
        using var reader = await Login();
        var listingId = (await Data(await Publish(owner, "Reminder"))).GetInt32();
        var conversationId = (await Data(await owner.PostAsJsonAsync("/api/conversations", new { title = "Reminder" }))).GetInt32();
        await Data(await owner.PostAsJsonAsync("/api/conversationparticipants", new { conversationId, userId = Id(reader) }));
        await Data(await owner.PostAsJsonAsync("/api/handovers", new { listingId, conversationId, kind = 0 }));
        var ownerId = Id(owner);
        var readerId = Id(reader);
        var job = new Infrastructure.Jobs.ReminderJob(db);
        var now = DateTime.UtcNow.AddDays(2);
        await job.Send(now, default);
        var reminders = db.Notifications.Where(x => x.Text.StartsWith("Напоминание · "));
        Assert.Single(reminders, x => x.UserId == readerId);
        Assert.Single(reminders, x => x.UserId == ownerId);
        var count = db.Notifications.Count();
        await job.Send(now, default);
        Assert.Equal(count, db.Notifications.Count());
    }

    [Fact]
    public async Task OnlyOneBuyerCanHoldTheBook()
    {
        using var owner = await Login();
        var id = (await Data(await Publish(owner, "Concurrent"))).GetInt32();
        var url = "/api/v1/reservations/" + id;
        var buyers = new List<HttpClient>();
        for (int i = 0; i < 100; i++) buyers.Add(await Login());
        var results = await Task.WhenAll(buyers.Select(b => b.PostAsync(url, null)));
        var winner = Assert.Single(results, r => r.IsSuccessStatusCode);
        Assert.Equal(99, results.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        var index = Array.IndexOf(results, winner);
        var first = await Data(winner);
        var repeated = await Data(await buyers[index].PostAsync(url, null));
        Assert.Equal(first.GetProperty("expiresAt").GetDateTime(), repeated.GetProperty("expiresAt").GetDateTime(), TimeSpan.FromMilliseconds(1));
        var holds = (await Data(await owner.GetAsync("/api/v1/market"))).GetProperty("holds");
        var request = holds.EnumerateArray().Single(x => x.GetProperty("listingId").GetInt32() == id).GetProperty("id").GetInt32();
        var approve = url + "/" + request + "/approve";
        Assert.Equal(HttpStatusCode.Forbidden, (await buyers[index].PostAsync(approve, null)).StatusCode);
        var approved = await Data(await owner.PostAsync(approve, null));
        Assert.InRange(approved.GetProperty("expiresAt").GetDateTime(), DateTime.UtcNow.AddHours(23.9), DateTime.UtcNow.AddHours(24.1));
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync(approve, null)).StatusCode);
        foreach (var buyer in buyers) buyer.Dispose();
    }

    [Fact]
    public async Task ExpiredHoldDoesNotBlockBuyerBeforeJobRuns()
    {
        using var seller = await Login();
        using var a = await Login();
        using var b = await Login();
        var id = (await Data(await Publish(seller, "Expiry"))).GetInt32();
        var url = "/api/v1/reservations/" + id;
        await Data(await a.PostAsync(url, null));
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.KitobXDbContext>();
        db.Reservations.Single(x => x.ListingId == id).ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();
        await Data(await b.PostAsync(url, null));
        Assert.Equal(2, db.Reservations.Count(x => x.ListingId == id));
        Assert.Single(db.Reservations.Where(x => x.ListingId == id && x.Reason == "expired").ToList());
    }

    [Fact]
    public async Task OnlyBuyerMayCancelAndOwnerCannotReserve()
    {
        using var seller = await Login();
        using var a = await Login();
        using var b = await Login();
        var url = "/api/v1/reservations/" + (await Data(await Publish(seller, "Cancel"))).GetInt32();
        Assert.Equal(HttpStatusCode.Forbidden, (await seller.PostAsync(url, null)).StatusCode);
        await Data(await a.PostAsync(url, null));
        Assert.Equal(HttpStatusCode.Forbidden, (await b.DeleteAsync(url)).StatusCode);
        await Data(await a.DeleteAsync(url));
        await Data(await b.PostAsync(url, null));
    }

    [Theory]
    [InlineData("reservations/1")]
    [InlineData("messages/page")]
    [InlineData("handovers/page")]
    [InlineData("community/me")]
    [InlineData("community/admin/page")]
    [InlineData("favorites")]
    [InlineData("notifications")]
    [InlineData("conversations")]
    [InlineData("purchaserequests")]
    [InlineData("exchangerequests")]
    [InlineData("conversationparticipants")]
    public async Task PrivateRoutesRequireAuthentication(string path)
    {
        using var client = host.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/" + path)).StatusCode);
    }

    [Fact]
    public async Task ReplayedPriceEventNotifiesOnce()
    {
        using var owner = await Login();
        using var reader = await Login();
        var id = (await Data(await Publish(owner, "Discount"))).GetInt32();
        await Data(await reader.PostAsJsonAsync("/api/favorites", new { bookListingId = id }));
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.KitobXDbContext>();
        await db.BookListings.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Price, 1m));
        var key = await db.Database.SqlQuery<long>($"SELECT id AS \"Value\" FROM marketplace_events WHERE resource={id} AND kind='BookPriceChanged'").SingleAsync();
        await EventWorker.Handle(db, key, default);
        await EventWorker.Handle(db, key, default);
        var uid = Id(reader);
        Assert.Equal(1, await db.Notifications.CountAsync(x => x.UserId == uid && x.Text.StartsWith("Цена снизилась")));
    }

    [Fact]
    public async Task PersonalAndHistoryUseActualViews()
    {
        using var owner = await Login();
        using var reader = await Login();
        var id = (await Data(await Publish(owner, "Selection"))).GetInt32();
        await Data(await reader.PostAsync($"/api/booklistings/{id}/view", null));
        foreach (var sort in new[] { "personal", "history" })
        {
            var path = $"/api/booklistings/page?sort={sort}&id={id}";
            Assert.Equal(1, (await Data(await reader.GetAsync(path))).GetProperty("totalRecords").GetInt32());
            Assert.Equal(0, (await Data(await owner.GetAsync(path))).GetProperty("totalRecords").GetInt32());
        }
    }

    [Fact]
    public async Task RefreshRotatesAndLogoutRevokes()
    {
        using var browser = host.CreateClient();
        browser.DefaultRequestHeaders.Add("X-KitobX", "browser");
        var login = await browser.PostAsJsonAsync("/api/auth/login", new { email = "admin@example.test", password = TestHost.Password });
        var cookie = login.Headers.GetValues("Set-Cookie").Single(x => x.StartsWith("kitobx-refresh=")).Split(';')[0];
        await Data(await browser.PostAsync("/api/auth/refresh", null));
        using var replay = host.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        replay.DefaultRequestHeaders.Add("X-KitobX", "browser");
        replay.DefaultRequestHeaders.Add("Cookie", cookie);
        Assert.Equal(HttpStatusCode.Unauthorized, (await replay.PostAsync("/api/auth/refresh", null)).StatusCode);
        await browser.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await browser.PostAsync("/api/auth/refresh", null)).StatusCode);
    }

    [Fact]
    public async Task EmailConfirmationUsesIdentityToken()
    {
        using var client = await Login();
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = (await users.FindByIdAsync(Id(client)))!;
        var code = await users.GenerateEmailConfirmationTokenAsync(user);
        await Data(await client.PostAsJsonAsync("/api/auth/confirm-email", new { userId = user.Id, code }));
        using var check = host.Services.CreateScope();
        Assert.True(await check.ServiceProvider.GetRequiredService<Infrastructure.Data.KitobXDbContext>().Users.AnyAsync(x => x.Id == user.Id && x.EmailConfirmed));
    }

    [Fact]
    public async Task ExchangeRequiresConsentAndCommitsBothBooks()
    {
        using var owner = await Login();
        using var reader = await Login();
        var first = (await Data(await Publish(owner, "A"))).GetInt32();
        var second = (await Data(await Publish(reader, "B"))).GetInt32();
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.KitobXDbContext>();
        var pair = db.BookListings.Where(x => x.Id == first || x.Id == second);
        await pair.ExecuteUpdateAsync(s => s.SetProperty(x => x.Type, Domain.Enums.ListingType.Exchange));
        var conversationId = (await Data(await owner.PostAsJsonAsync("/api/conversations", new { title = "Pair" }))).GetInt32();
        await Data(await owner.PostAsJsonAsync("/api/conversationparticipants", new { conversationId, userId = Id(reader) }));
        var id = (await Data(await owner.PostAsJsonAsync("/api/handovers", new { listingId = first, conversationId, kind = 1 }))).GetInt32();
        var url = $"/api/handovers/{id}/confirm?offeredId={second}";
        Assert.Equal(HttpStatusCode.Conflict, (await reader.PostAsync(url, null)).StatusCode);
        Assert.Equal(0, await pair.CountAsync(x => x.Status == Domain.Enums.ListingStatus.Exchanged));
        await Data(await owner.PostAsync($"/api/v1/reservations/{second}", null));
        await Data(await reader.PostAsync(url, null));
        Assert.Equal(2, await pair.CountAsync(x => x.Status == Domain.Enums.ListingStatus.Exchanged));
    }

    [Fact]
    public async Task WatchesNotifyOnceAndHideOtherAccounts()
    {
        using var owner = await Login();
        using var buyer = await Login();
        var watch = new { term = "Solitude", city = "Dushanbe", maxPrice = 20 };
        await Data(await buyer.PutAsJsonAsync("/api/v1/market/watches/0", watch));
        Assert.Equal(HttpStatusCode.Conflict, (await buyer.PutAsJsonAsync("/api/v1/market/watches/0", watch)).StatusCode);
        var list = await Data(await buyer.GetAsync("/api/v1/market"));
        var id = list.GetProperty("watches")[0].GetProperty("id").GetInt32();
        Assert.Equal(0, (await Data(await owner.DeleteAsync("/api/v1/market/watches/" + id))).GetInt32());
        await Data(await Publish(owner, "Solitude"));
        var uid = Id(buyer);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.KitobXDbContext>();
        Assert.Equal(1, await db.Notifications.CountAsync(x => x.UserId == uid && x.Text.Contains("Solitude")));
        await Data(await owner.GetAsync("/api/v1/market/stats?days=30"));
        await Data(await buyer.GetAsync("/api/v1/market/cycles"));
    }

    [Fact]
    public async Task CounterOfferCanOnlyBeAcceptedByRecipient()
    {
        using var owner = await Login();
        using var buyer = await Login();
        using var stranger = await Login();
        var listingId = (await Data(await Publish(owner, "Transport"))).GetInt32();
        const string root = "/api/v1/market/offers/";
        await Data(await buyer.PostAsJsonAsync(root + "send", new { listingId, amount = 8 }));
        async Task<int> Latest() => (await Data(await buyer.GetAsync("/api/v1/market"))).GetProperty("offers")[0].GetProperty("id").GetInt32();
        await Data(await buyer.GetAsync("/api/v1/market/listing/" + listingId));
        await Data(await buyer.GetAsync("/api/v1/market/suggest?q=Trans"));
        var counter = new { listingId, amount = 10, previousId = await Latest() };
        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.PostAsJsonAsync(root + "send", counter)).StatusCode);
        await Data(await owner.PostAsJsonAsync(root + "send", counter));
        var response = new { listingId, amount = 10, previousId = await Latest() };
        await Data(await buyer.PostAsJsonAsync(root + "accept", response));
        Assert.Equal(HttpStatusCode.Conflict, (await buyer.PostAsJsonAsync(root + "accept", response)).StatusCode);
    }

    [Fact]
    public async Task ModeratorCloseAndRestoreAreAudited()
    {
        using var owner = await Login();
        using var admin = await Login("admin@example.test");
        var id = (await Data(await Publish(owner, "Moderation"))).GetInt32();
        await Data(await admin.PostAsync("/api/v1/community/admin/close/" + id, null));
        var path = "/api/v1/market/restore/" + id;
        Assert.Equal(HttpStatusCode.Forbidden, (await owner.PostAsync(path, null)).StatusCode);
        await Data(await admin.PostAsync(path, null));
        var dashboard = await Data(await admin.GetAsync("/api/v1/community/admin/page"));
        Assert.True(dashboard.GetProperty("audit").GetArrayLength() >= 2);
    }
}
