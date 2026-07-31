using FluentValidation.Results;
using LunchSpot.Application.Validators;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.PointDto;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Validators;

[TestFixture]
public class UpdateCanteenTableValidatorTest
{
  private UpdateCanteenTableValidator _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new UpdateCanteenTableValidator();
  }

  [Test]
  public void Validate_WhenValidDto_ShouldNotHaveAnyErrors()
  {
    // Arrange
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = "Table 1",
      Points = new List<UpdatePointDto>
      {
        new() { Id = 1, X = 0, Y = 0 },
        new() { Id = 2, X = 1, Y = 0 },
        new() { Id = 3, X = 1, Y = 1 },
        new() { Id = 4, X = 0, Y = 1 }
      }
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
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = "",
      Points = new List<UpdatePointDto>
      {
        new() { Id = 1, X = 0, Y = 0 },
        new() { Id = 2, X = 1, Y = 0 },
        new() { Id = 3, X = 1, Y = 1 }
      }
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
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = null!,
      Points = new List<UpdatePointDto>
      {
        new() { Id = 1, X = 0, Y = 0 },
        new() { Id = 2, X = 1, Y = 0 },
        new() { Id = 3, X = 1, Y = 1 }
      }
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
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = new string('a', 101),
      Points = new List<UpdatePointDto>
      {
        new() { Id = 1, X = 0, Y = 0 },
        new() { Id = 2, X = 1, Y = 0 },
        new() { Id = 3, X = 1, Y = 1 }
      }
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Name");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Name must not exceed 100 characters."));
  }

  [Test]
  public void Validate_WhenPointsIsNull_ShouldHaveErrorForPoints()
  {
    // Arrange
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = "Table 1",
      Points = null!
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Points");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Points list is required and cannot be empty."));
  }

  [Test]
  public void Validate_WhenPointsIsEmpty_ShouldHaveErrorForPoints()
  {
    // Arrange
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = "Table 1",
      Points = new List<UpdatePointDto>()
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Points");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("Points list is required and cannot be empty."));
  }

  [Test]
  public void Validate_WhenPointsHasLessThan3Items_ShouldHaveErrorForPoints()
  {
    // Arrange
    UpdateCanteenTableDto dto = new UpdateCanteenTableDto
    {
      Name = "Table 1",
      Points = new List<UpdatePointDto>
      {
        new() { Id = 1, X = 0, Y = 0 },
        new() { Id = 2, X = 1, Y = 0 }
      }
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "Points" && e.ErrorMessage == "A canteen table must have at least 3 boundary points.");
    Assert.That(error, Is.Not.Null);
  }
}
