export interface YoloSetting {
  confidenceThreshold: number;
  iouThreshold: number;
}

export interface OccupancySetting {
  personEnterThresholdSeconds: number;
  personExitThresholdSeconds: number;
  minimumOverlapThreshold: number;
  cacheDurationSeconds: number;
}
