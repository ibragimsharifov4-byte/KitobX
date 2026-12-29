using Application.DTOs;
using Application.Responses;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize, ApiController, Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/market")]
public class MarketController(MarketService market, DiscoveryService discovery) : ControllerBase
{
    [Authorize(Roles = "Admin"), HttpPost("restore/{id:int}")]
    public Task<ApiResponse<bool>> Restore(int id, CancellationToken ct) => market.Restore(id, ct);

    [HttpGet]
    public async Task<ApiResponse<object>> Overview(CancellationToken ct) => ApiResponse<object>.Ok(await market.Overview(ct));

    [AllowAnonymous, HttpGet("listing/{id:int}")]
    public async Task<ApiResponse<object>> Info(int id, CancellationToken ct) => ApiResponse<object>.Ok(await market.Info(id, ct));

    [HttpPut("watches/{id:int}")]
    public Task<ApiResponse<bool>> Watch(int id, WatchInput data, CancellationToken ct) => market.Watch(id, data, ct);

    [HttpDelete("watches/{id:int}")]
    public async Task<ApiResponse<int>> Remove(int id, CancellationToken ct) => ApiResponse<int>.Ok(await market.Remove(id, ct));

    [HttpDelete("history")]
    public async Task<ApiResponse<int>> Clear(CancellationToken ct) => ApiResponse<int>.Ok(await market.Clear(ct));

    [HttpPost("offers/{actionName:regex(^(send|accept|reject)$)}")]
    public Task<ApiResponse<bool>> Offer(string actionName, OfferInput data, CancellationToken ct) => market.Offer(data, actionName, ct);

    [HttpGet("stats")]
    public async Task<ApiResponse<object>> Stats([FromQuery] int days, CancellationToken ct) => ApiResponse<object>.Ok(await discovery.Stats(days, ct));

    [AllowAnonymous, HttpGet("suggest")]
    public async Task<ApiResponse<List<string>>> Suggest([FromQuery] string q, CancellationToken ct) =>
        ApiResponse<List<string>>.Ok(await discovery.Suggest(q, ct));

    [HttpGet("cycles")]
    public async Task<ApiResponse<object>> Cycles(CancellationToken ct) => ApiResponse<object>.Ok(await discovery.Cycles(ct));

    [HttpPost("cycles/{key}")]
    public Task<ApiResponse<bool>> Vote(string key, [FromQuery] bool accept, CancellationToken ct) => discovery.Vote(key, accept, ct);
}
