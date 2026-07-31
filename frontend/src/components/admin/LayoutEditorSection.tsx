import { useEffect, useMemo, useRef, useState } from 'react';
import { useMutation, useQueryClient, type QueryClient } from '@tanstack/react-query';
import {
  DndContext,
  PointerSensor,
  useDraggable,
  useDroppable,
  useSensor,
  useSensors,
  type DragEndEvent,
  type DragMoveEvent,
} from '@dnd-kit/core';
import { RotateCw, RotateCcw, Save, Undo2, Shapes, Check, AlertTriangle } from 'lucide-react';
import { useCanteen, canteenKey } from '../../hooks/useCanteen';
import { updateCanteenTableInterface } from '../../services/api';
import { TableGlyph } from '../layout/TableGlyph';
import {
  boxesOverlap,
  CANVAS_HEIGHT,
  CANVAS_WIDTH,
  MIN_TABLE_SIZE,
  clamp,
  rotatePointCCW,
  rotatePointCW,
  snapToGrid,
} from '../layout/canvas';
import { CIRCLE_SIDES } from '../../utils/shapes';
import type { CanteenTable } from '../../types/canteen';

type PlacedTable = CanteenTable & { interfacePositionX: number; interfacePositionY: number };

const isPlaced = (t: CanteenTable): t is PlacedTable =>
  t.interfacePositionX != null && t.interfacePositionY != null;

const round = (n: number | null) => (n == null ? null : Math.round(n));

const layoutOf = (t: CanteenTable) => ({
  interfacePositionX: round(t.interfacePositionX),
  interfacePositionY: round(t.interfacePositionY),
  nSidedPolygon: t.nSidedPolygon,
  containerAreaWidth: t.containerAreaWidth,
  containerAreaHeight: t.containerAreaHeight,
});

function fit(t: CanteenTable): CanteenTable {
  const w = clamp(t.containerAreaWidth, MIN_TABLE_SIZE, CANVAS_WIDTH);
  const h = clamp(t.containerAreaHeight, MIN_TABLE_SIZE, CANVAS_HEIGHT);
  return {
    ...t,
    containerAreaWidth: w,
    containerAreaHeight: h,
    interfacePositionX: isPlaced(t) ? clamp(t.interfacePositionX, w / 2, CANVAS_WIDTH - w / 2) : null,
    interfacePositionY: isPlaced(t) ? clamp(t.interfacePositionY, h / 2, CANVAS_HEIGHT - h / 2) : null,
  };
}

async function persistLayout(tables: CanteenTable[], canteenId: string, queryClient: QueryClient) {
  await Promise.all(
    tables.filter(isPlaced).map((t) =>
      updateCanteenTableInterface(t.id, {
        interfacePositionX: Math.round(t.interfacePositionX),
        interfacePositionY: Math.round(t.interfacePositionY),
        nSidedPolygon: t.nSidedPolygon,
        containerAreaWidth: t.containerAreaWidth,
        containerAreaHeight: t.containerAreaHeight,
      }),
    ),
  );
  await queryClient.invalidateQueries({ queryKey: canteenKey(canteenId) });
}

const SHAPES = [
  { label: 'Rectangle', value: 4 },
  { label: 'Triangle', value: 3 },
  { label: 'Hexagon', value: 6 },
  { label: 'Octagon', value: 8 },
  { label: 'Circle', value: CIRCLE_SIDES },
];

export function LayoutEditorSection({ canteenId }: { canteenId: string }) {
  const queryClient = useQueryClient();
  const { data, isPending } = useCanteen(canteenId);

  const [draft, setDraft] = useState<CanteenTable[]>([]);
  const [selectedId, setSelectedId] = useState<string>();
  const [preview, setPreview] = useState<
    { id: string; x: number; y: number; invalid: boolean; conflictWithId?: string } | null
  >(null);
  const [overlapNotice, setOverlapNotice] = useState<string | null>(null);
  const [shakeTableId, setShakeTableId] = useState<string | null>(null);
  const loadedRef = useRef<string>('');
  const canvasRef = useRef<HTMLDivElement>(null);
  const wrapperRef = useRef<HTMLDivElement>(null);

  const [scale, setScale] = useState(1);

  useEffect(() => {
    if (data && loadedRef.current !== data.id) {
      setDraft(data.canteenTables.map((t) => fit({ ...t })));
      loadedRef.current = data.id;
      setSelectedId(undefined);
    }
  }, [data]);

  useEffect(() => {
    const el = wrapperRef.current;
    if (!el) return;
    const update = () => setScale(el.clientWidth / CANVAS_WIDTH);
    update();
    const observer = new ResizeObserver(update);
    observer.observe(el);
    return () => observer.disconnect();
  }, [isPending]);

  useEffect(() => {
    if (!overlapNotice) return;
    const timer = setTimeout(() => setOverlapNotice(null), 2600);
    return () => clearTimeout(timer);
  }, [overlapNotice]);

  useEffect(() => {
    if (!shakeTableId) return;
    const timer = setTimeout(() => setShakeTableId(null), 420);
    return () => clearTimeout(timer);
  }, [shakeTableId]);

  const sensors = useSensors(useSensor(PointerSensor, { activationConstraint: { distance: 4 } }));

  const dirty = useMemo(() => {
    if (!data) return false;
    return JSON.stringify(data.canteenTables.map(layoutOf)) !== JSON.stringify(draft.map(layoutOf));
  }, [data, draft]);

  const saveMutation = useMutation({
    mutationFn: () => persistLayout(draft, canteenId, queryClient),
  });

  const autoSaveRef = useRef({ dirty, draft, canteenId });
  autoSaveRef.current = { dirty, draft, canteenId };

  useEffect(() => {
    return () => {
      const { dirty, draft, canteenId } = autoSaveRef.current;
      if (dirty) void persistLayout(draft, canteenId, queryClient);
    };
  }, [queryClient]);

  const placedTables = draft.filter(isPlaced);
  const unplacedTables = draft.filter((t) => !isPlaced(t));

  const selected = draft.find((t) => t.id === selectedId);

  const updateSelected = (patch: Partial<CanteenTable>) =>
    setDraft((prev) => prev.map((t) => (t.id === selectedId ? fit({ ...t, ...patch }) : t)));

  const rotateTable = () => {
    if (!selected) return;
    updateSelected({
      containerAreaWidth: selected.containerAreaHeight,
      containerAreaHeight: selected.containerAreaWidth,
    });
  };

  const rotateAll = (dir: 'cw' | 'ccw') => {
    setDraft((prev) =>
      prev.map((t) => {
        if (!isPlaced(t)) {
          return fit({ ...t, containerAreaWidth: t.containerAreaHeight, containerAreaHeight: t.containerAreaWidth });
        }
        const p =
          dir === 'cw'
            ? rotatePointCW(t.interfacePositionX, t.interfacePositionY)
            : rotatePointCCW(t.interfacePositionX, t.interfacePositionY);
        return fit({
          ...t,
          interfacePositionX: p.x,
          interfacePositionY: p.y,
          containerAreaWidth: t.containerAreaHeight,
          containerAreaHeight: t.containerAreaWidth,
        });
      }),
    );
  };

  const resizeTable = (id: string, w: number, h: number) =>
    setDraft((prev) =>
      prev.map((t) =>
        t.id === id ? fit({ ...t, containerAreaWidth: snapToGrid(w), containerAreaHeight: snapToGrid(h) }) : t,
      ),
    );

  const snappedTarget = (t: PlacedTable, dx: number, dy: number) => ({
    x: clamp(snapToGrid(t.interfacePositionX + dx), t.containerAreaWidth / 2, CANVAS_WIDTH - t.containerAreaWidth / 2),
    y: clamp(snapToGrid(t.interfacePositionY + dy), t.containerAreaHeight / 2, CANVAS_HEIGHT - t.containerAreaHeight / 2),
  });


  const pointerCanvasTarget = (event: DragMoveEvent | DragEndEvent, w: number, h: number) => {
    const rect = canvasRef.current?.getBoundingClientRect();
    const activatorEvent = event.activatorEvent as PointerEvent;
    if (!rect || typeof activatorEvent.clientX !== 'number') return null;
    const x = (activatorEvent.clientX + event.delta.x - rect.left) * (CANVAS_WIDTH / rect.width);
    const y = (activatorEvent.clientY + event.delta.y - rect.top) * (CANVAS_HEIGHT / rect.height);
    if (x < 0 || y < 0 || x > CANVAS_WIDTH || y > CANVAS_HEIGHT) return null;
    return {
      x: clamp(snapToGrid(x), w / 2, CANVAS_WIDTH - w / 2),
      y: clamp(snapToGrid(y), h / 2, CANVAS_HEIGHT - h / 2),
    };
  };

  const findOverlap = (
    target: { x: number; y: number },
    size: { containerAreaWidth: number; containerAreaHeight: number },
    excludeId: string,
  ) =>
    placedTables.find(
      (t) =>
        t.id !== excludeId &&
        boxesOverlap(
          { x: target.x, y: target.y, width: size.containerAreaWidth, height: size.containerAreaHeight },
          { x: t.interfacePositionX, y: t.interfacePositionY, width: t.containerAreaWidth, height: t.containerAreaHeight },
        ),
    );

  const rejectPlacement = (table: CanteenTable, blocker: PlacedTable) => {
    setOverlapNotice(`${table.name} would overlap ${blocker.name} there — try another spot.`);
    setShakeTableId(table.id);
  };

  const handleDragMove = (event: DragMoveEvent) => {
    const { active, delta } = event;
    const placedTable = placedTables.find((t) => t.id === active.id);
    if (placedTable) {
      const target = snappedTarget(placedTable, delta.x / scale, delta.y / scale);
      const blocker = findOverlap(target, placedTable, placedTable.id);
      setPreview({ id: placedTable.id, ...target, invalid: !!blocker, conflictWithId: blocker?.id });
      return;
    }
    const trayTable = unplacedTables.find((t) => t.id === active.id);
    if (!trayTable) return;
    const target = pointerCanvasTarget(event, trayTable.containerAreaWidth, trayTable.containerAreaHeight);
    if (!target) {
      setPreview(null);
      return;
    }
    const blocker = findOverlap(target, trayTable, trayTable.id);
    setPreview({ id: trayTable.id, ...target, invalid: !!blocker, conflictWithId: blocker?.id });
  };

  const handleDragEnd = (event: DragEndEvent) => {
    const { active, delta, over } = event;
    setPreview(null);

    const trayTable = unplacedTables.find((t) => t.id === active.id);
    if (trayTable) {
      if (over?.id !== 'canvas') return;
      const target = pointerCanvasTarget(event, trayTable.containerAreaWidth, trayTable.containerAreaHeight);
      if (!target) return;
      const blocker = findOverlap(target, trayTable, trayTable.id);
      if (blocker) {
        rejectPlacement(trayTable, blocker);
        return; 
      }
      setDraft((prev) =>
        prev.map((t) =>
          t.id === trayTable.id
            ? fit({ ...t, interfacePositionX: target.x, interfacePositionY: target.y })
            : t,
        ),
      );
      return;
    }

    const placedTable = placedTables.find((t) => t.id === active.id);
    if (!placedTable) return;
    const target = snappedTarget(placedTable, delta.x / scale, delta.y / scale);
    const blocker = findOverlap(target, placedTable, placedTable.id);
    if (blocker) {
      rejectPlacement(placedTable, blocker);
      return;
    }
    setDraft((prev) =>
      prev.map((t) => (t.id === active.id ? { ...t, interfacePositionX: target.x, interfacePositionY: target.y } : t)),
    );
  };

  if (isPending || !data) {
    return <div className="h-[560px] rounded-2xl bg-slate-100 animate-pulse" />;
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <span className="section-label !mb-0 mr-1">All tables</span>
          <ToolButton onClick={() => rotateAll('ccw')} label="Rotate all tables counter-clockwise">
            <RotateCcw size={15} />
          </ToolButton>
          <ToolButton onClick={() => rotateAll('cw')} label="Rotate all tables clockwise">
            <RotateCw size={15} />
            <span className="text-xs font-semibold">90°</span>
          </ToolButton>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={() => setDraft(data.canteenTables.map((t) => fit({ ...t })))}
            disabled={!dirty || saveMutation.isPending}
            className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
          >
            <Undo2 size={14} /> Reset
          </button>
          <button
            onClick={() => saveMutation.mutate()}
            disabled={!dirty || saveMutation.isPending}
            className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 transition-colors shadow-sm"
          >
            {saveMutation.isSuccess && !dirty ? (
              <>
                <Check size={14} /> Saved
              </>
            ) : (
              <>
                <Save size={14} /> {saveMutation.isPending ? 'Saving…' : 'Save layout'}
              </>
            )}
          </button>
        </div>
      </div>

      {saveMutation.isError && (
        <div className="rounded-xl bg-red-50 border border-red-200 px-3.5 py-2.5 text-xs font-medium text-red-700">
          Could not save the layout. Please try again.
        </div>
      )}

      {overlapNotice && (
        <div className="flex items-center gap-2 rounded-xl bg-red-50 border border-red-200 px-3.5 py-2.5 text-xs font-medium text-red-700 animate-in fade-in slide-in-from-top-1">
          <AlertTriangle size={14} className="shrink-0" />
          {overlapNotice}
        </div>
      )}

      <div className="rounded-2xl border border-slate-200 bg-slate-50 p-3 flex flex-wrap items-center gap-3 min-h-[56px]">
        {selected ? (
          <>
            <span className="text-sm font-semibold text-slate-800">{selected.name}</span>
            <div className="h-4 w-px bg-slate-200" />
            <ToolButton onClick={rotateTable} label="Rotate table 90°">
              <RotateCw size={15} />
              <span className="text-xs font-semibold">90°</span>
            </ToolButton>
            <div className="inline-flex items-center gap-1.5 text-slate-500">
              <Shapes size={15} />
              <select
                value={selected.nSidedPolygon < 3 ? 4 : selected.nSidedPolygon}
                onChange={(e) => updateSelected({ nSidedPolygon: Number(e.target.value) })}
                className="rounded-lg border border-slate-200 bg-white px-2 py-1 text-xs font-semibold text-slate-700 focus:outline-none focus:border-blue-500"
              >
                {SHAPES.map((s) => (
                  <option key={s.value} value={s.value}>
                    {s.label}
                  </option>
                ))}
              </select>
            </div>
            <span className="text-xs text-slate-400">Drag the corner handle to resize.</span>
            <span className="ml-auto text-xs text-slate-400 tabular-nums">
              {isPlaced(selected) && (
                <>x {Math.round(selected.interfacePositionX)} · y {Math.round(selected.interfacePositionY)} · </>
              )}
              {Math.round(selected.containerAreaWidth)}×{Math.round(selected.containerAreaHeight)}
            </span>
          </>
        ) : (
          <span className="text-xs text-slate-400">
            Select a table to rotate, resize, or change its shape. Drag any table to reposition it.
          </span>
        )}
      </div>

      <DndContext
        sensors={sensors}
        onDragMove={handleDragMove}
        onDragEnd={handleDragEnd}
        onDragCancel={() => setPreview(null)}
      >
        {unplacedTables.length > 0 && (
          <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50/60 p-3">
            <span className="section-label mb-2! block">Unplaced tables</span>
            <div className="flex flex-wrap gap-3">
              {unplacedTables.map((t) => (
                <TrayTable
                  key={t.id}
                  table={t}
                  selected={t.id === selectedId}
                  shaking={shakeTableId === t.id}
                  onSelect={() => setSelectedId(t.id)}
                />
              ))}
            </div>
          </div>
        )}

        <div ref={wrapperRef} className="relative w-full" style={{ height: CANVAS_HEIGHT * scale }}>
          <CanvasSurface
            canvasRef={canvasRef}
            scale={scale}
            onPointerDown={(e) => {
              if (e.target === e.currentTarget) setSelectedId(undefined);
            }}
          >
            {draft.length === 0 && (
              <div className="absolute inset-0 grid place-items-center p-6 text-center pointer-events-none">
                <div>
                  <p className="text-sm font-semibold text-slate-400">No tables to arrange</p>
                  <p className="mt-1 text-xs text-slate-400">
                    This canteen has no tables yet — once some exist they'll appear here to place.
                  </p>
                </div>
              </div>
            )}

            {preview &&
              (() => {
                const t = draft.find((x) => x.id === preview.id);
                if (!t) return null;
                return (
                  <div
                    className="table-anchor"
                    style={{ left: preview.x, top: preview.y, zIndex: 5, pointerEvents: 'none' }}
                  >
                    <div style={{ position: 'relative', opacity: preview.invalid ? 0.6 : 0.45, filter: 'grayscale(0.2)' }}>
                      <TableGlyph table={t} />
                      {preview.invalid && (
                        <div
                          className="absolute inset-0 rounded-md border-2 border-dashed border-red-500"
                          style={{ boxShadow: '0 0 0 4px rgba(239,68,68,0.25)' }}
                        />
                      )}
                    </div>
                  </div>
                );
              })()}

            {placedTables.map((table) => (
              <DraggableTable
                key={table.id}
                table={table}
                selected={table.id === selectedId}
                conflicted={preview?.conflictWithId === table.id}
                shaking={shakeTableId === table.id}
                canvasRef={canvasRef}
                scale={scale}
                onSelect={() => setSelectedId(table.id)}
                onResize={resizeTable}
              />
            ))}
          </CanvasSurface>
        </div>
      </DndContext>
    </div>
  );
}

function CanvasSurface({
  canvasRef,
  scale,
  onPointerDown,
  children,
}: {
  canvasRef: React.RefObject<HTMLDivElement | null>;
  scale: number;
  onPointerDown: (e: React.PointerEvent<HTMLDivElement>) => void;
  children: React.ReactNode;
}) {
  const { setNodeRef } = useDroppable({ id: 'canvas' });

  return (
    <div
      ref={(node) => {
        canvasRef.current = node;
        setNodeRef(node);
      }}
      className="placement-canvas"
      style={{
        position: 'absolute',
        top: 0,
        left: 0,
        width: CANVAS_WIDTH,
        height: CANVAS_HEIGHT,
        transform: `scale(${scale})`,
        transformOrigin: 'top left',
      }}
      onPointerDown={onPointerDown}
    >
      {children}
    </div>
  );
}

function DraggableTable({
  table,
  selected,
  conflicted,
  shaking,
  canvasRef,
  scale,
  onSelect,
  onResize,
}: {
  table: PlacedTable;
  selected: boolean;
  conflicted: boolean;
  shaking: boolean;
  canvasRef: React.RefObject<HTMLDivElement | null>;
  scale: number;
  onSelect: () => void;
  onResize: (id: string, w: number, h: number) => void;
}) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({ id: table.id });
  const local = transform ? { x: transform.x / scale, y: transform.y / scale } : { x: 0, y: 0 };

  const startResize = (e: React.PointerEvent) => {
    e.stopPropagation();
    e.preventDefault();
    const move = (ev: PointerEvent) => {
      const rect = canvasRef.current?.getBoundingClientRect();
      if (!rect) return;
      const px = (ev.clientX - rect.left) * (CANVAS_WIDTH / rect.width);
      const py = (ev.clientY - rect.top) * (CANVAS_HEIGHT / rect.height);
      onResize(table.id, 2 * Math.abs(px - table.interfacePositionX), 2 * Math.abs(py - table.interfacePositionY));
    };
    const up = () => {
      window.removeEventListener('pointermove', move);
      window.removeEventListener('pointerup', up);
    };
    window.addEventListener('pointermove', move);
    window.addEventListener('pointerup', up);
  };

  return (
    <div
      ref={setNodeRef}
      className="table-anchor"
      style={{
        left: table.interfacePositionX,
        top: table.interfacePositionY,
        transform: `translate(-50%, -50%) translate3d(${local.x}px, ${local.y}px, 0)`,
        cursor: isDragging ? 'grabbing' : 'grab',
        zIndex: selected ? 30 : isDragging ? 40 : 10,
        touchAction: 'none',
      }}
      onClick={onSelect}
      {...listeners}
      {...attributes}
    >
      <div className={shaking ? 'table-shake' : undefined} style={{ position: 'relative' }}>
        <TableGlyph table={table} selected={selected} />
        {conflicted && (
          <div
            className="absolute inset-0 rounded-md border-2 border-dashed border-red-500 pointer-events-none"
            style={{ boxShadow: '0 0 0 4px rgba(239,68,68,0.25)' }}
          />
        )}
      </div>
      {selected && (
        <span
          role="slider"
          aria-label="Resize table"
          tabIndex={0}
          onPointerDown={startResize}
          className="absolute h-3.5 w-3.5 rounded-sm border-2 border-blue-500 bg-white shadow-sm"
          style={{ right: -7, bottom: -7, cursor: 'nwse-resize', zIndex: 50, touchAction: 'none' }}
        />
      )}
    </div>
  );
}

function TrayTable({
  table,
  selected,
  shaking,
  onSelect,
}: {
  table: CanteenTable;
  selected: boolean;
  shaking: boolean;
  onSelect: () => void;
}) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({ id: table.id });

  return (
    <div
      ref={setNodeRef}
      onClick={onSelect}
      style={{
        transform: transform ? `translate3d(${transform.x}px, ${transform.y}px, 0)` : undefined,
        cursor: isDragging ? 'grabbing' : 'grab',
        opacity: isDragging ? 0.5 : 1,
        zIndex: isDragging ? 40 : undefined,
        touchAction: 'none',
      }}
      className={`flex flex-col items-center gap-1 rounded-xl border p-2 bg-white transition-colors ${
        selected ? 'border-blue-400 ring-2 ring-blue-100' : 'border-slate-200'
      }${shaking ? ' table-shake' : ''}`}
      {...listeners}
      {...attributes}
    >
      <TableGlyph table={table} selected={selected} />
      <span className="text-[10px] font-semibold text-slate-500">{table.name}</span>
    </div>
  );
}

function ToolButton({
  children,
  onClick,
  label,
}: {
  children: React.ReactNode;
  onClick: () => void;
  label: string;
}) {
  return (
    <button
      type="button"
      onClick={onClick}
      aria-label={label}
      title={label}
      className="inline-flex items-center gap-1 px-2.5 py-2 rounded-xl bg-white border border-slate-200 text-slate-600 hover:bg-slate-50 hover:text-slate-900 transition-colors"
    >
      {children}
    </button>
  );
}
