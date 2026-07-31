export interface Point {
  id?: number;
  x: number;
  y: number;
}

export type TableStatusName = 'available' | 'occupied' | 'unknown';

export interface CanteenTable {
  id: string;
  name: string;
  status: TableStatusName;

  interfacePositionX: number | null;
  interfacePositionY: number | null;
  nSidedPolygon: number;
  containerAreaWidth: number;
  containerAreaHeight: number;

  points: Point[];
}

export interface CameraDevice {
  deviceName: string;
  devicePath: string;
}

export interface CameraSetting {
  id: string;
  canteenId: string;
  devicePath: string;
  deviceName: string;
  delayedIntervalSeconds: number;
  isActive: boolean;
  createdAt: string;
}

export interface Canteen {
  id: string;
  name: string;
  createdAt: string;
  updatedAt: string;
  canteenTables: CanteenTable[];
  cameraSetting: CameraSetting | null;
}

export interface CanteenSummary {
  id: string;
  name: string;
  createdAt: string;
  updatedAt: string;
}

export interface DetectionResult {
  canteenTableId: string;
  statusId?: number | null;
  status?: { name: string } | null;
}
