export const CANVAS_WIDTH = 1000;
export const CANVAS_HEIGHT = 1000;

export const clamp = (value: number, min: number, max: number) =>
  Math.max(min, Math.min(max, value));

export const GRID_SIZE = 20
export const snapToGrid = (value: number) => Math.round(value / GRID_SIZE) * GRID_SIZE;

export const MIN_TABLE_SIZE = 100;

export function rotatePointCW(x: number, y: number) {
  return { x: CANVAS_HEIGHT - y, y: x };
}
export function rotatePointCCW(x: number, y: number) {
  return { x: y, y: CANVAS_WIDTH - x };
}

export interface LayoutBox {
  x: number;
  y: number;
  width: number;
  height: number;
}

export function boxesOverlap(a: LayoutBox, b: LayoutBox): boolean {
  const aMinX = a.x - a.width / 2;
  const aMaxX = a.x + a.width / 2;
  const aMinY = a.y - a.height / 2;
  const aMaxY = a.y + a.height / 2;

  const bMinX = b.x - b.width / 2;
  const bMaxX = b.x + b.width / 2;
  const bMinY = b.y - b.height / 2;
  const bMaxY = b.y + b.height / 2;

  return aMinX < bMaxX && aMaxX > bMinX && aMinY < bMaxY && aMaxY > bMinY;
}
