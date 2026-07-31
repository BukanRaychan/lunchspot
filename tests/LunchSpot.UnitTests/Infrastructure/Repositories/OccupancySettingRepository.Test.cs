using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Repositories;

[TestFixture]
public class OccupancySettingRepositoryTest
{
  private AppDbContext _dbContext = null!;
  private OccupancySettingRepository _sut = null!;

  [SetUp]
  public void SetUp()
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;

    _dbContext = new AppDbContext(options);
    _sut = new OccupancySettingRepository(_dbContext);
  }

  [TearDown]
  public void TearDown()
  {
    _dbContext.Dispose();
  }

  [Test]
  public async Task GetAsync_NoSettingExists_CreatesAndReturnsNewSetting()
  {
    // Act
    OccupancySetting result = await _sut.GetAsync();
    OccupancySetting? persisted = await _dbContext.OccupancySettings.FirstOrDefaultAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result, Is.Not.Null);
      Assert.That(persisted, Is.Not.Null);
      Assert.That(result, Is.SameAs(persisted));
    });
  }

  [Test]
  public async Task GetAsync_SettingExists_ReturnsExistingSetting()
  {
    // Arrange
    OccupancySetting existingSetting = new OccupancySetting();
    _dbContext.OccupancySettings.Add(existingSetting);
    await _dbContext.SaveChangesAsync();

    // Act
    OccupancySetting result = await _sut.GetAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result, Is.Not.Null);
      Assert.That(result.Id, Is.EqualTo(existingSetting.Id));
      Assert.That(result, Is.SameAs(existingSetting));
    });
  }

  [Test]
  public async Task UpdateAsync_UpdatesExistingSetting()
  {
    // Arrange
    OccupancySetting existingSetting = new OccupancySetting { MinimumOverlapThreshold = 0.5 };
    _dbContext.OccupancySettings.Add(existingSetting);
    await _dbContext.SaveChangesAsync();

    OccupancySetting updatedSetting = new OccupancySetting
    {
        PersonEnterThresholdSeconds = 10,
        PersonExitThresholdSeconds = 10,
        MinimumOverlapThreshold = 0.8,
        CacheDuration = TimeSpan.FromMinutes(2)
    };

    // Act
    OccupancySetting result = await _sut.UpdateAsync(updatedSetting);

    // Assert
    OccupancySetting? persisted = await _dbContext.OccupancySettings.FirstOrDefaultAsync();
    
    Assert.Multiple(() =>
    {
      Assert.That(result, Is.Not.Null);
      Assert.That(persisted, Is.Not.Null);
      Assert.That(result.MinimumOverlapThreshold, Is.EqualTo(0.8));
      Assert.That(result.PersonEnterThresholdSeconds, Is.EqualTo(10));
      Assert.That(persisted!.MinimumOverlapThreshold, Is.EqualTo(0.8));
    });
  }
}
