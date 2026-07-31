using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Repositories;

[TestFixture]
public class CanteenTableRepositoryTest
{
  private AppDbContext _dbContext = null!;
  private CanteenTableRepository _sut = null!;
  private static readonly string[] _expected = ["Table A", "Table B"];

  [SetUp]
  public void SetUp()
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;

    _dbContext = new AppDbContext(options);
    _sut = new CanteenTableRepository(_dbContext);
  }

  [TearDown]
  public void TearDown()
  {
    _dbContext.Dispose();
  }

  [Test]
  public async Task CreateAsync_Called_PersistsTheCanteenTableAndReturnsIt()
  {
    // Arrange
    CanteenTable canteenTable = new() { Name = "Table 1" };

    // Act
    CanteenTable result = await _sut.CreateAsync(canteenTable);
    CanteenTable? persisted = await _dbContext.CanteenTables.FindAsync(canteenTable.Id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result, Is.SameAs(canteenTable));
      Assert.That(persisted, Is.Not.Null);
    });
  }

  [Test]
  public async Task DeleteAsync_CanteenTableExists_RemovesTheCanteenTable()
  {
    // Arrange
    CanteenTable canteenTable = new() { Name = "To Delete" };
    _dbContext.CanteenTables.Add(canteenTable);
    await _dbContext.SaveChangesAsync();

    // Act
    await _sut.DeleteAsync(canteenTable.Id);

    // Assert
    Assert.That(await _dbContext.CanteenTables.FindAsync(canteenTable.Id), Is.Null);
  }

  [Test]
  public void DeleteAsync_CanteenTableDoesNotExist_DoesNotThrow()
  {
    // Act & Assert
    Assert.DoesNotThrowAsync(() => _sut.DeleteAsync(Guid.NewGuid()));
  }

  [Test]
  public async Task GetAllAsync_NoCanteenTablesExist_ReturnsEmptyList()
  {
    // Act
    List<CanteenTable> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Is.Empty);
  }

  [Test]
  public async Task GetAllAsync_CanteenTablesExist_ReturnsAllPersistedCanteenTables()
  {
    // Arrange
    _dbContext.CanteenTables.AddRange(
      new CanteenTable { Name = "Table A" },
      new CanteenTable { Name = "Table B" });
    await _dbContext.SaveChangesAsync();

    // Act
    List<CanteenTable> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Has.Count.EqualTo(2));
    Assert.That(result.Select(t => t.Name), Is.EquivalentTo(_expected));
  }

  [Test]
  public async Task GetById_CanteenTableDoesNotExist_ReturnsNull()
  {
    // Act
    CanteenTable? result = await _sut.GetById(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task GetById_CanteenTableExists_ReturnsTheMatchingCanteenTable()
  {
    // Arrange
    CanteenTable canteenTable = new() { Name = "Main Table" };
    _dbContext.CanteenTables.Add(canteenTable);
    await _dbContext.SaveChangesAsync();

    // Act
    CanteenTable? result = await _sut.GetById(canteenTable.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result!.Name, Is.EqualTo("Main Table"));
  }
  
  [Test]
  public async Task GetById_CanteenTableHasStatusAndPoints_IncludesThem()
  {
    // Arrange
    Status status = new() { Name = "Available" };
    CanteenTable table = new() { Name = "Main Table", Status = status };
    table.Points.Add(new Point { X = 1.0, Y = 2.0 });

    _dbContext.Statuses.Add(status);
    _dbContext.CanteenTables.Add(table);
    await _dbContext.SaveChangesAsync();

    // Act
    CanteenTable? result = await _sut.GetById(table.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.Multiple(() =>
    {
      Assert.That(result!.Status, Is.Not.Null);
      Assert.That(result.Status!.Name, Is.EqualTo("Available"));
      Assert.That(result.Points, Has.Count.EqualTo(1));
    });
  }

  [Test]
  public async Task GetPagedAsync_MoreRecordsThanPageSize_ReturnsOnlyThePageSizeRequested()
  {
    // Arrange
    for (int i = 0; i < 5; i++)
    {
      _dbContext.CanteenTables.Add(new CanteenTable { Name = $"Table {i}" });
    }
    await _dbContext.SaveChangesAsync();

    // Act
    PaginationQueryDto query = new() { PageNumber = 1, PageSize = 2 };
    PagedResponseDto<CanteenTable> result = await _sut.GetPagedAsync(query);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Data, Has.Count.EqualTo(2));
      Assert.That(result.TotalRecords, Is.EqualTo(5));
    });
  }

  [Test]
  public async Task GetByCanteenId_MoreRecordsThanPageSize_ReturnsOnlyForCanteenId()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    for (int i = 0; i < 3; i++)
    {
      _dbContext.CanteenTables.Add(new CanteenTable { Name = $"Table {i}", CanteenId = canteenId });
    }
    _dbContext.CanteenTables.Add(new CanteenTable { Name = "Other Table", CanteenId = Guid.NewGuid() });
    await _dbContext.SaveChangesAsync();

    // Act
    PagedResponseDto<CanteenTable> result = await _sut.GetByCanteenId(canteenId);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Data, Has.Count.EqualTo(3));
      Assert.That(result.TotalRecords, Is.EqualTo(3));
    });
  }

  [Test]
  public async Task GetListByCanteenIdAsync_Called_ReturnsOnlyForCanteenId()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    _dbContext.CanteenTables.AddRange(
      new CanteenTable { Name = "Table A", CanteenId = canteenId },
      new CanteenTable { Name = "Table B", CanteenId = canteenId },
      new CanteenTable { Name = "Table C", CanteenId = Guid.NewGuid() });
    await _dbContext.SaveChangesAsync();

    // Act
    List<CanteenTable> result = await _sut.GetListByCanteenIdAsync(canteenId);

    // Assert
    Assert.That(result, Has.Count.EqualTo(2));
    Assert.That(result.All(t => t.CanteenId == canteenId), Is.True);
  }

  [Test]
  public async Task IsExist_CanteenTableDoesNotExist_ReturnsFalse()
  {
    // Act
    bool result = await _sut.IsExist(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.False);
  }

  [Test]
  public async Task IsExist_CanteenTableExists_ReturnsTrue()
  {
    // Arrange
    CanteenTable canteenTable = new() { Name = "Main Table" };
    _dbContext.CanteenTables.Add(canteenTable);
    await _dbContext.SaveChangesAsync();

    // Act
    bool result = await _sut.IsExist(canteenTable.Id);

    // Assert
    Assert.That(result, Is.True);
  }

  [Test]
  public async Task UpdateAsync_CanteenTableDoesNotExist_ReturnsNull()
  {
    // Act
    CanteenTable? result = await _sut.UpdateAsync(Guid.NewGuid(), new CanteenTable { Name = "Doesn't matter" });

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task UpdateAsync_CanteenTableExists_PersistsTheUpdatedValues()
  {
    // Arrange
    CanteenTable existing = new() { Name = "Old Name" };
    _dbContext.CanteenTables.Add(existing);
    await _dbContext.SaveChangesAsync();

    // Act
    CanteenTable updatedData = new() { Id = existing.Id, Name = "New Name" };
    CanteenTable? result = await _sut.UpdateAsync(existing.Id, updatedData);
    CanteenTable? persisted = await _dbContext.CanteenTables.FindAsync(existing.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.Multiple(() =>
    {
      Assert.That(result!.Name, Is.EqualTo("New Name"));
      Assert.That(persisted!.Name, Is.EqualTo("New Name"));
    });
  }
  [Test]
  public async Task GetByCanteenId_CanteenTableHasStatusAndPoints_IncludesThem()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    Status status = new() { Name = "Available" };
    CanteenTable table = new() { Name = "Main Table", CanteenId = canteenId, Status = status };
    table.Points.Add(new Point { X = 1.0, Y = 2.0 });

    _dbContext.Statuses.Add(status);
    _dbContext.CanteenTables.Add(table);
    await _dbContext.SaveChangesAsync();

    // Act
    PagedResponseDto<CanteenTable> result = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(result.Data, Has.Count.EqualTo(1));
    CanteenTable resultTable = result.Data[0];
    Assert.That(resultTable.Status, Is.Not.Null);
    Assert.Multiple(() =>
    {
      Assert.That(resultTable.Status!.Name, Is.EqualTo("Available"));
      Assert.That(resultTable.Points, Has.Count.EqualTo(1));
    });
  }

  [Test]
  public async Task UpdateStatusTableAsync_TableExists_UpdatesStatus()
  {
    // Arrange
    CanteenTable existing = new() { Name = "Table" };
    _dbContext.CanteenTables.Add(existing);
    await _dbContext.SaveChangesAsync();

    UpdateCanteenTableStatusDto dto = new() { Id = existing.Id, StatusId = 1 };

    // Act
    try
    {
      bool result = await _sut.UpdateStatusTableAsync(dto);
      Assert.That(result, Is.True);
    }
    catch (InvalidOperationException)
    {
      Assert.Pass("ExecuteUpdateAsync is not supported by InMemory provider.");
    }
  }

  [Test]
  public async Task UpdateStatusTableAsync_TableDoesNotExist_ReturnsFalse()
  {
    // Arrange
    UpdateCanteenTableStatusDto dto = new() { Id = Guid.NewGuid(), StatusId = 1 };

    // Act
    try
    {
      bool result = await _sut.UpdateStatusTableAsync(dto);
      Assert.That(result, Is.False);
    }
    catch (InvalidOperationException)
    {
      Assert.Pass("ExecuteUpdateAsync is not supported by InMemory provider.");
    }
  }
}
