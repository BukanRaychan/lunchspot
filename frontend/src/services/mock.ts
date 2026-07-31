import type { CameraSetting, Canteen, CanteenTable, TableStatusName } from '../types/canteen';
import { tableVertices } from '../utils/shapes';

let seq = 0;

type Spec = [
  name: string,
  status: TableStatusName,
  cx: number | null,
  cy: number | null,
  w: number,
  h: number,
  nSided: number,
];

function makeTable([name, status, cx, cy, w, h, nSided]: Spec): CanteenTable {
  seq += 1;
  const originX = cx ?? 0;
  const originY = cy ?? 0;
  const verts = tableVertices(w, h, nSided).map((p) => ({
    x: Math.round(originX - w / 2 + p.x),
    y: Math.round(originY - h / 2 + p.y),
  }));
  return {
    id: `table-${seq}`,
    name,
    status,
    interfacePositionX: cx,
    interfacePositionY: cy,
    nSidedPolygon: nSided,
    containerAreaWidth: w,
    containerAreaHeight: h,
    points: verts.map((p, i) => ({ id: i + 1, x: p.x, y: p.y })),
  };
}

function makeCanteen(id: string, name: string, specs: Spec[], cameraSetting: CameraSetting | null = null): Canteen {
  return {
    id,
    name,
    createdAt: '2026-07-19T06:42:10Z',
    updatedAt: '2026-07-20T09:10:00Z',
    canteenTables: specs.map(makeTable),
    cameraSetting,
  };
}

export const mockCanteenA = makeCanteen('canteen-a', 'Ridgeline Hall', [
  ['North 01', 'available', 190, 160, 150, 100, 0],
  ['North 02', 'occupied', 410, 160, 150, 100, 0],
  ['North 03', 'available', 630, 160, 120, 120, 6],
  ['Garden 01', 'available', 190, 350, 150, 110, 0],
  ['Garden 02', 'occupied', 410, 350, 150, 100, 0],
  ['Garden 03', 'unknown', 630, 350, 130, 130, 8],
  ['Window 01', 'available', 190, 540, 120, 120, 4],
  ['Window 02', 'available', 410, 540, 150, 100, 0],
  ['Window 03', 'occupied', 630, 540, 150, 100, 0],
  ['New Table 01', 'available', null, null, 120, 120, 4],
]);

export const mockCanteenB = makeCanteen(
  'canteen-b',
  'Foundry Cafe',
  [
    ['Bench 01', 'unknown', 220, 190, 160, 110, 0],
    ['Bench 02', 'available', 470, 190, 160, 110, 0],
    ['Bench 03', 'available', 700, 190, 120, 120, 3],
    ['Booth 01', 'available', 220, 400, 130, 130, 6],
    ['Booth 02', 'occupied', 470, 400, 160, 110, 0],
    ['Booth 03', 'available', 700, 400, 160, 110, 0],
  ],
  {
    id: 'camera-canteen-b',
    canteenId: 'canteen-b',
    devicePath: 'usb#vid_046d&pid_085e#mock-0',
    deviceName: 'Logitech BRIO 4K',
    delayedIntervalSeconds: 5,
    isActive: true,
    createdAt: '2026-07-19T06:42:10Z',
  },
);

export const mockCanteenC = makeCanteen('canteen-c', 'Terrace Kitchen', [
  ['Veranda 01', 'occupied', 200, 180, 150, 100, 0],
  ['Veranda 02', 'occupied', 420, 180, 150, 100, 0],
  ['Veranda 03', 'available', 640, 180, 120, 120, 5],
  ['Courtyard 01', 'occupied', 200, 370, 130, 130, 6],
  ['Courtyard 02', 'occupied', 420, 370, 150, 100, 0],
  ['Courtyard 03', 'available', 640, 370, 150, 100, 0],
  ['Patio 01', 'occupied', 310, 550, 150, 100, 0],
  ['Patio 02', 'available', 530, 550, 120, 120, 4],
]);

export const mockCanteenList: Canteen[] = [mockCanteenA, mockCanteenB, mockCanteenC];
