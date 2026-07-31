using FluentValidation.Results;
using LunchSpot.Application.Validators;
using LunchSpot.Core.DTOs.OccupancySettingDto;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Validators;

[TestFixture]
public class UpdateOccupancySettingValidatorTest
{
    private UpdateOccupancySettingValidator _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new UpdateOccupancySettingValidator();
    }

    [Test]
    public void Validate_ValidValues_IsValid()
    {
        // Arrange
        UpdateOccupancySettingDto dto = new()
        {
            PersonEnterThresholdSeconds = 3,
            PersonExitThresholdSeconds = 6,
            MinimumOverlapThreshold = 0.5,
            CacheDurationSeconds = 60
        };

        // Act
        ValidationResult result = _sut.Validate(dto);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [TestCase(-1)]
    public void Validate_PersonEnterThresholdSecondsNegative_IsInvalid(double value)
    {
        UpdateOccupancySettingDto dto = new() { PersonEnterThresholdSeconds = value, MinimumOverlapThreshold = 0.5, CacheDurationSeconds = 60 };
        ValidationResult result = _sut.Validate(dto);
    Assert.Multiple(() =>
    {
      Assert.That(result.IsValid, Is.False);
      Assert.That(result.Errors, Has.Some.Matches<ValidationFailure>(e => e.PropertyName == nameof(UpdateOccupancySettingDto.PersonEnterThresholdSeconds)));
    });
  }

    [TestCase(-1)]
    public void Validate_PersonExitThresholdSecondsNegative_IsInvalid(double value)
    {
        UpdateOccupancySettingDto dto = new() { PersonExitThresholdSeconds = value, MinimumOverlapThreshold = 0.5, CacheDurationSeconds = 60 };
        ValidationResult result = _sut.Validate(dto);
    Assert.Multiple(() =>
    {
      Assert.That(result.IsValid, Is.False);
      Assert.That(result.Errors, Has.Some.Matches<ValidationFailure>(e => e.PropertyName == nameof(UpdateOccupancySettingDto.PersonExitThresholdSeconds)));
    });
  }

    [TestCase(0)]
    [TestCase(1)]
    public void Validate_MinimumOverlapThresholdAtBoundary_IsInvalid(double value)
    {
        UpdateOccupancySettingDto dto = new() { MinimumOverlapThreshold = value, CacheDurationSeconds = 60 };
        ValidationResult result = _sut.Validate(dto);
    Assert.Multiple(() =>
    {
      Assert.That(result.IsValid, Is.False);
      Assert.That(result.Errors, Has.Some.Matches<ValidationFailure>(e => e.PropertyName == nameof(UpdateOccupancySettingDto.MinimumOverlapThreshold)));
    });
  }

    [TestCase(0)]
    [TestCase(-1)]
    public void Validate_CacheDurationSecondsZeroOrNegative_IsInvalid(int value)
    {
        UpdateOccupancySettingDto dto = new() { MinimumOverlapThreshold = 0.5, CacheDurationSeconds = value };
        ValidationResult result = _sut.Validate(dto);
    Assert.Multiple(() =>
    {
      Assert.That(result.IsValid, Is.False);
      Assert.That(result.Errors, Has.Some.Matches<ValidationFailure>(e => e.PropertyName == nameof(UpdateOccupancySettingDto.CacheDurationSeconds)));
    });
  }
}
