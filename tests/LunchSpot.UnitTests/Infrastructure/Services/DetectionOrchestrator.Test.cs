using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using LunchSpot.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class DetectionOrchestratorTest
{
  private string _dbName = null!;
  private ServiceProvider _provider = null!;
  private IDetectionService _detectionService = null!;
  private DetectionOrchestrator _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _dbName = Guid.NewGuid().ToString();
    _detectionService = Substitute.For<IDetectionService>();
    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo => Task.Delay(Timeout.Infinite, (CancellationToken)callInfo[1]));

    ServiceCollection services = [];
    services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_dbName));
    services.AddScoped<ICameraSettingRepository, CameraSettingRepository>();
    services.AddSingleton(_detectionService);

    _provider = services.BuildServiceProvider();

    _sut = new DetectionOrchestrator(
        _provider.GetRequiredService<IServiceScopeFactory>(),
        Substitute.For<ILogger<DetectionOrchestrator>>());
  }

  [TearDown]
  public async Task TearDown()
  {
    await _sut.StopAsync(CancellationToken.None);
    _sut.Dispose();
    await _provider.DisposeAsync();
  }

  private async Task SeedCameraSettingAsync(CameraSetting cameraSetting)
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(_dbName)
        .Options;

    await using AppDbContext dbContext = new AppDbContext(options);
    dbContext.CameraSettings.Add(cameraSetting);
    await dbContext.SaveChangesAsync();
  }

  [Test]
  public async Task StartCameraAsync_Called_CallsRunDetectionLoopAsyncWithTheGivenCameraSettingId()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    TaskCompletionSource<Guid> invoked = new TaskCompletionSource<Guid>();
    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo =>
        {
          invoked.TrySetResult((Guid)callInfo[0]);
          return Task.Delay(Timeout.Infinite, (CancellationToken)callInfo[1]);
        });

    // Act
    await _sut.StartCameraAsync(cameraSettingId);
    Guid receivedId = await invoked.Task;

    // Assert
    Assert.That(receivedId, Is.EqualTo(cameraSettingId));
  }

  [Test]
  public void StartCameraAsync_StartedTwiceForTheSameCameraSettingId_DoesNotThrow()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();

    // Act & Assert
    Assert.DoesNotThrowAsync(async () =>
    {
      await _sut.StartCameraAsync(cameraSettingId);
      await _sut.StartCameraAsync(cameraSettingId);
    });
  }

  [Test]
  public void IsRunning_CameraWasNeverStarted_ReturnsFalse()
  {
    // Act & Assert
    Assert.That(_sut.IsRunning(Guid.NewGuid()), Is.False);
  }

  [Test]
  public async Task IsRunning_CameraIsRunning_ReturnsTrue()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    TaskCompletionSource<Guid> invoked = new TaskCompletionSource<Guid>();
    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo =>
        {
          invoked.TrySetResult((Guid)callInfo[0]);
          return Task.Delay(Timeout.Infinite, (CancellationToken)callInfo[1]);
        });

    // Act
    await _sut.StartCameraAsync(cameraSettingId);
    await invoked.Task;

    // Assert
    Assert.That(_sut.IsRunning(cameraSettingId), Is.True);
  }

  [Test]
  public async Task IsRunning_CameraWasStoppedAfterStarting_ReturnsFalse()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    TaskCompletionSource<Guid> invoked = new TaskCompletionSource<Guid>();
    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo =>
        {
          invoked.TrySetResult((Guid)callInfo[0]);
          return Task.Delay(Timeout.Infinite, (CancellationToken)callInfo[1]);
        });

    await _sut.StartCameraAsync(cameraSettingId);
    await invoked.Task;

    // Act
    await _sut.StopCameraAsync(cameraSettingId);

    // Assert
    Assert.That(_sut.IsRunning(cameraSettingId), Is.False);
  }

  [Test]
  public async Task StopCameraAsync_Called_CancelsTheTokenPassedToRunDetectionLoopAsync()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    TaskCompletionSource<CancellationToken> invoked = new TaskCompletionSource<CancellationToken>();
    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo =>
        {
          CancellationToken token = (CancellationToken)callInfo[1];
          invoked.TrySetResult(token);
          return Task.Delay(Timeout.Infinite, token);
        });

    await _sut.StartCameraAsync(cameraSettingId);
    CancellationToken capturedToken = await invoked.Task;

    // Act
    await _sut.StopCameraAsync(cameraSettingId);

    // Assert
    Assert.That(capturedToken.IsCancellationRequested, Is.True);
  }

  [Test]
  public void StopCameraAsync_CameraSettingIdWasNeverStarted_CompletesWithoutThrowing()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();

    // Act & Assert
    Assert.DoesNotThrowAsync(async () => await _sut.StopCameraAsync(cameraSettingId));
  }

  [Test]
  public async Task ExecuteAsync_ActiveCameraSettingsExist_StartsDetectionLoopOnlyForActiveCameraSettings()
  {
    // Arrange
    Guid activeId = Guid.NewGuid();
    Guid inactiveId = Guid.NewGuid();
    await SeedCameraSettingAsync(new CameraSetting { Id = activeId, IsActive = true });
    await SeedCameraSettingAsync(new CameraSetting { Id = inactiveId, IsActive = false });

    TaskCompletionSource<Guid> invoked = new TaskCompletionSource<Guid>();
    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo =>
        {
          invoked.TrySetResult((Guid)callInfo[0]);
          return Task.Delay(Timeout.Infinite, (CancellationToken)callInfo[1]);
        });

    // Act
    await _sut.StartAsync(CancellationToken.None);
    Guid receivedId = await invoked.Task;

    // Assert
    Assert.That(receivedId, Is.EqualTo(activeId));
    await _detectionService.DidNotReceive().RunDetectionLoopAsync(inactiveId, Arg.Any<CancellationToken>());
  }

  [Test]
  public async Task ExecuteAsync_NoCameraSettingsAreActive_DoesNotStartAnyLoop()
  {
    // Arrange
    await SeedCameraSettingAsync(new CameraSetting { Id = Guid.NewGuid(), IsActive = false });

    // Act
    await _sut.StartAsync(CancellationToken.None);
    await _sut.StopAsync(CancellationToken.None);

    // Assert
    await _detectionService.DidNotReceive().RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
  }

  [Test]
  public async Task StopAsync_LoopsAreRunning_CancelsAllRunningDetectionLoops()
  {
    // Arrange
    Guid firstId = Guid.NewGuid();
    Guid secondId = Guid.NewGuid();
    Dictionary<Guid, TaskCompletionSource<CancellationToken>> invokedById = new()
    {
      [firstId] = new TaskCompletionSource<CancellationToken>(),
      [secondId] = new TaskCompletionSource<CancellationToken>()
    };

    _detectionService
        .RunDetectionLoopAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
        .Returns(callInfo =>
        {
          Guid id = (Guid)callInfo[0];
          CancellationToken token = (CancellationToken)callInfo[1];
          invokedById[id].TrySetResult(token);
          return Task.Delay(Timeout.Infinite, token);
        });

    await _sut.StartCameraAsync(firstId);
    await _sut.StartCameraAsync(secondId);
    CancellationToken firstToken = await invokedById[firstId].Task;
    CancellationToken secondToken = await invokedById[secondId].Task;

    // Act
    await _sut.StopAsync(CancellationToken.None);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(firstToken.IsCancellationRequested, Is.True);
      Assert.That(secondToken.IsCancellationRequested, Is.True);
    });
  }

  [Test]
  public void StopAsync_NoLoopsAreRunning_CompletesWithoutThrowing()
  {
    // Act & Assert
    Assert.DoesNotThrowAsync(async () => await _sut.StopAsync(CancellationToken.None));
  }
}
