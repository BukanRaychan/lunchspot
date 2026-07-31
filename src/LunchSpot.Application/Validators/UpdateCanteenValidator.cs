using FluentValidation;
using LunchSpot.Core.DTOs.CanteenDto;
namespace LunchSpot.Application.Validators;

public class UpdateCanteenValidator : AbstractValidator<UpdateCanteenDto>
{
  public UpdateCanteenValidator()
  {
    RuleFor(x => x.Name)
        .NotEmpty().WithMessage("Name is required.")
        .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
  }
}
