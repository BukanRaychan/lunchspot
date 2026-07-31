using FluentValidation.Results;
using LunchSpot.Application.Validators;
using LunchSpot.Core.DTOs.CanteenDto;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Validators;

[TestFixture]
public class UpdateCanteenValidatorTest
{
  private UpdateCanteenValidator _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new UpdateCanteenValidator();
  }

  [Test]
  public void Validate_WhenValidDto_ShouldNotHaveAnyErrors()
  {
    // Arrange
    UpdateCanteenDto dto = new UpdateCanteenDto
    {
      Name = "Main Canteen"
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
  public void Validate_WhenNameIsEmpty_ShouldHaveErrorForName()
  {
    // Arrange
    UpdateCanteenDto dto = new UpdateCanteenDto
    {
      Name = ""
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Name");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Name is required."));
  }

  [Test]
  public void Validate_WhenNameIsNull_ShouldHaveErrorForName()
  {
    // Arrange
    UpdateCanteenDto dto = new UpdateCanteenDto
    {
      Name = null!
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Name");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Name is required."));
  }

  [Test]
  public void Validate_WhenNameExceeds100Characters_ShouldHaveErrorForName()
  {
    // Arrange
    UpdateCanteenDto dto = new UpdateCanteenDto
    {
      Name = new string('a', 101)
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Name");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Name must not exceed 100 characters."));
  }
}
