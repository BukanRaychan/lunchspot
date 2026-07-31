using FluentValidation.Results;
using LunchSpot.Application.Validators;
using LunchSpot.Core.DTOs.CameraDto;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Validators;

[TestFixture]
public class UpdateCameraSettingValidatorTest
{
  private UpdateCameraSettingValidator _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new UpdateCameraSettingValidator();
  }

  [Test]
  public void Validate_WhenValidDto_ShouldNotHaveAnyErrors()
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.NewGuid(),
      DeviceName = "Camera 1",
      DevicePath = "/dev/video0",
      DelayedIntervalSeconds = 5
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsValid, Is.True);
      Assert.That(result.Errors, Is.Empty);
    });
  }

  [Test]
  public void Validate_WhenCanteenIdIsEmpty_ShouldHaveErrorForCanteenId()
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.Empty,
      DeviceName = "Camera 1",
      DevicePath = "/dev/video0",
      DelayedIntervalSeconds = 5
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "CanteenId");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Canteen Id is required."));
  }

  [Test]
  public void Validate_WhenDeviceNameIsEmpty_ShouldHaveErrorForDeviceName()
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.NewGuid(),
      DeviceName = "",
      DevicePath = "/dev/video0",
      DelayedIntervalSeconds = 5
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "DeviceName");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Device Name is required."));
  }

  [Test]
  public void Validate_WhenDeviceNameIsNull_ShouldHaveErrorForDeviceName()
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.NewGuid(),
      DeviceName = null!,
      DevicePath = "/dev/video0",
      DelayedIntervalSeconds = 5
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "DeviceName");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Device Name is required."));
  }

  [Test]
  public void Validate_WhenDevicePathIsEmpty_ShouldHaveErrorForDevicePath()
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.NewGuid(),
      DeviceName = "Camera 1",
      DevicePath = "",
      DelayedIntervalSeconds = 5
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "DevicePath");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Device Path is required."));
  }

  [Test]
  public void Validate_WhenDevicePathIsNull_ShouldHaveErrorForDevicePath()
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.NewGuid(),
      DeviceName = "Camera 1",
      DevicePath = null!,
      DelayedIntervalSeconds = 5
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "DevicePath");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Device Path is required."));
  }

  [TestCase(0)]
  [TestCase(-1)]
  public void Validate_WhenDelayedIntervalSecondsIsZeroOrLess_ShouldHaveErrorForDelayedIntervalSeconds(int invalidSeconds)
  {
    // Arrange
    UpdateCameraSettingDto dto = new UpdateCameraSettingDto
    {
      CanteenId = Guid.NewGuid(),
      DeviceName = "Camera 1",
      DevicePath = "/dev/video0",
      DelayedIntervalSeconds = invalidSeconds
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "DelayedIntervalSeconds");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Delayed Interval Seconds must be greater than zero."));
  }
}
