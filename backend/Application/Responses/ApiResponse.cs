namespace Application.Responses;

public interface IApiResponse { int StatusCode { get; set; } }

public class ApiResponse<T> : IApiResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = "";
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data) => new() { StatusCode = 200, Message = "Success", Data = data };
    public static ApiResponse<T> NotFound() => new() { StatusCode = 404, Message = "Not found" };
    public static ApiResponse<T> Fail(int code, string message) => new() { StatusCode = code, Message = message };
}
