namespace LunchSpot.Core.Exceptions;

public class ValidationException(List<string> errors) : Exception("One or more validation failures have occurred.")
{
  public List<string> Errors { get; } = errors;
}
