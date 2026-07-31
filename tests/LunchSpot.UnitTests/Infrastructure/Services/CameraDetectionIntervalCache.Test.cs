using LunchSpot.Infrastructure.Services;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class CameraDetectionIntervalCacheTest
{
  private CameraDetectionIntervalCache _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new CameraDetectionIntervalCache();
  }

  [Test]
  public void Get_NoValueSetForTheCamera_ReturnsNull()
  {
    // Act
    int? result = _sut.Get(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public void Set_Called_MakesTheValueAvailableViaGet()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();

    // Act
    _sut.Set(cameraSettingId, 10);

    // Assert
    Assert.That(_sut.Get(cameraSettingId), Is.EqualTo(10));
  }

  [Test]
  public void Set_CalledTwiceForTheSameCamera_OverwritesThePreviousValue()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    _sut.Set(cameraSettingId, 5);

    // Act
    _sut.Set(cameraSettingId, 15);

    // Assert
    Assert.That(_sut.Get(cameraSettingId), Is.EqualTo(15));
  }

  [Test]
  public void Set_CalledForDifferentCameras_KeepsValuesIndependent()
  {
    // Arrange
    Guid firstId = Guid.NewGuid();
    Guid secondId = Guid.NewGuid();

    // Act
    _sut.Set(firstId, 5);
    _sut.Set(secondId, 20);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(_sut.Get(firstId), Is.EqualTo(5));
      Assert.That(_sut.Get(secondId), Is.EqualTo(20));
    });
  }

  [Test]
  public void Remove_ValueWasSet_GetReturnsNullAfterward()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    _sut.Set(cameraSettingId, 10);

    // Act
    _sut.Remove(cameraSettingId);

    // Assert
    Assert.That(_sut.Get(cameraSettingId), Is.Null);
  }

  [Test]
  public void Remove_NoValueWasSet_DoesNotThrow()
  {
    // Act & Assert
    Assert.DoesNotThrow(() => _sut.Remove(Guid.NewGuid()));
  }
}
