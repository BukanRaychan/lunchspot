import type { CanteenTable } from '../../types/canteen';
import { TableGlyph } from './TableGlyph';
import { CANVAS_HEIGHT, CANVAS_WIDTH } from './canvas';

type PlacedTable = CanteenTable & { interfacePositionX: number; interfacePositionY: number };

const isPlaced = (table: CanteenTable): table is PlacedTable =>
  table.interfacePositionX != null && table.interfacePositionY != null;

export function PlacementCanvas({
  tables,
  selectedId,
  onSelect,
}: {
  tables: CanteenTable[];
  selectedId?: string;
  onSelect?: (table: CanteenTable) => void;
}) {
  return (
    <div className="grid h-[420px] w-full place-items-center rounded-2xl bg-slate-100 p-3 sm:h-[520px]">
      <svg
        viewBox={`0 0 ${CANVAS_WIDTH} ${CANVAS_HEIGHT}`}
        preserveAspectRatio="xMidYMid meet"
        className="h-full w-full"
        aria-label="Cafeteria floor plan"
      >
        <defs>
          <pattern id="floor-grid" width="40" height="40" patternUnits="userSpaceOnUse">
            <path d="M40 0H0V40" fill="none" stroke="#e6dbc7" strokeWidth="1" />
          </pattern>
        </defs>
        <rect
          x={0}
          y={0}
          width={CANVAS_WIDTH}
          height={CANVAS_HEIGHT}
          rx={16}
          fill="#f6efe2"
          stroke="#ddd2bf"
        />
        <rect x={0} y={0} width={CANVAS_WIDTH} height={CANVAS_HEIGHT} rx={16} fill="url(#floor-grid)" />

        {tables
          .filter(isPlaced)
          .map((table) => (
            <g
              key={table.id}
              transform={`translate(${table.interfacePositionX - table.containerAreaWidth / 2}, ${
                table.interfacePositionY - table.containerAreaHeight / 2
              })`}
              style={{ cursor: 'pointer' }}
              onClick={() => onSelect?.(table)}
              aria-label={`${table.name}: ${table.status}`}
            >
              <TableGlyph table={table} selected={table.id === selectedId} />
            </g>
          ))}
      </svg>
    </div>
  );
}
