using FluentValidation;
using LunchSpot.Core.DTOs.CanteenTableDto;

namespace LunchSpot.Application.Validators;

public class CreateCanteenTableValidator : AbstractValidator<CreateCanteenTableDto>
{
  public CreateCanteenTableValidator()
  {
    RuleFor(x => x.CanteenId)
        .NotEmpty().WithMessage("CanteenId is required.");

    RuleFor(x => x.Name)
        .NotEmpty().WithMessage("Name is required.")
        .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

    RuleFor(x => x.Points)
        .NotEmpty().WithMessage("Points list is required and cannot be empty.")
        .Must(points => points is { Count: >= 3 })
        .WithMessage("A canteen table must have at least 3 boundary points.");
  }
}
