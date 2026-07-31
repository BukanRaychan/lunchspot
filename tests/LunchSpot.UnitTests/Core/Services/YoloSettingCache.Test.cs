using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Core.Services;

[TestFixture]
public class YoloSettingCacheTest
{
  private YoloSettingCache _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _sut = new YoloSettingCache();
  }

  [Test]
  public void CurrentValue_SetWasNeverCalled_ReturnsDefaultSetting()
  {
    // Act
    YoloSetting result = _sut.CurrentValue;

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.ConfidenceThreshold, Is.EqualTo(0.25));
      Assert.That(result.IouThreshold, Is.EqualTo(0.7));
    });
  }

  [Test]
  public void Set_Called_UpdatesCurrentValue()
  {
    // Arrange
    YoloSetting updated = new YoloSetting { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };

    // Act
    _sut.Set(updated);

    // Assert
    Assert.That(_sut.CurrentValue, Is.SameAs(updated));
  }
}
