using Microsoft.AspNetCore.DataProtection;
using Infrastructure.Services;
using WebApi.Middlewares;
using Application.Responses;
using System.Threading.RateLimiting;
using WebApi.Services;
using System.Text;
using Domain.Entities;
using Infrastructure;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;

if (args.Contains("--healthcheck"))
{
    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(4) };
    Environment.ExitCode = (await client.GetAsync("http://127.0.0.1:8080/health")).IsSuccessStatusCode ? 0 : 1;
    return;
}
Directory.CreateDirectory("wwwroot/uploads");
var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
if (builder.Environment.IsEnvironment("Testing"))
{
    var test = new Npgsql.NpgsqlConnectionStringBuilder(config.GetConnectionString("Default"));
    if (test.Host is not ("127.0.0.1" or "localhost") || test.Port == 5432 || test.Database != "kitobx_tests")
        throw new InvalidOperationException("Tests require isolated PostgreSQL.");
}
if (OperatingSystem.IsWindows() && builder.Environment.IsDevelopment())
{
    var settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KitobX", "auth.json");
    if (Directory.Exists(Path.GetDirectoryName(settings)))
        config.AddJsonFile(settings, optional: true, reloadOnChange: true);
}

foreach (var key in new[] { "ConnectionStrings:Default", "Jwt:Issuer", "Jwt:Audience", "Jwt:Key", "Admin:Email", "Admin:Password" })
    if (string.IsNullOrWhiteSpace(config[key])) throw new InvalidOperationException("Missing setting: " + key);
if (Encoding.UTF8.GetByteCount(config["Jwt:Key"]!) < 32) throw new InvalidOperationException("JWT key too short");
builder.Host.UseSerilog((_, log) => log.MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Fatal).WriteTo.Console());
var render = config["RENDER"] == "true";
if (render)
{
    foreach (var key in new[] { "Supabase:Url", "Supabase:Bucket", "Supabase:ServiceRoleKey", "PORT" })
        if (string.IsNullOrWhiteSpace(config[key])) throw new InvalidOperationException("Missing setting: " + key);
    var connection = new Npgsql.NpgsqlConnectionStringBuilder(config.GetConnectionString("Default"));
    if (connection.SslMode != Npgsql.SslMode.VerifyFull || connection.Host?.EndsWith(".pooler.supabase.com") != true ||
        connection.Username != "postgres." + new Uri(config["Supabase:Url"]!).Host.Split('.')[0] || connection.Database != "postgres")
        throw new InvalidOperationException("Expected matching Supabase pooler with verified TLS");
    connection.RootCertificate = Path.Combine(AppContext.BaseDirectory, "supabase-ca.crt");
    config["ConnectionStrings:Default"] = connection.ConnectionString;
    if (config["KeyRingSecret"] is not { Length: >= 32 } secret)
        throw new InvalidOperationException("Missing key ring secret");
    builder.Services.AddDataProtection().SetApplicationName("KitobX")
        .AddKeyManagementOptions(o => o.XmlRepository = new PostgresKeyRing(connection.ConnectionString, secret));
    config["ClientUrl"] = "https://" + config["RENDER_EXTERNAL_HOSTNAME"];
    config["BehindTlsProxy"] = "true";
    var storageUri = new Uri(config["Supabase:Url"]!);
    if (storageUri.Scheme != "https" || !storageUri.Host.EndsWith(".supabase.co"))
        throw new InvalidOperationException("Invalid Supabase URL");
    builder.WebHost.UseUrls($"http://0.0.0.0:{int.Parse(config["PORT"]!)}");
    builder.Services.AddHttpClient<IFileStorageService, SupabaseStorageService>(c => c.BaseAddress = storageUri)
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
}
else builder.Services.AddScoped<IFileStorageService, LocalStorageService>();
builder.Services.AddInfrastructure(config);
builder.Services.AddSignalR();
builder.Services.AddControllers(o => o.Filters.Add<ResponseFilter>()).ConfigureApiBehaviorOptions(o =>
    o.InvalidModelStateResponseFactory = action => new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
        ApiResponse<object>.Fail(400, builder.Environment.IsEnvironment("Testing") ? string.Join(", ", action.ModelState.Where(p => p.Value?.Errors.Count > 0).Select(p => p.Key)) : "Проверь поля формы")));
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    // Legacy /api routes must accept requests without a version.
#pragma warning disable AV0016
    options.AssumeDefaultVersionWhenUnspecified = true;
#pragma warning restore AV0016
    options.ApiVersionReader = new Asp.Versioning.QueryStringApiVersionReader();
    options.ReportApiVersions = true;
}).AddMvc().AddApiExplorer();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient("Brevo")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddSingleton<PasswordMail>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<PasswordMail>());
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    foreach (var (name, limit) in new[] { ("registration", 6), ("login", 20), ("uploads", 30), ("messages", 90) })
        options.AddPolicy(name, context => RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
            context.Connection.RemoteIpAddress?.ToString() ?? "local",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = builder.Environment.IsEnvironment("Testing") ? 500 : limit, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("recovery", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddOutputCache();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.Events = new JwtBearerEvents
        {
            OnMessageReceived = c =>
            {
                if (c.Request.Headers["X-KitobX"] == "browser" && !c.Request.Headers.ContainsKey("Authorization"))
                    c.Token = c.Request.Cookies["kitobx-session"];
                return Task.CompletedTask;
            }
        };
        o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateLifetime = true, ValidateIssuer = true, ValidateAudience = true,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.FromSeconds(15),
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"]
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "KitobX", Version = "1.0" });
    o.DocInclusionPredicate((_, api) => api.RelativePath?.StartsWith("api/v1/") == true);
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

builder.Services.AddSingleton<ReferenceCache>();
builder.Services.AddSingleton<EventWorker>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<EventWorker>());
var app = builder.Build();
if (OperatingSystem.IsWindows() && args.Contains("--configure-mail"))
{
    app.Services.GetRequiredService<PasswordMail>().ConfigureLocalPassword();
    return;
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<KitobXDbContext>();
    if (render)
        await db.Database.ExecuteSqlRawAsync("""
            CREATE SCHEMA IF NOT EXISTS kitobx_private;
            REVOKE ALL ON SCHEMA kitobx_private FROM PUBLIC, anon, authenticated;
            CREATE TABLE IF NOT EXISTS kitobx_private.keyring(payload bytea NOT NULL);
            REVOKE ALL ON ALL TABLES IN SCHEMA kitobx_private FROM PUBLIC, anon, authenticated;
            ALTER DEFAULT PRIVILEGES IN SCHEMA public REVOKE ALL ON TABLES FROM anon, authenticated, PUBLIC;
            """);
    var firstRun = !(await db.Database.GetAppliedMigrationsAsync()).Any();
    if (firstRun || config.GetValue<bool>("ApplyMigrations")) await db.Database.MigrateAsync();
    var defaultCategories = new[]
    {
        "Художественная литература", "Учебники", "Роман", "Детская литература",
        "Фантастика", "Фэнтези", "Детективы и триллеры", "Приключения",
        "История", "Биографии и мемуары", "Психология", "Саморазвитие",
        "Бизнес и экономика", "Финансы", "Наука и технологии", "Медицина и здоровье",
        "Искусство и культура", "Поэзия", "Религия и философия",
        "Иностранные языки", "Программирование", "Кулинария", "Путешествия",
        "Спорт", "Комиксы и манга", "Подготовка к экзаменам"
    };
    if ((await db.Database.GetPendingMigrationsAsync()).Any())
        throw new InvalidOperationException("Pending KitobX migrations. Back up and update the database before starting the API.");
    if (firstRun && !await db.Categories.AnyAsync())
        foreach (var name in defaultCategories)
            db.Categories.Add(new Category { Name = name });

    var defaultGenres = new[]
    {
        "Роман", "Фэнтези", "Фантастика", "Детектив", "Триллер",
        "Приключения", "Драма", "Комедия", "Исторический", "Биография",
        "Поэзия", "Научно-популярный", "Учебная", "Детская", "Психология",
        "Бизнес", "Саморазвитие", "Классика", "Ужасы", "Эссе"
    };
    var existingGenres = await db.Genres.Select(x => x.Name).ToListAsync();
    foreach (var name in defaultGenres)
        if (!existingGenres.Contains(name))
            db.Genres.Add(new Genre { Name = name });

    await db.SaveChangesAsync();

    var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "User", "Admin" })
        if (!await roles.RoleExistsAsync(role))
            await roles.CreateAsync(new IdentityRole(role));

    var users = services.GetRequiredService<UserManager<AppUser>>();
    var email = config["Admin:Email"]!;
    if (await users.FindByEmailAsync(email) == null)
    {
        var admin = new AppUser { UserName = email, Email = email, FullName = "Admin" };
        var created = await users.CreateAsync(admin, config["Admin:Password"]!);
        if (!created.Succeeded) throw new InvalidOperationException("Invalid admin configuration");
        await users.AddToRoleAsync(admin, "Admin");
    }
}

if (app.Environment.IsProduction() && config.GetValue<bool>("BehindTlsProxy"))
{
    if (!Uri.TryCreate(config["ClientUrl"], UriKind.Absolute, out var origin) || origin.Scheme != "https")
        throw new InvalidOperationException("Production requires an HTTPS ClientUrl");
    app.Use(async (ctx, next) =>
    {
        if (render && !ctx.Request.Path.StartsWithSegments("/health") &&
            (!string.Equals(ctx.Request.Host.Host, origin.Host, StringComparison.OrdinalIgnoreCase) ||
             (ctx.Request.Headers.TryGetValue("Origin", out var from) && from != origin.GetLeftPart(UriPartial.Authority))))
        {
            ctx.Response.StatusCode = 403;
            return;
        }
        if (ctx.Request.Headers["X-Forwarded-Proto"] == "https") ctx.Request.Scheme = "https";
        await next();
    });
}
app.Use((ctx, next) => { ctx.Response.Headers["X-Trace-Id"] = ctx.TraceIdentifier; return next(); });
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (app.Environment.IsProduction())
{
    app.UseHsts();
    app.UseWhen(c => !c.Request.Path.StartsWithSegments("/health"), branch => branch.UseHttpsRedirection());
}
// HTML number inputs submit decimal values with a dot, regardless of server locale.
app.UseRequestLocalization("en-US");
if (render) app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseRateLimiter();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true && !context.Request.Path.StartsWithSegments("/api/auth") && !context.Request.Path.StartsWithSegments("/api/v1/auth"))
    {
        var me = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var db = context.RequestServices.GetRequiredService<KitobXDbContext>();
        var account = await db.Users.Where(x => x.Id == me).Select(x => new { x.SecurityStamp, x.LockoutEnd }).FirstOrDefaultAsync();
        var version = context.User.FindFirst("pwd")?.Value;
        var expired = version == null
            ? await db.UserTokens.AnyAsync(x => x.UserId == me && x.LoginProvider == "KitobX" && x.Name == "PasswordChanged")
            : version != Infrastructure.Services.AuthService.PasswordVersion(account?.SecurityStamp);
        if (account == null || expired || account.LockoutEnd > DateTimeOffset.UtcNow)
        {
            context.Response.StatusCode = 401;
            return;
        }
    }
    await next();
});
app.UseAuthorization();
app.UseOutputCache();
app.MapGet("/health", async (KitobXDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct) ? Results.Ok() : Results.StatusCode(503));
app.MapHub<WebApi.Hubs.ChatHub>("/api/live", options => options.CloseOnAuthenticationExpiration = true);
app.MapGet("/health/ready", async (KitobXDbContext db, ReferenceCache cache, EventWorker worker, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct) && cache.Ready && (config["Broker:Host"] == null || worker.Connected)
        ? Results.Ok() : Results.StatusCode(503));
app.MapGet("/health/live", () => Results.Ok());
app.MapControllers();
if (render)
{
    app.MapGet("/uploads/{name}", async (string name, IFileStorageService storage) =>
    {
        if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "D", out _) ||
            Path.GetExtension(name) is not (".jpg" or ".png" or ".webp") || Path.GetFileName(name) != name)
            return Results.NotFound();
        var bytes = await storage.Read("uploads/" + name);
        return bytes == null ? Results.NotFound() : Results.File(bytes, SupabaseStorageService.ContentType(name));
    });
    app.MapGet("/api/{**path}", () => Results.NotFound());
    app.MapFallbackToFile("index.html");
}
app.Run();

public partial class Program { }
