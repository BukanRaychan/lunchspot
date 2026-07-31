using AutoMapper;
using LunchSpot.Application.Services;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.OccupancySettingDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class OccupancySettingServiceTest
{
    private IOccupancySettingRepository _occupancySettingRepository = null!;
    private ITableOccupancyService _tableOccupancyService = null!;
    private ITableStateTracker _tableStateTracker = null!;
    private IMapper _mapper = null!;
    private OccupancySettingService _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _occupancySettingRepository = Substitute.For<IOccupancySettingRepository>();
        _tableOccupancyService = Substitute.For<ITableOccupancyService>();
        _tableStateTracker = Substitute.For<ITableStateTracker>();
        _mapper = Substitute.For<IMapper>();
        _sut = new OccupancySettingService(_occupancySettingRepository, _mapper, _tableOccupancyService, _tableStateTracker);
    }

    [Test]
    public async Task GetSettingAsync_Called_ReturnsSuccessWithCurrentValues()
    {
        // Arrange
        OccupancySetting setting = new OccupancySetting { Id = 1, MinimumOverlapThreshold = 0.5 };
        OccupancySettingResponseDto mapped = new OccupancySettingResponseDto { Id = 1, MinimumOverlapThreshold = 0.5 };

        _occupancySettingRepository.GetAsync().Returns(setting);
        _mapper.Map<OccupancySettingResponseDto>(setting).Returns(mapped);

        // Act
        ApiResponseDto<OccupancySettingResponseDto> result = await _sut.GetSettingAsync();

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.SameAs(mapped));
    });
  }

    [Test]
    public async Task UpdateSettingAsync_Called_PersistsTheMappedValuesViaRepository()
    {
        // Arrange
        UpdateOccupancySettingDto dto = new UpdateOccupancySettingDto { MinimumOverlapThreshold = 0.5 };
        OccupancySetting mappedEntity = new OccupancySetting { MinimumOverlapThreshold = 0.5 };

        _mapper.Map<OccupancySetting>(dto).Returns(mappedEntity);
        _occupancySettingRepository.UpdateAsync(Arg.Any<OccupancySetting>())
            .Returns(callInfo => callInfo.Arg<OccupancySetting>());

        // Act
        await _sut.UpdateSettingAsync(dto);

        // Assert
        await _occupancySettingRepository.Received(1).UpdateAsync(mappedEntity);
    }

    [Test]
    public async Task UpdateSettingAsync_RepositoryUpdateSucceeds_InvalidatesCaches()
    {
        // Arrange
        UpdateOccupancySettingDto dto = new UpdateOccupancySettingDto { MinimumOverlapThreshold = 0.5 };
        OccupancySetting persisted = new OccupancySetting { Id = 1, MinimumOverlapThreshold = 0.5 };

        _mapper.Map<OccupancySetting>(dto).Returns(new OccupancySetting());
        _occupancySettingRepository.UpdateAsync(Arg.Any<OccupancySetting>()).Returns(persisted);

        // Act
        await _sut.UpdateSettingAsync(dto);

        // Assert
        _tableOccupancyService.Received(1).InvalidateSettingCache();
        _tableStateTracker.Received(1).InvalidateSettingCache();
    }

    [Test]
    public async Task UpdateSettingAsync_RepositoryUpdateSucceeds_ReturnsSuccessWithMappedResponse()
    {
        // Arrange
        UpdateOccupancySettingDto dto = new UpdateOccupancySettingDto { MinimumOverlapThreshold = 0.5 };
        OccupancySetting persisted = new OccupancySetting { Id = 1, MinimumOverlapThreshold = 0.5 };
        OccupancySettingResponseDto mapped = new OccupancySettingResponseDto { Id = 1, MinimumOverlapThreshold = 0.5 };

        _mapper.Map<OccupancySetting>(dto).Returns(new OccupancySetting());
        _occupancySettingRepository.UpdateAsync(Arg.Any<OccupancySetting>()).Returns(persisted);
        _mapper.Map<OccupancySettingResponseDto>(persisted).Returns(mapped);

        // Act
        ApiResponseDto<OccupancySettingResponseDto> result = await _sut.UpdateSettingAsync(dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.SameAs(mapped));
    });
  }
}
