import type { CanteenTable } from '../../types/canteen';
import { statusInfo } from '../../utils/status';
import { CIRCLE_SIDES, tableVertices, toPointsAttr } from '../../utils/shapes';

export function TableGlyph({
  table,
  selected = false,
  muted = false,
}: {
  table: CanteenTable;
  selected?: boolean;
  muted?: boolean;
}) {
  const w = table.containerAreaWidth;
  const h = table.containerAreaHeight;
  const info = statusInfo[table.status];
  const isCircle = table.nSidedPolygon >= CIRCLE_SIDES;
  const shapeStyle = {
    filter: selected ? 'brightness(1.08) drop-shadow(0 6px 14px rgba(15,23,42,0.22))' : 'none',
  } as const;
  const strokeWidth = selected ? 5 : 3;

  return (
    <svg
      width={w}
      height={h}
      viewBox={`0 0 ${w} ${h}`}
      className="block overflow-visible"
      style={{ opacity: muted ? 0.55 : 1, transition: 'opacity 0.2s' }}
    >
      {isCircle ? (
        <ellipse
          cx={w / 2}
          cy={h / 2}
          rx={w / 2}
          ry={h / 2}
          fill={info.fill}
          stroke="#ffffff"
          strokeWidth={strokeWidth}
          style={shapeStyle}
        />
      ) : (
        <polygon
          points={toPointsAttr(tableVertices(w, h, table.nSidedPolygon))}
          fill={info.fill}
          stroke="#ffffff"
          strokeWidth={strokeWidth}
          strokeLinejoin="round"
          style={shapeStyle}
        />
      )}
      <text
        x={w / 2}
        y={h / 2}
        textAnchor="middle"
        dominantBaseline="central"
        fill="#ffffff"
        fontSize={13}
        fontWeight={700}
        style={{ pointerEvents: 'none' }}
      >
        {table.name}
      </text>
    </svg>
  );
}
