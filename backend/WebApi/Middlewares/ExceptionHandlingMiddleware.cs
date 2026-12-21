using Application.Responses;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Npgsql;

namespace WebApi.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested) { }
        catch (Exception error) when (!context.Response.HasStarted)
        {
            var (code, message) = error switch
            {
                DbUpdateConcurrencyException => (409, "Данные уже изменены"),
                DbUpdateException { InnerException: PostgresException { SqlState: "23505" } } => (409, "Запись уже существует"),
                DbUpdateException { InnerException: PostgresException { SqlState: "23503" } } => (409, "Проверь связанные записи"),
                DbUpdateException { InnerException: PostgresException { SqlState: "23514" or "23502" or "22001" } }
                    or ValidationException or BadHttpRequestException => (400, "Проверь поля формы"),
                UnauthorizedAccessException => (403, "Нет доступа"),
                _ => (500, "Внутренняя ошибка сервера")
            };
            logger.LogError("Failure {Type} {Code} {TraceId}", error.GetType().Name, code, context.TraceIdentifier);
            context.Response.Clear();
            context.Response.StatusCode = code;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(code, message));
        }
    }
}
