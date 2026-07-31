import axios from 'axios';
import type { CameraDevice, CameraSetting, Canteen, CanteenSummary, CanteenTable, Point } from '../types/canteen';
import type { OccupancySetting, YoloSetting } from '../types/settings';
import type { ApiResponseDto, PagedResponseDto } from '../types/api';
import { statusFromName } from '../utils/status';
import { mockCanteenList } from './mock';

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:57679/api',
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('lunchspot_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

let onUnauthorized: (() => void) | null = null;
export const setOnUnauthorized = (handler: (() => void) | null) => {
  onUnauthorized = handler;
};

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error?.response?.status === 401 && localStorage.getItem('lunchspot_token')) {
      onUnauthorized?.();
    }
    return Promise.reject(error);
  },
);

const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true';
const delay = <T>(value: T, ms = 350) => new Promise<T>((res) => setTimeout(() => res(value), ms));

export interface InterfaceLayout {
  interfacePositionX: number;
  interfacePositionY: number;
  nSidedPolygon: number;
  containerAreaWidth: number;
  containerAreaHeight: number;
}

function mapTable(t: any): CanteenTable {
  return {
    id: t.id,
    name: t.name ?? 'Table',
    status: statusFromName(t.status?.name),
    interfacePositionX: t.interfacePositionX ?? null,
    interfacePositionY: t.interfacePositionY ?? null,
    nSidedPolygon: t.nSidedPolygon ?? 0,
    containerAreaWidth: t.containerAreaWidth || 140,
    containerAreaHeight: t.containerAreaHeight || 100,
    points: (t.points ?? []).map((p: any) => ({ id: p.id, x: p.x, y: p.y })),
  };
}

function mapCameraSetting(cs: any): CameraSetting | null {
  if (!cs) return null;
  return {
    id: cs.id,
    canteenId: cs.canteenId,
    devicePath: cs.devicePath ?? '',
    deviceName: cs.deviceName ?? '',
    delayedIntervalSeconds: cs.delayedIntervalSeconds ?? 0,
    isActive: !!cs.isActive,
    createdAt: cs.createdAt ?? new Date().toISOString(),
  };
}

function mapCanteen(c: any): Canteen {
  return {
    id: c.id,
    name: c.name ?? 'Canteen',
    createdAt: c.createdAt ?? new Date().toISOString(),
    updatedAt: c.updatedAt ?? new Date().toISOString(),
    canteenTables: (c.canteenTables ?? []).map(mapTable),
    cameraSetting: mapCameraSetting(c.cameraSetting),
  };
}

const OVERRIDE_KEY = 'lunchspot_mock_overrides';

interface Overrides {
  canteenName: Record<string, string>;
  tableName: Record<string, string>;
  tablePoints: Record<string, Point[]>;
  tableLayout: Record<string, InterfaceLayout>;
  cameraSetting: Record<string, CameraSetting>;
  createdCanteens: Canteen[];
  createdTables: Record<string, CanteenTable[]>;
  deletedCanteenIds: string[];
  deletedTableIds: string[];
}

function readOverrides(): Overrides {
  try {
    const parsed = JSON.parse(localStorage.getItem(OVERRIDE_KEY) ?? '{}');
    return {
      canteenName: parsed.canteenName ?? {},
      tableName: parsed.tableName ?? {},
      tablePoints: parsed.tablePoints ?? {},
      tableLayout: parsed.tableLayout ?? {},
      cameraSetting: parsed.cameraSetting ?? {},
      createdCanteens: parsed.createdCanteens ?? [],
      createdTables: parsed.createdTables ?? {},
      deletedCanteenIds: parsed.deletedCanteenIds ?? [],
      deletedTableIds: parsed.deletedTableIds ?? [],
    };
  } catch {
    return {
      canteenName: {},
      tableName: {},
      tablePoints: {},
      tableLayout: {},
      cameraSetting: {},
      createdCanteens: [],
      createdTables: {},
      deletedCanteenIds: [],
      deletedTableIds: [],
    };
  }
}

function writeOverrides(o: Overrides) {
  localStorage.setItem(OVERRIDE_KEY, JSON.stringify(o));
}

function applyOverrides(canteen: Canteen): Canteen {
  const o = readOverrides();
  const allTables = [...canteen.canteenTables, ...(o.createdTables[canteen.id] ?? [])].filter(
    (t) => !o.deletedTableIds.includes(t.id),
  );
  return {
    ...canteen,
    name: o.canteenName[canteen.id] ?? canteen.name,
    canteenTables: allTables.map((t) => ({
      ...t,
      name: o.tableName[t.id] ?? t.name,
      points: o.tablePoints[t.id] ?? t.points,
      ...(o.tableLayout[t.id] ?? {}),
    })),
    cameraSetting: o.cameraSetting[canteen.id] ?? canteen.cameraSetting,
  };
}

function cloneMock(id: string): Canteen | undefined {
  const found =
    mockCanteenList.find((c) => c.id === id) ?? readOverrides().createdCanteens.find((c) => c.id === id);
  return found ? structuredClone(found) : undefined;
}

export async function getCanteens(): Promise<CanteenSummary[]> {
  if (USE_MOCK) {
    const o = readOverrides();
    return delay(
      [...mockCanteenList, ...o.createdCanteens]
        .filter((c) => !o.deletedCanteenIds.includes(c.id))
        .map((c) => ({
          id: c.id,
          name: o.canteenName[c.id] ?? c.name,
          createdAt: c.createdAt,
          updatedAt: c.updatedAt,
        })),
    );
  }
  const response = await api.get<ApiResponseDto<PagedResponseDto<any>>>(
    '/Canteen?pageNumber=1&pageSize=100',
  );
  return (response.data.data?.data ?? []).map((c: any) => ({
    id: c.id,
    name: c.name,
    createdAt: c.createdAt,
    updatedAt: c.updatedAt,
  }));
}

export async function getCanteen(id: string): Promise<Canteen> {
  if (USE_MOCK) {
    const found = cloneMock(id) ?? cloneMock('canteen-a')!;
    return delay(applyOverrides(found));
  }
  const response = await api.get<ApiResponseDto<any>>(`/Canteen/${id}`);
  return mapCanteen(response.data.data);
}

export async function createCanteen(name: string): Promise<CanteenSummary> {
  if (USE_MOCK) {
    const now = new Date().toISOString();
    const created: Canteen = {
      id: `canteen-${Date.now()}`,
      name,
      createdAt: now,
      updatedAt: now,
      canteenTables: [],
      cameraSetting: null,
    };
    const o = readOverrides();
    o.createdCanteens.push(created);
    writeOverrides(o);
    await delay(null, 250);
    return { id: created.id, name: created.name, createdAt: now, updatedAt: now };
  }
  const response = await api.post<ApiResponseDto<any>>('/Canteen', { name });
  const c = response.data.data ?? {};
  return {
    id: c.id,
    name: c.name ?? name,
    createdAt: c.createdAt ?? new Date().toISOString(),
    updatedAt: c.updatedAt ?? new Date().toISOString(),
  };
}

export async function deleteCanteen(id: string): Promise<void> {
  if (USE_MOCK) {
    const o = readOverrides();
    o.deletedCanteenIds.push(id);
    o.createdCanteens = o.createdCanteens.filter((c) => c.id !== id);
    writeOverrides(o);
    await delay(null, 250);
    return;
  }
  await api.delete<ApiResponseDto<boolean>>(`/Canteen/${id}`);
}

export async function deleteCanteenTable(id: string): Promise<void> {
  if (USE_MOCK) {
    const o = readOverrides();
    o.deletedTableIds.push(id);
    for (const canteenId of Object.keys(o.createdTables)) {
      o.createdTables[canteenId] = o.createdTables[canteenId].filter((t) => t.id !== id);
    }
    writeOverrides(o);
    await delay(null, 250);
    return;
  }
  await api.delete<ApiResponseDto<boolean>>(`/CanteenTable/${id}`);
}

export async function updateCanteen(id: string, name: string): Promise<void> {
  if (USE_MOCK) {
    const o = readOverrides();
    o.canteenName[id] = name;
    writeOverrides(o);
    await delay(null, 250);
    return;
  }
  await api.put<ApiResponseDto<any>>(`/Canteen/${id}`, { id, name });
}

export async function createCanteenTable(
  canteenId: string,
  name: string,
  points: Point[],
): Promise<CanteenTable> {
  if (USE_MOCK) {
    const created: CanteenTable = {
      id: `table-${Date.now()}`,
      name,
      status: 'unknown',
      interfacePositionX: null,
      interfacePositionY: null,
      nSidedPolygon: 4,
      containerAreaWidth: 120,
      containerAreaHeight: 120,
      points: points.map((p, i) => ({ id: i + 1, x: p.x, y: p.y })),
    };
    const o = readOverrides();
    o.createdTables[canteenId] = [...(o.createdTables[canteenId] ?? []), created];
    writeOverrides(o);
    await delay(null, 250);
    return created;
  }
  const response = await api.post<ApiResponseDto<any>>('/CanteenTable', {
    canteenId,
    name,
    points: points.map((p) => ({ x: p.x, y: p.y })),
  });
  return mapTable(response.data.data ?? {});
}

export async function updateCanteenTable(
  id: string,
  name: string,
  points: Point[],
): Promise<void> {
  if (USE_MOCK) {
    const o = readOverrides();
    o.tableName[id] = name;
    o.tablePoints[id] = points;
    writeOverrides(o);
    await delay(null, 250);
    return;
  }
  await api.put<ApiResponseDto<any>>(`/CanteenTable/${id}`, {
    id,
    name,
    points: points.map((p) => ({ id: p.id ?? 0, x: p.x, y: p.y, canteenTableId: id })),
  });
}

export interface CalibrationFrame {
  image: string;
  width: number;
  height: number;
}

function mockFrame(label: string): CalibrationFrame {
  const width = 1280;
  const height = 720;
  const svg = `<svg xmlns='http://www.w3.org/2000/svg' width='${width}' height='${height}'>
    <defs><pattern id='g' width='80' height='80' patternUnits='userSpaceOnUse'>
      <path d='M80 0H0V80' fill='none' stroke='#1e293b' stroke-width='1'/></pattern></defs>
    <rect width='100%' height='100%' fill='#0f172a'/>
    <rect width='100%' height='100%' fill='url(#g)'/>
    <text x='50%' y='48%' fill='#334155' font-family='sans-serif' font-size='58' font-weight='700' text-anchor='middle'>${label}</text>
    <text x='50%' y='56%' fill='#1e293b' font-family='sans-serif' font-size='24' font-weight='600' letter-spacing='4' text-anchor='middle'>REFERENCE FRAME (MOCK)</text>
  </svg>`;
  return { image: `data:image/svg+xml;utf8,${encodeURIComponent(svg)}`, width, height };
}

export async function getCalibrationFrame(cameraSettingId: string, label = 'Canteen'): Promise<CalibrationFrame> {
  if (USE_MOCK) {
    return delay(mockFrame(label), 300);
  }
  const response = await api.get<ApiResponseDto<any>>(`/CameraDevice/calibration-frame/${cameraSettingId}`);
  const data = response.data.data ?? {};
  const raw: string = data.image ?? '';
  return {
    image: raw.startsWith('data:') ? raw : `data:image/jpeg;base64,${raw}`,
    width: data.width || 1280,
    height: data.height || 720,
  };
}

export async function getAvailableCameras(): Promise<CameraDevice[]> {
  if (USE_MOCK) {
    return delay(
      [
        { deviceName: 'Logitech BRIO 4K', devicePath: 'usb#vid_046d&pid_085e#mock-0' },
        { deviceName: 'Integrated Webcam', devicePath: 'usb#vid_04f2&pid_b6d9#mock-1' },
      ],
      300,
    );
  }
  const response = await api.get<ApiResponseDto<CameraDevice[]>>('/CameraDevice/available');
  return response.data.data ?? [];
}

export interface CameraBindingInput {
  deviceName: string;
  devicePath: string;
  delayedIntervalSeconds: number;
}

export async function createCameraSetting(
  canteenId: string,
  input: CameraBindingInput,
): Promise<CameraSetting> {
  if (USE_MOCK) {
    const o = readOverrides();
    const setting: CameraSetting = {
      id: `camera-${canteenId}`,
      canteenId,
      devicePath: input.devicePath,
      deviceName: input.deviceName,
      delayedIntervalSeconds: input.delayedIntervalSeconds,
      isActive: true,
      createdAt: new Date().toISOString(),
    };
    o.cameraSetting[canteenId] = setting;
    writeOverrides(o);
    await delay(null, 250);
    return setting;
  }
  const response = await api.post<ApiResponseDto<any>>('/CameraSetting', { canteenId, ...input });
  return mapCameraSetting(response.data.data)!;
}

export async function updateCameraSetting(
  id: string,
  canteenId: string,
  input: CameraBindingInput & { isActive: boolean },
): Promise<CameraSetting> {
  if (USE_MOCK) {
    const o = readOverrides();
    const setting: CameraSetting = {
      ...(o.cameraSetting[canteenId] ?? {
        id,
        canteenId,
        createdAt: new Date().toISOString(),
      }),
      id,
      canteenId,
      devicePath: input.devicePath,
      deviceName: input.deviceName,
      delayedIntervalSeconds: input.delayedIntervalSeconds,
      isActive: input.isActive,
    };
    o.cameraSetting[canteenId] = setting;
    writeOverrides(o);
    await delay(null, 250);
    return setting;
  }
  const response = await api.put<ApiResponseDto<any>>(`/CameraSetting/${id}`, { canteenId, ...input });
  return mapCameraSetting(response.data.data)!;
}

const SETTINGS_KEY = 'lunchspot_settings_mock';

const DEFAULT_YOLO: YoloSetting = { confidenceThreshold: 0.25, iouThreshold: 0.7 };
const DEFAULT_OCCUPANCY: OccupancySetting = {
  personEnterThresholdSeconds: 3,
  personExitThresholdSeconds: 6,
  minimumOverlapThreshold: 0.05,
  cacheDurationSeconds: 60,
};

interface SettingsStore {
  yolo?: YoloSetting;
  occupancy?: OccupancySetting;
}

function readSettings(): SettingsStore {
  try {
    return JSON.parse(localStorage.getItem(SETTINGS_KEY) ?? '{}');
  } catch {
    return {};
  }
}

function writeSettings(s: SettingsStore) {
  localStorage.setItem(SETTINGS_KEY, JSON.stringify(s));
}

export async function getYoloSetting(): Promise<YoloSetting> {
  if (USE_MOCK) return delay(readSettings().yolo ?? DEFAULT_YOLO);
  const response = await api.get<ApiResponseDto<any>>('/YoloSetting');
  const d = response.data.data ?? {};
  return { confidenceThreshold: d.confidenceThreshold, iouThreshold: d.iouThreshold };
}

export async function updateYoloSetting(input: YoloSetting): Promise<YoloSetting> {
  if (USE_MOCK) {
    const s = readSettings();
    s.yolo = input;
    writeSettings(s);
    return delay(input, 250);
  }
  const response = await api.put<ApiResponseDto<any>>('/YoloSetting', input);
  const d = response.data.data ?? input;
  return { confidenceThreshold: d.confidenceThreshold, iouThreshold: d.iouThreshold };
}

function mapOccupancy(d: any): OccupancySetting {
  return {
    personEnterThresholdSeconds: d.personEnterThresholdSeconds,
    personExitThresholdSeconds: d.personExitThresholdSeconds,
    minimumOverlapThreshold: d.minimumOverlapThreshold,
    cacheDurationSeconds: d.cacheDurationSeconds,
  };
}

export async function getOccupancySetting(): Promise<OccupancySetting> {
  if (USE_MOCK) return delay(readSettings().occupancy ?? DEFAULT_OCCUPANCY);
  const response = await api.get<ApiResponseDto<any>>('/OccupancySetting');
  return mapOccupancy(response.data.data ?? {});
}

export async function updateOccupancySetting(input: OccupancySetting): Promise<OccupancySetting> {
  if (USE_MOCK) {
    const s = readSettings();
    s.occupancy = input;
    writeSettings(s);
    return delay(input, 250);
  }
  const response = await api.put<ApiResponseDto<any>>('/OccupancySetting', input);
  return mapOccupancy(response.data.data ?? input);
}

export async function updateCanteenTableInterface(
  id: string,
  layout: InterfaceLayout,
): Promise<void> {
  if (USE_MOCK) {
    const o = readOverrides();
    o.tableLayout[id] = layout;
    writeOverrides(o);
    await delay(null, 200);
    return;
  }
  await api.put<ApiResponseDto<any>>(`/CanteenTable/interface/${id}`, { id, ...layout });
}
