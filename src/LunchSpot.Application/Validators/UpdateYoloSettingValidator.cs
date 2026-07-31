using FluentValidation;
using LunchSpot.Core.DTOs.YoloSettingDto;

namespace LunchSpot.Application.Validators;

public class UpdateYoloSettingValidator : AbstractValidator<UpdateYoloSettingDto>
{
  public UpdateYoloSettingValidator()
  {
    RuleFor(x => x.ConfidenceThreshold)
        .ExclusiveBetween(0, 1).WithMessage("Confidence Threshold must be between 0 and 1 (exclusive).");

    RuleFor(x => x.IouThreshold)
        .ExclusiveBetween(0, 1).WithMessage("Iou Threshold must be between 0 and 1 (exclusive).");
  }
}
