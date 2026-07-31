using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class DetectionServiceTest
{
  private ICameraSettingRepository _cameraSettingRepository = null!;
  private ICameraFrameSource _cameraFrameSource = null!;
  private IObjectDetector _objectDetector = null!;
  private ILatestFrameCache _latestFrameCache = null!;
  private ITableOccupancyService _tableOccupancyService = null!;
  private ITableStateTracker _tableStateTracker = null!;
  private ICameraDetectionIntervalCache _cameraDetectionIntervalCache = null!;
  private ILogger<DetectionService> _logger = null!;
  private DetectionService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _cameraSettingRepository = Substitute.For<ICameraSettingRepository>();
    _cameraFrameSource = Substitute.For<ICameraFrameSource>();
    _objectDetector = Substitute.For<IObjectDetector>();
    _latestFrameCache = Substitute.For<ILatestFrameCache>();
    _logger = Substitute.For<ILogger<DetectionService>>();
    _tableOccupancyService = Substitute.For<ITableOccupancyService>();
    _tableStateTracker = Substitute.For<ITableStateTracker>();
    _cameraDetectionIntervalCache = Substitute.For<ICameraDetectionIntervalCache>();
    _sut = new DetectionService(_cameraSettingRepository, _cameraFrameSource, _objectDetector, _latestFrameCache, _tableOccupancyService, _tableStateTracker, _cameraDetectionIntervalCache, _logger);
  }

  [TearDown]
  public void TearDown()
  {
    _cameraFrameSource.Dispose();
  }

  [Test]
  public async Task RunDetectionLoopAsync_CameraSettingDoesNotExist_DoesNotOpenCamera()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    _cameraSettingRepository.GetById(cameraSettingId).Returns((CameraSetting?)null);

    // Act
    await _sut.RunDetectionLoopAsync(cameraSettingId, CancellationToken.None);

    // Assert
    _cameraFrameSource.DidNotReceive().Open(Arg.Any<string>());
  }

  [Test]
  public async Task RunDetectionLoopAsync_OpenAsyncFails_DoesNotCaptureAnyFrame()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path" };

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.ErrorResult("Camera not found."));

    // Act
    await _sut.RunDetectionLoopAsync(cameraSettingId, CancellationToken.None);

    // Assert
    _cameraFrameSource.DidNotReceive().CaptureFrame();
  }

  [Test]
  public async Task RunDetectionLoopAsync_CameraOpensSuccessfully_CapturesAndDetectsAtLeastOnce()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 0 };
    byte[] frameBytes = [1, 2, 3];

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.SuccessResult(frameBytes));

    _objectDetector.Detect(frameBytes, Arg.Any<CancellationToken>()).Returns(_ =>
    {
      cts.Cancel();
      return OperationResultDto<DetectionResult>.SuccessResult(new DetectionResult());
    });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    _cameraFrameSource.Received(1).CaptureFrame();
    _objectDetector.Received(1).Detect(frameBytes, Arg.Any<CancellationToken>());
  }

  [Test]
  public async Task RunDetectionLoopAsync_BetweenIterations_ReadsIntervalFromCacheInsteadOfTheStartupSnapshot()
  {
    // Arrange — the cache holds a different value than the CameraSetting snapshot the loop
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 999 };
    byte[] frameBytes = [1, 2, 3];

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));
    _cameraDetectionIntervalCache.Get(cameraSettingId).Returns(0);

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.SuccessResult(frameBytes));

    _objectDetector.Detect(frameBytes, Arg.Any<CancellationToken>()).Returns(_ =>
    {
      cts.Cancel();
      return OperationResultDto<DetectionResult>.SuccessResult(new DetectionResult());
    });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    _cameraDetectionIntervalCache.Received(1).Get(cameraSettingId);
  }

  [Test]
  public async Task RunDetectionLoopAsync_FrameCapturedSuccessfully_SetsTheLatestFrameCache()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 0 };
    byte[] frameBytes = [1, 2, 3];

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.SuccessResult(frameBytes));

    _objectDetector.Detect(frameBytes, Arg.Any<CancellationToken>()).Returns(_ =>
    {
      cts.Cancel();
      return OperationResultDto<DetectionResult>.SuccessResult(new DetectionResult());
    });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    _latestFrameCache.Received(1).Set(cameraSettingId, frameBytes);
  }

  [Test]
  public async Task RunDetectionLoopAsync_LoopStops_RemovesTheLatestFrameCache()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 0 };

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(_ =>
        {
          cts.Cancel();
          return OperationResultDto<byte[]>.ErrorResult("Stop after one iteration.");
        });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    _latestFrameCache.Received(1).Remove(cameraSettingId);
  }

  [Test]
  public async Task RunDetectionLoopAsync_LoopStops_DisposesFrameSource()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 0 };

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(_ =>
        {
          cts.Cancel();
          return OperationResultDto<byte[]>.ErrorResult("Stop after one iteration.");
        });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    _cameraFrameSource.Received(1).Dispose();
  }

  [Test]
  public async Task RunDetectionLoopAsync_DetectAsyncFails_LogsErrorAndSkipsOccupancyCheck()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 0, CanteenId = Guid.NewGuid() };
    byte[] frameBytes = [1, 2, 3];

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.SuccessResult(frameBytes));

    _objectDetector.Detect(frameBytes, Arg.Any<CancellationToken>()).Returns(_ =>
    {
      cts.Cancel();
      return OperationResultDto<DetectionResult>.ErrorResult("Detection model failed");
    });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    await _tableOccupancyService.DidNotReceiveWithAnyArgs().DetectOccupancyAsync(default, default!);
  }

  [Test]
  public async Task RunDetectionLoopAsync_DetectAsyncSucceedsWithCanteenId_ProcessesOccupancy()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    Guid canteenId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path", DelayedIntervalSeconds = 0, CanteenId = canteenId };
    byte[] frameBytes = [1, 2, 3];

    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));

    var cts = new CancellationTokenSource();

    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.SuccessResult(frameBytes));

    DetectionResult detectResult = new DetectionResult();
    _objectDetector.Detect(frameBytes, Arg.Any<CancellationToken>()).Returns(OperationResultDto<DetectionResult>.SuccessResult(detectResult));

    TableOccupancyResult occupancyResult = new TableOccupancyResult();
    _tableOccupancyService.DetectOccupancyAsync(canteenId, detectResult).Returns(_ => 
    {
        cts.Cancel();
        return Task.FromResult(OperationResultDto<TableOccupancyResult>.SuccessResult(occupancyResult));
    });

    // Act
    try
    {
      await _sut.RunDetectionLoopAsync(cameraSettingId, cts.Token);
    }
    catch (OperationCanceledException)
    {
    }

    // Assert
    await _tableOccupancyService.Received(1).DetectOccupancyAsync(canteenId, detectResult);
    await _tableStateTracker.Received(1).ProcessOccupancyResultAsync(occupancyResult);
  }
}
