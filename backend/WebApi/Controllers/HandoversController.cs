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
public class HandoversController(IHandoverService service) : ControllerBase
{


    [HttpGet]
    public Task<ApiResponse<object>> History(CancellationToken ct) => service.History(null, ct, null);

    [HttpGet("page")]
    public Task<ApiResponse<object>> Page([FromQuery] PaginationFilter page, CancellationToken ct, int? conversationId) => service.History(page, ct, conversationId);

    [HttpPost]
    public Task<ApiResponse<int>> Start(StartDto data) => service.Start(data);

    [HttpPost("{id:int}/confirm")]
    [HttpPost("{id:int}/cancel")]
    public Task<ApiResponse<bool>> Reply(int id, [FromQuery] int? offeredId) => service.Reply(id, Request.Path.Value!.EndsWith("/confirm", StringComparison.OrdinalIgnoreCase), offeredId);

    [HttpPost("{id:int}/review")]
    public Task<ApiResponse<bool>> Review(int id, RatingDto data) => service.Review(id, data);
}
