namespace NetStarter.Application.DTOs.Common;

public class ApiResponse
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
    public Dictionary<string, List<string>>? ValidationErrors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse Succeed(int statusCode = 200, string? message = null)
        => new() { Success = true, StatusCode = statusCode, Message = message };

    public static ApiResponse Fail(int statusCode, string? message = null)
        => new() { Success = false, StatusCode = statusCode, Message = message };

    public static ApiResponse Fail(int statusCode, List<string> errors)
        => new() { Success = false, StatusCode = statusCode, Errors = errors };

    public static ApiResponse Fail(int statusCode, Dictionary<string, List<string>> validationErrors)
        => new() { Success = false, StatusCode = statusCode, ValidationErrors = validationErrors };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }

    public static ApiResponse<T> Succeed(T data, int statusCode = 200, string? message = null)
        => new() { Success = true, StatusCode = statusCode, Data = data, Message = message };

    public new static ApiResponse<T> Fail(int statusCode, string? message = null)
        => new() { Success = false, StatusCode = statusCode, Message = message };

    public new static ApiResponse<T> Fail(int statusCode, List<string> errors)
        => new() { Success = false, StatusCode = statusCode, Errors = errors };

    public new static ApiResponse<T> Fail(int statusCode, Dictionary<string, List<string>> validationErrors)
        => new() { Success = false, StatusCode = statusCode, ValidationErrors = validationErrors };
}
