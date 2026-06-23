namespace LuckyChose.Api.Models.Responses;

public class ApiResponse<T>
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public static ApiResponse<T> Success(T? data, string message = "success")
    {
        return new ApiResponse<T>
        {
            Code = 200,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> Fail(string message, int code = 400)
    {
        return new ApiResponse<T>
        {
            Code = code,
            Message = message,
            Data = default
        };
    }

    public static ApiResponse<T> Unauthorized(string message = "未授权，请登录")
    {
        return new ApiResponse<T>
        {
            Code = 401,
            Message = message,
            Data = default
        };
    }

    public static ApiResponse<T> Forbidden(string message = "无权限访问")
    {
        return new ApiResponse<T>
        {
            Code = 403,
            Message = message,
            Data = default
        };
    }
}

public class PagedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int Size { get; set; }
    public bool HasMore => Page * Size < Total;
}
