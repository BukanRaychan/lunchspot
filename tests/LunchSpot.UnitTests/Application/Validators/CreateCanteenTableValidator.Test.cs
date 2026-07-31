using FluentValidation.Results;
using LunchSpot.Application.Validators;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.PointDto;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Validators;

[TestFixture]
public class CreateCanteenTableValidatorTest
{
  private CreateCanteenTableValidator _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new CreateCanteenTableValidator();
  }

  [Test]
  public void Validate_WhenValidDto_ShouldNotHaveAnyErrors()
  {
    // Arrange
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
      Name = "Table 1",
      Points = new List<CreatePointDto>
      {
        new() { X = 0, Y = 0 },
        new() { X = 1, Y = 0 },
        new() { X = 1, Y = 1 },
        new() { X = 0, Y = 1 }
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
  public void Validate_WhenCanteenIdIsEmpty_ShouldHaveErrorForCanteenId()
  {
    // Arrange
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.Empty,
      Name = "Table 1",
      Points = new List<CreatePointDto>
      {
        new() { X = 0, Y = 0 },
        new() { X = 1, Y = 0 },
        new() { X = 1, Y = 1 }
      }
    };

    // Act
    ValidationResult result = _sut.Validate(dto);

    // Assert
    Assert.That(result.IsValid, Is.False);
    ValidationFailure? error = result.Errors.FirstOrDefault(e => e.PropertyName == "CanteenId");
    Assert.That(error, Is.Not.Null);
    Assert.That(error!.ErrorMessage, Is.EqualTo("CanteenId is required."));
  }

  [Test]
  public void Validate_WhenNameIsEmpty_ShouldHaveErrorForName()
  {
    // Arrange
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
      Name = "",
      Points = new List<CreatePointDto>
      {
        new() { X = 0, Y = 0 },
        new() { X = 1, Y = 0 },
        new() { X = 1, Y = 1 }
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
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
      Name = null!,
      Points = new List<CreatePointDto>
      {
        new() { X = 0, Y = 0 },
        new() { X = 1, Y = 0 },
        new() { X = 1, Y = 1 }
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
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
      Name = new string('a', 101),
      Points = new List<CreatePointDto>
      {
        new() { X = 0, Y = 0 },
        new() { X = 1, Y = 0 },
        new() { X = 1, Y = 1 }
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
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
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
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
      Name = "Table 1",
      Points = new List<CreatePointDto>()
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
    CreateCanteenTableDto dto = new CreateCanteenTableDto
    {
      CanteenId = Guid.NewGuid(),
      Name = "Table 1",
      Points = new List<CreatePointDto>
      {
        new() { X = 0, Y = 0 },
        new() { X = 1, Y = 0 }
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
