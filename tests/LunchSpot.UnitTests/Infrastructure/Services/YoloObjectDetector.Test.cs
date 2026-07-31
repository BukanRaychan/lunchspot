using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using Microsoft.Extensions.Options;
using NSubstitute;
using NUnit.Framework;
using SkiaSharp;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class YoloObjectDetectorTest
{

  [Test]
  public void DetectAsync_ModelFileDoesNotExistAndNoFallbackAvailable_ReturnsError()
  {
    // Arrange — an empty directory, so there's no other .onnx to fall back to.
    string emptyModelsDir = Directory.CreateTempSubdirectory().FullName;
    try
    {
      IOptionsMonitor<DetectionOptions> options = CreateOptions(new DetectionOptions
      {
        ModelFileName = "this-model-does-not-exist.onnx"
      });

      using YoloObjectDetector sut = new YoloObjectDetector(options, CreateSettingCache(), emptyModelsDir);

      // Act
      OperationResultDto<DetectionResult> result = sut.Detect([1, 2, 3]);

      Assert.Multiple(() =>
      {
        // Assert
        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Message, Does.Contain("not found"));
      });
    }
    finally
    {
      Directory.Delete(emptyModelsDir, recursive: true);
    }
  }

  [Test]
  public void DetectAsync_ConfiguredModelMissingButAnotherOnnxIsPresent_FallsBackAndSucceeds()
  {
    // Arrange — the default MLModels directory has a real committed model,
    IOptionsMonitor<DetectionOptions> options = CreateOptions(new DetectionOptions
    {
      ModelFileName = "this-model-does-not-exist.onnx"
    });

    using YoloObjectDetector sut = new YoloObjectDetector(options, CreateSettingCache());
    byte[] validImage = CreateBlankJpeg();

    // Act
    OperationResultDto<DetectionResult> result = sut.Detect(validImage);

    // Assert
    Assert.That(result.Success, Is.True);
  }

  [Test]
  public void DetectAsync_FrameDataIsNotAValidImage_ReturnsError()
  {
    // Arrange
    IOptionsMonitor<DetectionOptions> options = CreateOptions(new DetectionOptions());
    using YoloObjectDetector sut = new YoloObjectDetector(options, CreateSettingCache());
    byte[] corruptData = [0, 1, 2, 3, 4];

    // Act
    OperationResultDto<DetectionResult> result = sut.Detect(corruptData);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsFailure, Is.True);
      Assert.That(result.Message, Does.Contain("decode"));
    });
  }

  [Test]
  public void DetectAsync_FrameIsAValidImage_ReturnsSuccess()
  {
    // Arrange
    IOptionsMonitor<DetectionOptions> options = CreateOptions(new DetectionOptions());
    using YoloObjectDetector sut = new YoloObjectDetector(options, CreateSettingCache());
    byte[] validImage = CreateBlankJpeg();

    // Act
    OperationResultDto<DetectionResult> result = sut.Detect(validImage);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Not.Null);
    });
    Assert.That(result.Data!.People, Is.Not.Null);
  }

  private static IOptionsMonitor<DetectionOptions> CreateOptions(DetectionOptions detectionOptions)
  {
    IOptionsMonitor<DetectionOptions> options = Substitute.For<IOptionsMonitor<DetectionOptions>>();
    options.CurrentValue.Returns(detectionOptions);
    return options;
  }

  private static IYoloSettingCache CreateSettingCache()
  {
    IYoloSettingCache configCache = Substitute.For<IYoloSettingCache>();
    configCache.CurrentValue.Returns(new YoloSetting());
    return configCache;
  }

  private static byte[] CreateBlankJpeg()
  {
    using SKBitmap bitmap = new SKBitmap(64, 64);

    using (SKCanvas canvas = new SKCanvas(bitmap))
    {
      canvas.Clear(SKColors.White);
    }

    using SKImage image = SKImage.FromBitmap(bitmap);
    using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, 90);

    return data.ToArray();
  }
}
