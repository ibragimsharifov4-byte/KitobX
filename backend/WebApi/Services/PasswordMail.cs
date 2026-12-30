using Microsoft.AspNetCore.DataProtection;
using System.Net;
using System.Net.Mail;
using System.Threading.Channels;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace WebApi.Services;

public sealed class PasswordMail(IServiceScopeFactory scopes, IConfiguration config, IHostEnvironment env,
    IDataProtectionProvider protection, IMemoryCache cache, ILogger<PasswordMail> logger) : BackgroundService
{
    private readonly IDataProtector protector = protection.CreateProtector("KitobX.LocalSmtp.v1");
    private string PasswordFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KitobX", "mail.protected");

    public void ConfigureLocalPassword()
    {
        Console.WriteLine("KitobX · Введи пароль приложения Gmail из 16 букв и нажми Enter. Ввод скрыт. Esc — отмена.");
        var value = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Escape) return;
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && value.Length > 0) value.Length--;
            if (char.IsAsciiLetter(key.KeyChar)) value.Append(key.KeyChar);
        }
        if (value.Length != 16)
        {
            Console.WriteLine("Нужно 16 букв. Настройки не изменены.");
            return;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(PasswordFile)!);
        File.WriteAllText(PasswordFile, protector.Protect(value.ToString()));
        Console.WriteLine("Пароль приложения сохранён для KitobX.");
    }

    private bool LocalPassword => OperatingSystem.IsWindows() && config["Smtp:Host"] == "smtp.gmail.com" && File.Exists(PasswordFile);

    private readonly Channel<(string, bool)> queue = Channel.CreateBounded<(string, bool)>(100);
    private bool TestMode => env.IsDevelopment() && !string.IsNullOrWhiteSpace(config["Smtp:Pickup"]);
    private bool BrevoReady => !string.IsNullOrWhiteSpace(config["Brevo:ApiKey"]) &&
        MailAddress.TryCreate(config["Brevo:From"], out _);
    public bool Ready => Uri.TryCreate(config["ClientUrl"], UriKind.Absolute, out var url) &&
        (url.Scheme == "https" || (url.IsLoopback && url.Scheme == "http")) &&
        (TestMode || BrevoReady || (!string.IsNullOrWhiteSpace(config["Smtp:Host"]) &&
            (string.IsNullOrWhiteSpace(config["Smtp:User"]) || LocalPassword || !string.IsNullOrWhiteSpace(config["Smtp:Password"])) &&
            MailAddress.TryCreate(config["Smtp:From"], out _)));

    public bool Enqueue(string email, bool confirm = false) => queue.Writer.TryWrite((email.Trim(), confirm));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var (email, confirm) in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = scopes.CreateScope();
                var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
                var user = await users.FindByEmailAsync(email);
                if (user?.Email == null || !await users.HasPasswordAsync(user)) continue;
                var key = (confirm ? "confirm:" : "reset:") + user.Id;
                if (cache.TryGetValue(key, out _)) continue;
                var code = confirm ? await users.GenerateEmailConfirmationTokenAsync(user) : await users.GeneratePasswordResetTokenAsync(user);
                var link = config["ClientUrl"]!.TrimEnd('/') + (confirm ? "/#confirm=" : "/#reset=") + Uri.EscapeDataString(user.Id)
                    + "&code=" + Uri.EscapeDataString(code);
                var from = TestMode ? "test@localhost.invalid" : BrevoReady ? config["Brevo:From"] : config["Smtp:From"];
                using var mail = new MailMessage(from!, user.Email)
                {
                    Subject = confirm ? "KitobX · Подтверждение почты" : "KitobX · Восстановление пароля",
                    Body = confirm ? $"Подтвердить почту в KitobX\n{link}" : $"Чтобы установить новый пароль, открой ссылку в течение 30 минут.\n\n{link}\n\nЕсли ты не запрашивал смену пароля, просто проигнорируй это письмо."
                };
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(20));
                if (!TestMode && BrevoReady)
                {
                    using var client = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>().CreateClient("Brevo");
                    using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
                    request.Headers.Add("api-key", config["Brevo:ApiKey"]);
                    request.Content = JsonContent.Create(new
                    {
                        sender = new { name = "KitobX", email = mail.From!.Address },
                        to = new[] { new { email = user.Email } },
                        subject = mail.Subject,
                        textContent = mail.Body
                    });
                    using var response = await client.SendAsync(request, timeout.Token);
                    response.EnsureSuccessStatusCode();
                    cache.Set(key, true, TimeSpan.FromMinutes(1));
                    continue;
                }
                using var smtp = new SmtpClient();
                if (TestMode)
                {
                    smtp.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                    smtp.PickupDirectoryLocation = Path.GetFullPath(config["Smtp:Pickup"]!);
                }
                else
                {
                    smtp.Host = config["Smtp:Host"]!;
                    smtp.Port = config.GetValue("Smtp:Port", 587);
                    smtp.EnableSsl = true;
                    if (!string.IsNullOrWhiteSpace(config["Smtp:User"]))
                        smtp.Credentials = new NetworkCredential(config["Smtp:User"], LocalPassword ? protector.Unprotect(File.ReadAllText(PasswordFile)) : config["Smtp:Password"]);
                }
                await smtp.SendMailAsync(mail, timeout.Token);
                cache.Set(key, true, TimeSpan.FromMinutes(1));
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError("Password reset delivery failed ({Type})", ex.GetType().Name);
            }
        }
    }
}
