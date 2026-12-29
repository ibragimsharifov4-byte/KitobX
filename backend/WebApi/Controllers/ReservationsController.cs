using Application.Responses;
using FluentValidation;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class ReservationValidator : AbstractValidator<int>
{
    public ReservationValidator() => RuleFor(id => id).GreaterThan(0);
}

[Authorize, ApiController, Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/reservations/{id:int}")]
public class ReservationsController(ReservationService service) : ControllerBase
{
    [HttpPost("{requestId:int}/approve")]
    public Task<ApiResponse<object>> Approve(int id, int requestId, CancellationToken ct) => service.State(id, "approve", ct, requestId);

    [HttpPost("{requestId:int}/reject")]
    public Task<ApiResponse<object>> Reject(int id, int requestId, CancellationToken ct) => service.State(id, "reject", ct, requestId);

    [HttpGet, HttpPost, HttpDelete]
    public Task<ApiResponse<object>> State(int id, CancellationToken ct)
    {
        if (!new ReservationValidator().Validate(id).IsValid)
            return Task.FromResult(ApiResponse<object>.Fail(400, "Проверь номер объявления"));
        return service.State(id, Request.Method switch { "POST" => "reserve", "DELETE" => "cancel", _ => "read" }, ct);
    }
}
