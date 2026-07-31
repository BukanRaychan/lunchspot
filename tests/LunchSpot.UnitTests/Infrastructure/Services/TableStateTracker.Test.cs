using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.DetectionDto;
using LunchSpot.Core.Enums;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class TableStateTrackerTest
{
    private ICanteenTableRepository _canteenTableRepository = null!;
    private IOccupancySettingRepository _occupancySettingRepository = null!;
    private ITableStatusBroadcaster _broadcaster = null!;
    private IServiceScopeFactory _scopeFactory = null!;
    private IServiceScope _scope = null!;
    private IServiceProvider _serviceProvider = null!;
    private ILogger<TableStateTracker> _logger = null!;
    private TableStateTracker _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _canteenTableRepository = Substitute.For<ICanteenTableRepository>();
        _occupancySettingRepository = Substitute.For<IOccupancySettingRepository>();
        _broadcaster = Substitute.For<ITableStatusBroadcaster>();
        _logger = Substitute.For<ILogger<TableStateTracker>>();
        
        _scopeFactory = Substitute.For<IServiceScopeFactory>();
        _scope = Substitute.For<IServiceScope>();
        _serviceProvider = Substitute.For<IServiceProvider>();

        _scopeFactory.CreateScope().Returns(_scope);
        _scope.ServiceProvider.Returns(_serviceProvider);
        _serviceProvider.GetService(typeof(ICanteenTableRepository)).Returns(_canteenTableRepository);
        _serviceProvider.GetService(typeof(IOccupancySettingRepository)).Returns(_occupancySettingRepository);
        _serviceProvider.GetService(typeof(ITableStatusBroadcaster)).Returns(_broadcaster);

        _sut = new TableStateTracker(_scopeFactory, _logger);
    }

    [TearDown]
    public void TearDown()
    {
        _scope.Dispose();
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_DetectionMatchesDb_DoesNothing()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonEnterThresholdSeconds = 0 });

        CanteenTable table = new CanteenTable { Id = tableId, StatusId = (int)StatusEnum.Available };
        TableOccupancyResult result = new TableOccupancyResult
        {
            EvaluatedTables = [table],
            Occupancies = new Dictionary<Guid, bool> { { tableId, false } }
        };

        // Act
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateStatusTableAsync(default!);
        await _broadcaster.DidNotReceiveWithAnyArgs().BroadcastTableStatusAsync(default, default!);
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_StateDiffersButBelowThreshold_TracksStateButDoesNotUpdate()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonEnterThresholdSeconds = 9999 });

        CanteenTable table = new CanteenTable { Id = tableId, StatusId = (int)StatusEnum.Available };
        TableOccupancyResult result = new TableOccupancyResult
        {
            EvaluatedTables = [table],
            Occupancies = new Dictionary<Guid, bool> { { tableId, true } }
        };

        // Act
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateStatusTableAsync(default!);
        await _broadcaster.DidNotReceiveWithAnyArgs().BroadcastTableStatusAsync(default, default!);
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_StateDiffersAndMeetsThreshold_UpdatesDbAndBroadcasts()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonEnterThresholdSeconds = -1 });

        CanteenTable table = new CanteenTable { Id = tableId, CanteenId = canteenId, StatusId = (int)StatusEnum.Available };
        TableOccupancyResult result = new TableOccupancyResult
        {
            EvaluatedTables = [table],
            Occupancies = new Dictionary<Guid, bool> { { tableId, true } }
        };

        _canteenTableRepository.UpdateStatusTableAsync(Arg.Any<UpdateCanteenTableStatusDto>()).Returns(true);

        // Act
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _canteenTableRepository.Received(1).UpdateStatusTableAsync(Arg.Is<UpdateCanteenTableStatusDto>(
            dto => dto.Id == tableId && dto.StatusId == (int)StatusEnum.Occupied));

        await _broadcaster.Received(1).BroadcastTableStatusAsync(canteenId, Arg.Is<DetectionResultDto>(
            dto => dto.CanteenTableId == tableId && dto.Status != null && dto.Status.Id == (int)StatusEnum.Occupied));
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_StateFlickers_ResetsTimerAndDoesNotUpdate()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonEnterThresholdSeconds = 9999, PersonExitThresholdSeconds = 9999 });

        CanteenTable table = new CanteenTable { Id = tableId, StatusId = (int)StatusEnum.Available };
        
        TableOccupancyResult result1 = new TableOccupancyResult 
        { 
            EvaluatedTables = [table],
            Occupancies = new Dictionary<Guid, bool> { { tableId, true } }
        };

        TableOccupancyResult result2 = new TableOccupancyResult 
        { 
            EvaluatedTables = [table],
            Occupancies = new Dictionary<Guid, bool> { { tableId, false } }
        };

        // Act
        await _sut.ProcessOccupancyResultAsync(result1);
        await _sut.ProcessOccupancyResultAsync(result2);

        // Assert
        await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateStatusTableAsync(default!);
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_UsesCachedSettingOnSubsequentCalls()
    {
        // Arrange
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { CacheDuration = TimeSpan.FromMinutes(5) });

        TableOccupancyResult result = new TableOccupancyResult
        {
            EvaluatedTables = [],
            Occupancies = new Dictionary<Guid, bool>()
        };

        // Act
        await _sut.ProcessOccupancyResultAsync(result);
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _occupancySettingRepository.Received(1).GetAsync();
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_TableNotInEvaluatedList_SkipsProcessing()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonEnterThresholdSeconds = 0 });

        TableOccupancyResult result = new TableOccupancyResult
        {
            EvaluatedTables = [],
            Occupancies = new Dictionary<Guid, bool> { { tableId, true } }
        };

        // Act
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateStatusTableAsync(default!);
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_DbStateChangesExternally_FlipsTrackedState()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonEnterThresholdSeconds = 9999, PersonExitThresholdSeconds = 9999 });

        CanteenTable table1 = new CanteenTable { Id = tableId, StatusId = (int)StatusEnum.Available };
        TableOccupancyResult result1 = new TableOccupancyResult 
        { 
            EvaluatedTables = [table1],
            Occupancies = new Dictionary<Guid, bool> { { tableId, true } }
        };

        CanteenTable table2 = new CanteenTable { Id = tableId, StatusId = (int)StatusEnum.Occupied };
        TableOccupancyResult result2 = new TableOccupancyResult 
        { 
            EvaluatedTables = [table2],
            Occupancies = new Dictionary<Guid, bool> { { tableId, false } }
        };

        // Act
        await _sut.ProcessOccupancyResultAsync(result1);
        await _sut.ProcessOccupancyResultAsync(result2);

        // Assert
        await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateStatusTableAsync(default!);
    }

    [Test]
    public async Task ProcessOccupancyResultAsync_StateDiffersAndMeetsExitThreshold_UpdatesToAvailable()
    {
        // Arrange
        Guid tableId = Guid.NewGuid();
        Guid canteenId = Guid.NewGuid();
        _occupancySettingRepository.GetAsync().Returns(new OccupancySetting { PersonExitThresholdSeconds = -1 });

        CanteenTable table = new CanteenTable { Id = tableId, CanteenId = canteenId, StatusId = (int)StatusEnum.Occupied };
        TableOccupancyResult result = new TableOccupancyResult
        {
            EvaluatedTables = [table],
            Occupancies = new Dictionary<Guid, bool> { { tableId, false } }
        };

        _canteenTableRepository.UpdateStatusTableAsync(Arg.Any<UpdateCanteenTableStatusDto>()).Returns(true);

        // Act
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _canteenTableRepository.Received(1).UpdateStatusTableAsync(Arg.Is<UpdateCanteenTableStatusDto>(
            dto => dto.Id == tableId && dto.StatusId == (int)StatusEnum.Available));

        await _broadcaster.Received(1).BroadcastTableStatusAsync(canteenId, Arg.Is<DetectionResultDto>(
            dto => dto.CanteenTableId == tableId && dto.Status != null && dto.Status.Id == (int)StatusEnum.Available));
    }

    [Test]
    public async Task InvalidateSettingCache_ClearsCache_ForcesRefetchOnNextCall()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        Guid tableId = Guid.NewGuid();
        
        OccupancySetting setting = new OccupancySetting { PersonEnterThresholdSeconds = 3 };
        _occupancySettingRepository.GetAsync().Returns(setting);

        CanteenTable table = new CanteenTable { Id = tableId, CanteenId = canteenId, StatusId = (int)StatusEnum.Available };
        TableOccupancyResult result = new TableOccupancyResult { EvaluatedTables = [table], Occupancies =
        {
          [tableId] = false
        } };

        // Act 1: Initial call (populates cache)
        await _sut.ProcessOccupancyResultAsync(result);

        // Act 2: Immediate second call (should hit cache)
        await _sut.ProcessOccupancyResultAsync(result);

        // Act 3: Invalidate setting cache
        _sut.InvalidateSettingCache();

        // Act 4: Third call should query DB again for setting because cache was wiped
        await _sut.ProcessOccupancyResultAsync(result);

        // Assert
        await _occupancySettingRepository.Received(2).GetAsync();
    }
}
