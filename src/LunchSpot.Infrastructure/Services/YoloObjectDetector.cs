using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using Microsoft.Extensions.Options;
using SkiaSharp;
using YoloDotNet;
using YoloDotNet.ExecutionProvider.Cpu;
using YoloDotNet.Models;

namespace LunchSpot.Infrastructure.Services;

public class YoloObjectDetector : IObjectDetector, IDisposable
{
  private const string PersonLabel = "person";

  private readonly Yolo? _yolo;
  private readonly string? _modelLoadError;
  private readonly IYoloSettingCache _configCache;
  private readonly SemaphoreSlim _inferenceLock = new(1, 1);

  public YoloObjectDetector(IOptionsMonitor<DetectionOptions> options, IYoloSettingCache configCache, string? modelsDirectory = null)
  {
    _configCache = configCache;

    string modelsDir = modelsDirectory ?? Path.Combine(AppContext.BaseDirectory, "MLModels");
    string modelPath = Path.Combine(modelsDir, options.CurrentValue.ModelFileName);

    if (!File.Exists(modelPath))
    {
      string? fallbackModelPath = Directory.Exists(modelsDir)
        ? Directory.EnumerateFiles(modelsDir, "*.onnx").FirstOrDefault()
        : null;

      if (fallbackModelPath is null)
      {
        _modelLoadError = $"YOLO model not found at '{modelPath}'. Ensure the ONNX model is present in the MLModels folder.";
        return;
      }

      modelPath = fallbackModelPath;
    }

    _yolo = new Yolo(new YoloOptions
    {
      ExecutionProvider = new CpuExecutionProvider(modelPath)
    });
  }

  public OperationResultDto<DetectionResult> Detect(byte[] frameData, CancellationToken cancellationToken = default)
  {
    if (_modelLoadError is not null)
    {
      return OperationResultDto<DetectionResult>.ErrorResult(_modelLoadError);
    }

    SKBitmap? decodeAttempt;

    try
    {
      decodeAttempt = SKBitmap.Decode(frameData);
    }
    catch (Exception ex)
    {
      return OperationResultDto<DetectionResult>.ErrorResult(
          "Failed to decode frame data into an image. The data may be corrupt or in an unsupported format.", exception: ex);
    }

    using SKBitmap? image = decodeAttempt;

    if (image is null)
    {
      return OperationResultDto<DetectionResult>.ErrorResult(
          "Failed to decode frame data into an image. The data may be corrupt or in an unsupported format.");
    }

    List<ObjectDetection> detections;
    YoloSetting configuration = _configCache.CurrentValue;

    _inferenceLock.Wait(cancellationToken);
    try
    {
      detections = _yolo!.RunObjectDetection(image, configuration.ConfidenceThreshold, configuration.IouThreshold);
    }
    catch (Exception ex)
    {
      return OperationResultDto<DetectionResult>.ErrorResult("YOLO inference failed.", exception: ex);
    }
    finally
    {
      _inferenceLock.Release();
    }

    DetectionResult result = new DetectionResult
    {
      FrameWidth = image.Width,
      FrameHeight = image.Height
    };

    foreach (ObjectDetection detection in detections)
    {
      BoundingBox boundingBox = new BoundingBox
      {
        X = detection.BoundingBox.Left,
        Y = detection.BoundingBox.Top,
        Width = detection.BoundingBox.Width,
        Height = detection.BoundingBox.Height
      };

      if (detection.Label.Name == PersonLabel)
      {
        result.People.Add(new DetectedPerson { BoundingBox = boundingBox, Confidence = detection.Confidence });
      }
    }

    return OperationResultDto<DetectionResult>.SuccessResult(result);
  }

  public void Dispose()
  {
    GC.SuppressFinalize(this);
    _yolo?.Dispose();
    _inferenceLock.Dispose();
  }
}
