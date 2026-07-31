using FluentValidation;
using LunchSpot.Core.DTOs.OccupancySettingDto;

namespace LunchSpot.Application.Validators;

public class UpdateOccupancySettingValidator : AbstractValidator<UpdateOccupancySettingDto>
{
    public UpdateOccupancySettingValidator()
    {
        RuleFor(x => x.PersonEnterThresholdSeconds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PersonExitThresholdSeconds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MinimumOverlapThreshold).ExclusiveBetween(0, 1);
        RuleFor(x => x.CacheDurationSeconds).GreaterThan(0);
    }
}
