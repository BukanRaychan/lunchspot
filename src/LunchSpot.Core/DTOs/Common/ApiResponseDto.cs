namespace LunchSpot.Core.DTOs.Common;

public class ApiResponseDto<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public List<string> Errors { get; init; } = [];
    public Dictionary<string, List<string>>? FieldErrors { get; init; }

    public static ApiResponseDto<T> SuccessResult(T data, string message = "Success")
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponseDto<T> ErrorResult(string message, List<string>? errors = null)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? []
        };
    }

    public static ApiResponseDto<T> ErrorResult(string message, Dictionary<string, List<string>> fieldErrors)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Errors = fieldErrors.SelectMany(kv => kv.Value).ToList(),
            FieldErrors = fieldErrors
        };
    }
}
