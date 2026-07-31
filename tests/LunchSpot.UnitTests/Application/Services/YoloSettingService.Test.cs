using AutoMapper;
using LunchSpot.Application.Services;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.YoloSettingDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class YoloSettingServiceTest
{
  private IYoloSettingRepository _yoloSettingRepository = null!;
  private IYoloSettingCache _yoloSettingCache = null!;
  private IMapper _mapper = null!;
  private YoloSettingService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _yoloSettingRepository = Substitute.For<IYoloSettingRepository>();
    _yoloSettingCache = Substitute.For<IYoloSettingCache>();
    _mapper = Substitute.For<IMapper>();
    _sut = new YoloSettingService(_yoloSettingRepository, _yoloSettingCache, _mapper);
  }

  [Test]
  public async Task GetSettingAsync_Called_ReturnsSuccessWithCurrentValues()
  {
    // Arrange
    YoloSetting setting = new YoloSetting { Id = 1, ConfidenceThreshold = 0.25, IouThreshold = 0.7 };
    YoloSettingResponseDto mapped = new YoloSettingResponseDto { Id = 1, ConfidenceThreshold = 0.25, IouThreshold = 0.7 };

    _yoloSettingRepository.GetSettingAsync().Returns(setting);
    _mapper.Map<YoloSettingResponseDto>(setting).Returns(mapped);

    // Act
    ApiResponseDto<YoloSettingResponseDto> result = await _sut.GetSettingAsync();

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
    UpdateYoloSettingDto dto = new UpdateYoloSettingDto { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };
    YoloSetting mappedEntity = new YoloSetting { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };

    _mapper.Map<YoloSetting>(dto).Returns(mappedEntity);
    _yoloSettingRepository.UpdateSettingAsync(Arg.Any<YoloSetting>())
        .Returns(callInfo => callInfo.Arg<YoloSetting>());

    // Act
    await _sut.UpdateSettingAsync(dto);

    // Assert
    await _yoloSettingRepository.Received(1).UpdateSettingAsync(mappedEntity);
  }

  [Test]
  public async Task UpdateSettingAsync_RepositoryUpdateSucceeds_PushesTheUpdatedValueToTheCache()
  {
    // Arrange
    UpdateYoloSettingDto dto = new UpdateYoloSettingDto { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };
    YoloSetting persisted = new YoloSetting { Id = 1, ConfidenceThreshold = 0.6, IouThreshold = 0.8 };

    _mapper.Map<YoloSetting>(dto).Returns(new YoloSetting());
    _yoloSettingRepository.UpdateSettingAsync(Arg.Any<YoloSetting>()).Returns(persisted);

    // Act
    await _sut.UpdateSettingAsync(dto);

    // Assert
    _yoloSettingCache.Received(1).Set(persisted);
  }

  [Test]
  public async Task UpdateSettingAsync_RepositoryUpdateSucceeds_ReturnsSuccessWithMappedResponse()
  {
    // Arrange
    UpdateYoloSettingDto dto = new UpdateYoloSettingDto { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };
    YoloSetting persisted = new YoloSetting { Id = 1, ConfidenceThreshold = 0.6, IouThreshold = 0.8 };
    YoloSettingResponseDto mapped = new YoloSettingResponseDto { Id = 1, ConfidenceThreshold = 0.6, IouThreshold = 0.8 };

    _mapper.Map<YoloSetting>(dto).Returns(new YoloSetting());
    _yoloSettingRepository.UpdateSettingAsync(Arg.Any<YoloSetting>()).Returns(persisted);
    _mapper.Map<YoloSettingResponseDto>(persisted).Returns(mapped);

    // Act
    ApiResponseDto<YoloSettingResponseDto> result = await _sut.UpdateSettingAsync(dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.SameAs(mapped));
    });
  }
}
