using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;

[ApiController]
[Authorize]
[Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/[controller]")]
[Route("api/[controller]")]
public class CommunityController(ICommunityService service) : ControllerBase
{

    [HttpGet("me")]
    public Task<ApiResponse<object>> Me() => service.Me();

    [HttpPut("me")]
    public Task<ApiResponse<bool>> Edit(ProfileDto data) => service.Edit(data);

    [AllowAnonymous]
    [HttpGet("reader/{id}")]
    public Task<ApiResponse<object>> Reader(string id) => service.Reader(id);

    [HttpPost("wishes")]
    public Task<ApiResponse<bool>> Wish(WishDto data) => service.Wish(data);

    [HttpDelete("wishes/{id:int}")]
    public Task<ApiResponse<bool>> Remove(int id) => service.Remove(id);

    [HttpGet("activity")]
    public Task<ApiResponse<object>> Activity() => service.Activity();

    [HttpPost("seen/{id:int}")]
    public Task<ApiResponse<bool>> Seen(int id) => service.Seen(id);

    [HttpPost("read/{chat:int}/{last:int}")]
    public Task<ApiResponse<bool>> Read(int chat, int last) => service.Read(chat, last);

    // Дни отчёта считаем по времени Душанбе.

    [AllowAnonymous]
    [HttpPost("visit")]
    public async Task<IActionResult> Visit()
    {
        if (!Guid.TryParseExact(Request.Cookies["kitobx-visitor"], "N", out var visitor) || visitor == Guid.Empty)
        {
            visitor = Guid.NewGuid();
            Response.Cookies.Append("kitobx-visitor", visitor.ToString("N"), new CookieOptions {
                HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps,
                MaxAge = TimeSpan.FromDays(30), Path = "/api"
            });
        }
        await service.Visit(visitor);
        return NoContent();
    }


    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public Task<ApiResponse<object>> Dashboard(CancellationToken ct) => service.Dashboard(null, ct, null);

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/page")]
    public Task<ApiResponse<object>> Page([FromQuery] PaginationFilter page, CancellationToken ct, string? search) => service.Dashboard(page, ct, search);



    [Authorize(Roles = "Admin")]
    [HttpPost("admin/users/{id}/warn")]
    public Task<ApiResponse<bool>> Warn(string id, WarningDto data) => service.Warn(id, data);

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/users/{id}/{locked:bool}")]
    public Task<ApiResponse<bool>> Lock(string id, bool locked) => service.Lock(id, locked);

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/reports/{id:int}")]
    public Task<ApiResponse<bool>> Resolve(int id) => service.Resolve(id);

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/close/{id:int}")]
    public Task<ApiResponse<bool>> Close(int id) => service.Close(id);
}
