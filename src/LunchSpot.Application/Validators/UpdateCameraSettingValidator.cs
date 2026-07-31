using FluentValidation;
using LunchSpot.Core.DTOs.CameraDto;

namespace LunchSpot.Application.Validators;

public class UpdateCameraSettingValidator : AbstractValidator<UpdateCameraSettingDto>
{
  public UpdateCameraSettingValidator()
  {
    RuleFor(x => x.CanteenId)
        .NotEmpty().WithMessage("Canteen Id is required.");
        
    RuleFor(x => x.DeviceName)
        .NotEmpty().WithMessage("Device Name is required.");

    RuleFor(x => x.DevicePath)
        .NotEmpty().WithMessage("Device Path is required.");

    RuleFor(x => x.DelayedIntervalSeconds)
        .GreaterThan(0).WithMessage("Delayed Interval Seconds must be greater than zero.");
  }
}
