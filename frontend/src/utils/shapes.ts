import type { Point } from '../types/canteen';

export const CIRCLE_SIDES = 40;

export function tableVertices(w: number, h: number, nSided: number): Point[] {
  if (!nSided || nSided < 3 || nSided === 4) {
    return [
      { x: 0, y: 0 },
      { x: w, y: 0 },
      { x: w, y: h },
      { x: 0, y: h },
    ];
  }

  const cx = w / 2;
  const cy = h / 2;
  const rx = w / 2;
  const ry = h / 2;
  const start = -Math.PI / 2;
  const pts: Point[] = [];
  for (let i = 0; i < nSided; i++) {
    const angle = start + (i * 2 * Math.PI) / nSided;
    pts.push({ x: cx + rx * Math.cos(angle), y: cy + ry * Math.sin(angle) });
  }
  return pts;
}

export const toPointsAttr = (pts: Point[]) => pts.map((p) => `${p.x},${p.y}`).join(' ');
