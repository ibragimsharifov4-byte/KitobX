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

Directory.CreateDirectory("wwwroot/uploads");
var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
if (OperatingSystem.IsWindows())
{
    var settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KitobX", "auth.json");
    if (Directory.Exists(Path.GetDirectoryName(settings)))
        config.AddJsonFile(settings, optional: true, reloadOnChange: true);
}

builder.Host.UseSerilog((_, log) => log.WriteTo.Console());
builder.Services.AddInfrastructure(config);
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<PasswordMail>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<PasswordMail>());
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("recovery", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddOutputCache();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"]
    });
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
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
    var firstRun = !(await db.Database.GetAppliedMigrationsAsync()).Any();
    await db.Database.MigrateAsync();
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
    foreach (var name in defaultGenres)
        if (!await db.Genres.AnyAsync(x => x.Name == name))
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
        await users.CreateAsync(admin, config["Admin:Password"]!);
        await users.AddToRoleAsync(admin, "Admin");
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseRateLimiter();
app.UseAuthentication();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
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
app.MapControllers();
app.Run();
