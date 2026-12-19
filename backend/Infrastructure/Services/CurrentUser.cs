using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services;

public class CurrentUser(IHttpContextAccessor accessor)
{
    public string Id => accessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public bool IsAdmin => accessor.HttpContext!.User.IsInRole("Admin");
}
