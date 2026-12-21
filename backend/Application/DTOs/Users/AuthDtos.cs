using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class RegisterDto
{
    [Required, MaxLength(70)]
    public string FullName { get; set; } = "";
    [Required, MaxLength(254), EmailAddress]
    public string Email { get; set; } = "";
    [Required, MaxLength(256)]
    public string Password { get; set; } = "";
}

public class LoginDto
{
    [Required, MaxLength(254), EmailAddress]
    public string Email { get; set; } = "";
    [Required, MaxLength(256)]
    public string Password { get; set; } = "";
}

public class ForgotPasswordDto
{
    [Required, MaxLength(254), EmailAddress]
    public string Email { get; set; } = "";
}
public record ResetPasswordDto(string UserId, string Code, string Password);
