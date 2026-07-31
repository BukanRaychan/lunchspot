using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class TableOccupancyServiceTest
{
    private ICanteenTableRepository _canteenTableRepository = null!;
    private IOccupancySettingRepository _occupancySettingRepository = null!;
    private IServiceScopeFactory _scopeFactory = null!;
    private IServiceScope _scope = null!;
    private IServiceProvider _serviceProvider = null!;
    private ILogger<TableOccupancyService> _logger = null!;
    private TableOccupancyService _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _canteenTableRepository = Substitute.For<ICanteenTableRepository>();
        _occupancySettingRepository = Substitute.For<IOccupancySettingRepository>();
        _logger = Substitute.For<ILogger<TableOccupancyService>>();

        _scopeFactory = Substitute.For<IServiceScopeFactory>();
        _scope = Substitute.For<IServiceScope>();
        _serviceProvider = Substitute.For<IServiceProvider>();

        _scopeFactory.CreateScope().Returns(_scope);
        _scope.ServiceProvider.Returns(_serviceProvider);
        _serviceProvider.GetService(typeof(ICanteenTableRepository)).Returns(_canteenTableRepository);
        _serviceProvider.GetService(typeof(IOccupancySettingRepository)).Returns(_occupancySettingRepository);

        _sut = new TableOccupancyService(_scopeFactory, _logger);
    }

    [TearDown]
    public void TearDown()
    {
        _scope.Dispose();
    }

    [Test]
    public async Task DetectOccupancyAsync_EmptyDetection_ReturnsAllTablesEmpty()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { MinimumOverlapThreshold = 0.5 };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point> 
            { 
                new() { Id = 1, X = 0, Y = 0 }, 
                new() { Id = 2, X = 100, Y = 0 }, 
                new() { Id = 3, X = 100, Y = 100 }, 
                new() { Id = 4, X = 0, Y = 100 }
            }
        };

        List<CanteenTable> tables = [table1];
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns(tables);

        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000,
            FrameHeight = 1000,
            People = []
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Not.Null);
    });
    Assert.That(result.Data!.Occupancies[table1.Id], Is.False);
    }

    [Test]
    public async Task DetectOccupancyAsync_PersonFullyInsideTable_ReturnsTableOccupied()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { MinimumOverlapThreshold = 0.5 };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point> 
            { 
                new() { Id = 1, X = 0, Y = 0 }, 
                new() { Id = 2, X = 100, Y = 0 }, 
                new() { Id = 3, X = 100, Y = 100 }, 
                new() { Id = 4, X = 0, Y = 100 }
            }
        };

        List<CanteenTable> tables = [table1];
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns(tables);

        DetectedPerson person = new DetectedPerson
        {
            BoundingBox = new BoundingBox { X = 25, Y = 25, Width = 50, Height = 50 }
        };

        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000,
            FrameHeight = 1000,
            People = [person]
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Not.Null);
    });
    Assert.That(result.Data!.Occupancies[table1.Id], Is.True);
    }
    
    [Test]
    public async Task DetectOccupancyAsync_PersonOverlapUnderThreshold_ReturnsTableEmpty()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { MinimumOverlapThreshold = 0.9 };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point> 
            { 
                new() { Id = 1, X = 0, Y = 0 }, 
                new() { Id = 2, X = 100, Y = 0 }, 
                new() { Id = 3, X = 100, Y = 100 }, 
                new() { Id = 4, X = 0, Y = 100 }
            }
        };

        List<CanteenTable> tables = [table1];
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns(tables);

        DetectedPerson person = new DetectedPerson
        {
            BoundingBox = new BoundingBox { X = 90, Y = 25, Width = 50, Height = 50 }
        };

        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000,
            FrameHeight = 1000,
            People = [person]
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Not.Null);
    });
    Assert.That(result.Data!.Occupancies[table1.Id], Is.False);
    }

    [Test]
    public async Task DetectOccupancyAsync_UsesCachedRepositoriesOnSubsequentCalls()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { MinimumOverlapThreshold = 0.5, CacheDuration = TimeSpan.FromMinutes(5) };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point>()
        };

        List<CanteenTable> tables = [table1];
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns(tables);

        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000,
            FrameHeight = 1000,
            People = []
        };

        // Act
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Assert
        await _occupancySettingRepository.Received(1).GetAsync();
        await _canteenTableRepository.Received(1).GetListByCanteenIdAsync(canteenId);
    }

    [Test]
    public async Task DetectOccupancyAsync_PersonBoundingBoxHasZeroWidth_ReturnsTableEmpty()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { MinimumOverlapThreshold = 0.5 });

        CanteenTable table1 = new CanteenTable
        {
            Id = Guid.NewGuid(),
            Name = "Table 1",
            Points = new List<Point>
            {
                new() { Id = 1, X = 0, Y = 0 },
                new() { Id = 2, X = 100, Y = 0 },
                new() { Id = 3, X = 100, Y = 100 },
                new() { Id = 4, X = 0, Y = 100 }
            }
        };

        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([table1]);

        DetectedPerson person = new DetectedPerson { BoundingBox = new BoundingBox { X = 5, Y = 5, Width = 0, Height = 10 } };

        DetectionResult detectionResult = new DetectionResult
        {
            People = [person]
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Occupancies[table1.Id], Is.False);
    });
  }

    [Test]
    public async Task DetectOccupancyAsync_ContainerAreaAndFrameDimensionsMismatch_OverlapStillUsesRawPixelCoordinates()
    {
        // Arrange: ContainerAreaWidth/Height is a frontend-only layout concept (table icon sizing) and
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { MinimumOverlapThreshold = 0.5 });

        CanteenTable table1 = new CanteenTable
        {
            Id = Guid.NewGuid(),
            Name = "Table 1",
            Points = new List<Point>
            {
                new() { Id = 1, X = 0, Y = 0 },
                new() { Id = 2, X = 100, Y = 0 },
                new() { Id = 3, X = 100, Y = 100 },
                new() { Id = 4, X = 0, Y = 100 }
            },
            ContainerAreaWidth = 50,
            ContainerAreaHeight = 50
        };

        List<CanteenTable> tables = [table1];
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns(tables);

        DetectedPerson person = new DetectedPerson
        {
            BoundingBox = new BoundingBox { X = 25, Y = 25, Width = 50, Height = 50 }
        };

        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000,
            FrameHeight = 1000,
            People = [person]
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

    Assert.Multiple(() =>
    {
      // Assert: despite ContainerAreaWidth/Height (50) being wildly different from FrameWidth/Height (1000),
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Occupancies[table1.Id], Is.True);
    });
  }

    [Test]
    public async Task DetectOccupancyAsync_CompletelyOutside_ReturnsEmptyAndHitsPolygonClipEmpty()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { MinimumOverlapThreshold = 0.5 });

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point> 
            { 
                new() { Id = 1, X = 0, Y = 0 }, 
                new() { Id = 2, X = 100, Y = 0 }, 
                new() { Id = 3, X = 100, Y = 100 }, 
                new() { Id = 4, X = 0, Y = 100 } 
            }
        };
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([table1]);

        DetectedPerson person = new DetectedPerson { BoundingBox = new BoundingBox { X = 200, Y = 200, Width = 10, Height = 10 } };
        
        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000, FrameHeight = 1000,
            People = [person]
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Assert
        Assert.That(result.Data!.Occupancies[table1.Id], Is.False);
    }

    [Test]
    public async Task DetectOccupancyAsync_EdgeTouch_HitsPolygonAreaZero()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { MinimumOverlapThreshold = 0.5 });

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point> 
            { 
                new() { Id = 1, X = 0, Y = 0 }, 
                new() { Id = 2, X = 100, Y = 0 }, 
                new() { Id = 3, X = 100, Y = 100 }, 
                new() { Id = 4, X = 0, Y = 100 } 
            }
        };
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([table1]);

        DetectedPerson person = new DetectedPerson { BoundingBox = new BoundingBox { X = 100, Y = 0, Width = 10, Height = 10 } };
        
        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000, FrameHeight = 1000,
            People = [person]
        };

        // Act
        OperationResultDto<TableOccupancyResult> result = await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Assert
        Assert.That(result.Data!.Occupancies[table1.Id], Is.False);
    }

    [Test]
    public async Task DetectOccupancyAsync_TableHasNoName_LogsUsingId()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { MinimumOverlapThreshold = 0.5 });

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "",
            Points = new List<Point>()
        };
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([table1]);
        
        DetectionResult detectionResult = new DetectionResult { People = [] };

        // Act
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Assert
        _logger.Received(1).Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Is<object>(o => o.ToString()!.Contains(table1.Id.ToString())),
            null,
            Arg.Any<Func<object, Exception?, string>>());
    }
    [Test]
    public async Task InvalidateTableCache_RemovesCanteenFromCache_ForcesNextDetectionToQueryDb()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { MinimumOverlapThreshold = 0.5, CacheDuration = TimeSpan.FromMinutes(5) };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table1 = new CanteenTable 
        { 
            Id = Guid.NewGuid(), 
            Name = "Table 1", 
            Points = new List<Point>()
        };

        List<CanteenTable> tables = [table1];
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns(tables);

        DetectionResult detectionResult = new DetectionResult
        {
            FrameWidth = 1000,
            FrameHeight = 1000,
            People = []
        };

        // Act 1: Initial call should query DB and populate cache
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);
        
        // Act 2: Second call should use cache (no extra DB query)
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Act 3: Invalidate cache for this canteen
        _sut.InvalidateTableCache(canteenId);

        // Act 4: Third call should query DB again because cache was wiped
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Assert
        await _canteenTableRepository.Received(2).GetListByCanteenIdAsync(canteenId);
    }

    [Test]
    public async Task InvalidateSettingCache_ClearsCache_ForcesRefetchOnNextCall()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { MinimumOverlapThreshold = 0.5 };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table1 = new CanteenTable { Id = Guid.NewGuid(), Points = new List<Point>() };
        _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([table1]);

        DetectionResult detectionResult = new DetectionResult { People = [] };

        // Act 1: Initial call (populates cache)
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Act 2: Immediate second call (should hit cache)
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Act 3: Invalidate setting cache
        _sut.InvalidateSettingCache();

        // Act 4: Third call should query DB again for setting because cache was wiped
        await _sut.DetectOccupancyAsync(canteenId, detectionResult);

        // Assert
        await _occupancySettingRepository.Received(2).GetAsync();
    }
}
