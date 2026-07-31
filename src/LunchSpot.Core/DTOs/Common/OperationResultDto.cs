namespace LunchSpot.Core.DTOs.Common;

public class OperationResultDto<T>
{
  public bool Success { get; private init; }
  public string Message { get; private init; } = string.Empty;
  public T? Data { get; private init; }
  public List<string> Errors { get; set; } = [];
  public Exception? Exception { get; private init; }

  public bool IsFailure => !Success;

  public static OperationResultDto<T> SuccessResult(T data, string message = "Success")
  {
    return new OperationResultDto<T>
    {
      Success = true,
      Message = message,
      Data = data
    };
  }

  public static OperationResultDto<T> ErrorResult(string message, List<string>? errors = null, Exception? exception = null)
  {
    return new OperationResultDto<T>
    {
      Success = false,
      Message = message,
      Errors = errors ?? [],
      Exception = exception
    };
  }
}
