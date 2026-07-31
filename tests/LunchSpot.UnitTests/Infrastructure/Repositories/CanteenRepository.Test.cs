using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Repositories;

[TestFixture]
public class CanteenRepositoryTest
{
  private AppDbContext _dbContext = null!;
  private CanteenRepository _sut = null!;
  private static readonly string[] _expected = ["Canteen A", "Canteen B"];

  [SetUp]
  public void SetUp()
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;

    _dbContext = new AppDbContext(options);
    _sut = new CanteenRepository(_dbContext);
  }

  [TearDown]
  public void TearDown()
  {
    _dbContext.Dispose();
  }

  [Test]
  public async Task CreateAsync_Called_PersistsTheCanteenAndReturnsIt()
  {
    // Arrange
    Canteen canteen = new() { Name = "New Canteen" };

    // Act
    Canteen result = await _sut.CreateAsync(canteen);
    Canteen? persisted = await _dbContext.Canteens.FindAsync(canteen.Id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result, Is.SameAs(canteen));
      Assert.That(persisted, Is.Not.Null);
    });
  }

  [Test]
  public async Task DeleteAsync_CanteenExists_RemovesTheCanteen()
  {
    // Arrange
    Canteen canteen = new() { Name = "To Delete" };
    _dbContext.Canteens.Add(canteen);
    await _dbContext.SaveChangesAsync();

    // Act
    await _sut.DeleteAsync(canteen.Id);

    // Assert
    Assert.That(await _dbContext.Canteens.FindAsync(canteen.Id), Is.Null);
  }

  [Test]
  public void DeleteAsync_CanteenDoesNotExist_DoesNotThrow()
  {
    // Act & Assert
    Assert.DoesNotThrowAsync(() => _sut.DeleteAsync(Guid.NewGuid()));
  }

  [Test]
  public async Task GetAllAsync_NoCanteensExist_ReturnsEmptyList()
  {
    // Act
    List<Canteen> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Is.Empty);
  }

  [Test]
  public async Task GetAllAsync_CanteensExist_ReturnsAllPersistedCanteens()
  {
    // Arrange
    _dbContext.Canteens.AddRange(
      new Canteen { Name = "Canteen A" },
      new Canteen { Name = "Canteen B" });
    await _dbContext.SaveChangesAsync();

    // Act
    List<Canteen> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Has.Count.EqualTo(2));
    Assert.That(result.Select(c => c.Name), Is.EquivalentTo(_expected));
  }

  [Test]
  public async Task GetById_CanteenDoesNotExist_ReturnsNull()
  {
    // Act
    Canteen? result = await _sut.GetById(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task GetById_CanteenExists_ReturnsTheMatchingCanteen()
  {
    // Arrange
    Canteen canteen = new() { Name = "Main Canteen" };
    _dbContext.Canteens.Add(canteen);
    await _dbContext.SaveChangesAsync();

    // Act
    Canteen? result = await _sut.GetById(canteen.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result!.Name, Is.EqualTo("Main Canteen"));
  }

  [Test]
  public async Task GetById_CanteenHasTablesWithStatus_IncludesCanteenTablesAndTheirStatus()
  {
    // Arrange
    Status status = new() { Name = "Available" };
    Canteen canteen = new() { Name = "Main Canteen" };
    CanteenTable table = new() { Canteen = canteen, CanteenId = canteen.Id, Status = status };
    canteen.CanteenTables.Add(table);

    _dbContext.Statuses.Add(status);
    _dbContext.Canteens.Add(canteen);
    _dbContext.CanteenTables.Add(table);
    await _dbContext.SaveChangesAsync();

    // Act
    Canteen? result = await _sut.GetById(canteen.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result!.CanteenTables, Has.Count.EqualTo(1));
    CanteenTable resultTable = result.CanteenTables.Single();
    Assert.That(resultTable.Status, Is.Not.Null);
    Assert.That(resultTable.Status!.Name, Is.EqualTo("Available"));
  }

  [Test]
  public async Task GetPagedAsync_MoreRecordsThanPageSize_ReturnsOnlyThePageSizeRequested()
  {
    // Arrange
    for (int i = 0; i < 5; i++)
    {
      _dbContext.Canteens.Add(new Canteen { Name = $"Canteen {i}" });
    }
    await _dbContext.SaveChangesAsync();

    // Act
    PagedResponseDto<Canteen> result = await _sut.GetPagedAsync(new PaginationQueryDto { PageNumber = 1, PageSize = 2 });

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Data, Has.Count.EqualTo(2));
      Assert.That(result.TotalRecords, Is.EqualTo(5));
    });
  }

  [Test]
  public async Task GetPagedAsync_PageNumberBeyondFirstPage_ReturnsTheRequestedPage()
  {
    // Arrange
    for (int i = 0; i < 5; i++)
    {
      _dbContext.Canteens.Add(new Canteen { Name = $"Canteen {i}" });
    }
    await _dbContext.SaveChangesAsync();

    // Act
    PagedResponseDto<Canteen> result = await _sut.GetPagedAsync(new PaginationQueryDto { PageNumber = 3, PageSize = 2 });

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.PageNumber, Is.EqualTo(3));
      Assert.That(result.Data, Has.Count.EqualTo(1));
    });
  }

  [Test]
  public async Task IsExist_CanteenDoesNotExist_ReturnsFalse()
  {
    // Act
    bool result = await _sut.IsExist(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.False);
  }

  [Test]
  public async Task IsExist_CanteenExists_ReturnsTrue()
  {
    // Arrange
    Canteen canteen = new() { Name = "Main Canteen" };
    _dbContext.Canteens.Add(canteen);
    await _dbContext.SaveChangesAsync();

    // Act
    bool result = await _sut.IsExist(canteen.Id);

    // Assert
    Assert.That(result, Is.True);
  }

  [Test]
  public async Task UpdateAsync_CanteenDoesNotExist_ReturnsNull()
  {
    // Act
    Canteen? result = await _sut.UpdateAsync(Guid.NewGuid(), new Canteen { Name = "Doesn't matter" });

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task UpdateAsync_CanteenExists_PersistsTheUpdatedValues()
  {
    // Arrange
    Canteen existing = new() { Name = "Old Name" };
    _dbContext.Canteens.Add(existing);
    await _dbContext.SaveChangesAsync();

    // Act
    Canteen? result = await _sut.UpdateAsync(existing.Id, new Canteen { Name = "New Name" });
    Canteen? persisted = await _dbContext.Canteens.FindAsync(existing.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.Multiple(() =>
    {
      Assert.That(result!.Name, Is.EqualTo("New Name"));
      Assert.That(persisted!.Name, Is.EqualTo("New Name"));
    });
  }
}
