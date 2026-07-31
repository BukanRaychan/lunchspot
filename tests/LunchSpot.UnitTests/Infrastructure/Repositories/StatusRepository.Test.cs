using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Repositories;

[TestFixture]
public class StatusRepositoryTest
{
  private AppDbContext _dbContext = null!;
  private StatusRepository _sut = null!;
  private static readonly string[] _expected = ["Available", "Occupied"];

  [SetUp]
  public void SetUp()
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;

    _dbContext = new AppDbContext(options);
    _sut = new StatusRepository(_dbContext);
  }

  [TearDown]
  public void TearDown()
  {
    _dbContext.Dispose();
  }

  [Test]
  public async Task GetAllAsync_NoStatuses_ReturnsEmptyList()
  {
    // Act
    List<Status> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Is.Empty);
  }

  [Test]
  public async Task GetAllAsync_HasStatuses_ReturnsAllStatuses()
  {
    // Arrange
    _dbContext.Statuses.AddRange(
      new Status { Name = "Available" },
      new Status { Name = "Occupied" }
    );
    await _dbContext.SaveChangesAsync();

    // Act
    List<Status> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Has.Count.EqualTo(2));
    Assert.That(result.Select(s => s.Name), Is.EquivalentTo(_expected));
  }

  [Test]
  public async Task GetById_StatusDoesNotExist_ReturnsNull()
  {
    // Act
    Status? result = await _sut.GetById(999);

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task GetById_StatusExists_ReturnsMatchingStatus()
  {
    // Arrange
    Status status = new() { Name = "Maintenance" };
    _dbContext.Statuses.Add(status);
    await _dbContext.SaveChangesAsync();

    // Act
    Status? result = await _sut.GetById(status.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result!.Name, Is.EqualTo("Maintenance"));
  }
}
