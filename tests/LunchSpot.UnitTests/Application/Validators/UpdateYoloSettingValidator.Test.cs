using FluentValidation.Results;
using LunchSpot.Application.Validators;
using LunchSpot.Core.DTOs.YoloSettingDto;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Validators;

[TestFixture]
public class UpdateYoloSettingValidatorTest
{
  private UpdateYoloSettingValidator _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new UpdateYoloSettingValidator();
  }

  [Test]
  public void Validate_ValuesWithinExclusiveRange_IsValid()
  {
    // Arrange
    UpdateYoloSettingDto dto = new() { ConfidenceThreshold = 0.5, IouThreshold = 0.5 };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.True);
  }

  [TestCase(0)]
  [TestCase(1)]
  public void Validate_ConfidenceThresholdAtBoundary_IsInvalid(double confidenceThreshold)
  {
    // Arrange
    UpdateYoloSettingDto dto = new() { ConfidenceThreshold = confidenceThreshold, IouThreshold = 0.5 };

    // Act
    ValidationResult result = _sut.Validate(dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsValid, Is.False);
      Assert.That(result.Errors, Has.Some.Matches<ValidationFailure>(e => e.PropertyName == nameof(UpdateYoloSettingDto.ConfidenceThreshold)));
    });
  }

  [TestCase(0)]
  [TestCase(1)]
  public void Validate_IouThresholdAtBoundary_IsInvalid(double iouThreshold)
  {
    // Arrange
    UpdateYoloSettingDto dto = new() { ConfidenceThreshold = 0.5, IouThreshold = iouThreshold };

    // Act
    ValidationResult result = _sut.Validate(dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsValid, Is.False);
      Assert.That(result.Errors, Has.Some.Matches<ValidationFailure>(e => e.PropertyName == nameof(UpdateYoloSettingDto.IouThreshold)));
    });
  }

  [TestCase(-0.1)]
  [TestCase(1.1)]
  public void Validate_ConfidenceThresholdOutOfRange_IsInvalid(double confidenceThreshold)
  {
    // Arrange
    UpdateYoloSettingDto dto = new() { ConfidenceThreshold = confidenceThreshold, IouThreshold = 0.5 };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
  }
}
