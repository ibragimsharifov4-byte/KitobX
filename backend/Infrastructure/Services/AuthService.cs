using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class AuthService(UserManager<AppUser> users, IConfiguration config, KitobXDbContext db) : IAuthService
{
    public async Task<ApiResponse<string>> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FullName };
        var result = await users.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return ApiResponse<string>.Fail(400, string.Join("; ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, "User");
        return ApiResponse<string>.Ok(user.Id);
    }

    public async Task<ApiResponse<string>> LoginAsync(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);
        var denied = ApiResponse<string>.Fail(401, "Wrong email or password");
        if (user == null || await users.IsLockedOutAsync(user)) return denied;
        if (!await users.CheckPasswordAsync(user, dto.Password))
        {
            await users.AccessFailedAsync(user);
            return denied;
        }
        await users.ResetAccessFailedCountAsync(user);
        return await IssueToken(user);
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        const string invalid = "Ссылка недействительна или устарела. Запроси новую.";
        var user = await users.FindByIdAsync(dto.UserId);
        if (user == null || !await users.HasPasswordAsync(user))
            return ApiResponse<bool>.Fail(400, invalid);
        await using var tx = await db.Database.BeginTransactionAsync();
        var result = await users.ResetPasswordAsync(user, dto.Code, dto.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code.StartsWith("Password")))
                return ApiResponse<bool>.Fail(400, "Используй минимум 6 символов, заглавную и строчную буквы, цифру и спецсимвол.");
            return ApiResponse<bool>.Fail(400, invalid);
        }
        // Старые JWT без версии пароля тоже должны перестать работать.
        var marked = await users.SetAuthenticationTokenAsync(user, "KitobX", "PasswordChanged", "1");
        if (!marked.Succeeded) return ApiResponse<bool>.Fail(409, invalid);
        await tx.CommitAsync();
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> ConfirmEmailAsync(string id, string code)
    {
        var account = await users.FindByIdAsync(id);
        if (account == null || !(await users.ConfirmEmailAsync(account, code)).Succeeded)
            return ApiResponse<bool>.Fail(400, "Ссылка недействительна");
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<string?> StartRefreshAsync(string jwt)
    {
        var claims = new JwtSecurityTokenHandler().ReadJwtToken(jwt).Claims.ToList();
        var id = claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value;
        var version = claims.First(x => x.Type == "pwd").Value;
        var random = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        db.UserTokens.Add(new IdentityUserToken<string> {
            UserId = id, LoginProvider = "Refresh", Name = PasswordVersion(random),
            Value = DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds() + ":" + version
        });
        await db.SaveChangesAsync();
        return id + "." + random;
    }

    public async Task<ApiResponse<string>> RefreshAsync(string? cookie, bool revoke)
    {
        var denied = ApiResponse<string>.Fail(401, "Войди снова");
        var parts = cookie?.Split('.');
        if (parts?.Length != 2 || parts[1].Length != 64) return denied;
        var hash = PasswordVersion(parts[1]);
        var query = db.UserTokens.Where(x => x.UserId == parts[0] && x.LoginProvider == "Refresh" && x.Name == hash);
        var value = await query.Select(x => x.Value).SingleOrDefaultAsync();
        if (value == null || await query.ExecuteDeleteAsync() != 1 || revoke) return denied;
        var stamp = value.Split(':');
        var account = await users.FindByIdAsync(parts[0]);
        if (account == null || stamp.Length != 2 || stamp[1] != PasswordVersion(account.SecurityStamp)
            || !long.TryParse(stamp[0], out var expiry) || expiry <= DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return denied;
        return await IssueToken(account);
    }

    private async Task<ApiResponse<string>> IssueToken(AppUser user)
    {
        if (user.LockoutEnd > DateTimeOffset.UtcNow) return ApiResponse<string>.Fail(403, "Вход недоступен.");
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Email, user.Email!), new("pwd", PasswordVersion(user.SecurityStamp)) };
        claims.AddRange((await users.GetRolesAsync(user)).Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return ApiResponse<string>.Ok(new JwtSecurityTokenHandler().WriteToken(token));
    }

    public static string PasswordVersion(string? stamp) =>
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(stamp ?? "")));
}
