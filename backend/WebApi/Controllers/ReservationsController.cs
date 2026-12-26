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
    [HttpGet, HttpPost, HttpDelete]
    public Task<ApiResponse<object>> State(int id, CancellationToken ct)
    {
        if (!new ReservationValidator().Validate(id).IsValid)
            return Task.FromResult(ApiResponse<object>.Fail(400, "Проверь номер объявления"));
        return service.State(id, Request.Method switch { "POST" => "reserve", "DELETE" => "cancel", _ => "read" }, ct);
    }
}
