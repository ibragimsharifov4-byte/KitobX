using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace WebApi.Controllers;

[ApiController]
[Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/[controller]")]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PaymentsController(IPaymentService service) : ControllerBase
{
    [HttpGet]
    public Task<ApiResponse<List<PaymentDto>>> GetAll([FromQuery] PaymentFilter filter) => service.GetAllAsync(filter);

    [HttpGet("{id:int}")]
    public Task<ApiResponse<PaymentDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public Task<ApiResponse<int>> Create(CreatePaymentDto dto) => service.CreateAsync(dto);

    [HttpPut("{id:int}")]
    public Task<ApiResponse<bool>> Update(int id, CreatePaymentDto dto) => service.UpdateAsync(id, dto);

    [HttpDelete("{id:int}")]
    public Task<ApiResponse<bool>> Delete(int id) => service.DeleteAsync(id);
}
