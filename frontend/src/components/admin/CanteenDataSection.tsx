import { useEffect, useMemo, useRef, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Check, Save, Undo2, X, MousePointerClick, Camera, Loader2, VideoOff, Plus, Trash2 } from 'lucide-react';
import { useCanteen, canteenKey, canteensListKey } from '../../hooks/useCanteen';
import {
  createCameraSetting,
  createCanteenTable,
  deleteCanteenTable,
  getAvailableCameras,
  getCalibrationFrame,
  updateCameraSetting,
  updateCanteen,
  updateCanteenTable,
} from '../../services/api';
import { statusInfo } from '../../utils/status';
import { toPointsAttr } from '../../utils/shapes';
import type { Canteen, CanteenTable, Point } from '../../types/canteen';

export function CanteenDataSection({ canteenId }: { canteenId: string }) {
  const { data, isPending } = useCanteen(canteenId);

  if (isPending || !data) {
    return <div className="h-[520px] rounded-2xl bg-slate-100 animate-pulse" />;
  }

  return (
    <div className="space-y-5">
      <CanteenNameEditor id={data.id} name={data.name} />
      <CameraBindingPanel canteen={data} />
      <CalibrationBoard canteen={data} />
    </div>
  );
}
function CameraBindingPanel({ canteen }: { canteen: Canteen }) {
  const queryClient = useQueryClient();
  const camera = canteen.cameraSetting;
  const [editing, setEditing] = useState(false);
  const [devicePath, setDevicePath] = useState('');
  const [delayedIntervalSeconds, setDelayedIntervalSeconds] = useState(5);

  const {
    data: availableCameras,
    isFetching: camerasLoading,
    refetch: scanCameras,
  } = useQuery({
    queryKey: ['available-cameras'],
    queryFn: getAvailableCameras,
    enabled: editing,
    staleTime: Infinity,
  });


  useEffect(() => {
    if (!editing) return;
    setDevicePath(camera?.devicePath ?? '');
    setDelayedIntervalSeconds(camera?.delayedIntervalSeconds ?? 5);
  }, [editing]);

  const closeEditor = () => {
    setEditing(false);
    setDevicePath('');
  };

  const deviceOptions = useMemo(() => {
    const list = availableCameras ? [...availableCameras] : [];
    if (camera && !list.some((d) => d.devicePath === camera.devicePath)) {
      list.unshift({ deviceName: camera.deviceName, devicePath: camera.devicePath });
    }
    return list;
  }, [availableCameras, camera]);


  const mutation = useMutation({
    mutationFn: async () => {
      const device =
        availableCameras?.find((d) => d.devicePath === devicePath) ??
        (camera && camera.devicePath === devicePath
          ? { deviceName: camera.deviceName, devicePath: camera.devicePath }
          : undefined);
      if (!device) throw new Error('Select a camera first.');
      return camera
        ? updateCameraSetting(camera.id, canteen.id, {
          deviceName: device.deviceName,
          devicePath: device.devicePath,
          delayedIntervalSeconds,
          isActive: true,
        })
        : createCameraSetting(canteen.id, {
          deviceName: device.deviceName,
          devicePath: device.devicePath,
          delayedIntervalSeconds,
        });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: canteenKey(canteen.id) });
      scanCameras();
      closeEditor();
    },
  });

  if (!editing) {
    return (
      <div className="rounded-2xl border border-slate-200 p-4 flex items-center gap-3">
        <div
          className={`h-9 w-9 shrink-0 rounded-xl grid place-items-center ${camera ? 'bg-emerald-50 text-emerald-600' : 'bg-slate-100 text-slate-400'
            }`}
        >
          {camera ? <Camera size={16} /> : <VideoOff size={16} />}
        </div>
        <div className="flex-1 min-w-0">
          <p className="section-label !mb-0.5">Detection camera</p>
          {camera ? (
            <p className="text-sm font-semibold text-slate-800 truncate">
              {camera.deviceName}{' '}
              <span className="text-xs font-normal text-slate-400">
                · checks every {camera.delayedIntervalSeconds}s
              </span>
            </p>
          ) : (
            <p className="text-sm text-slate-400">
              No camera bound — the calibration frame can't be captured until one is set.
            </p>
          )}
        </div>
        <button
          onClick={() => setEditing(true)}
          className="shrink-0 inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 transition-colors"
        >
          {camera ? 'Change' : 'Bind camera'}
        </button>
      </div>
    );
  }

  return (
    <div className="rounded-2xl border border-slate-200 p-4 space-y-3">
      <p className="section-label !mb-0">{camera ? 'Change detection camera' : 'Bind a detection camera'}</p>

      {camerasLoading ? (
        <p className="inline-flex items-center gap-1.5 text-xs text-slate-400">
          <Loader2 size={13} className="animate-spin" /> Looking for connected cameras…
        </p>
      ) : deviceOptions.length > 0 ? (
        <select
          value={devicePath}
          onChange={(e) => setDevicePath(e.target.value)}
          className="w-full px-3 py-2 rounded-lg border border-slate-200 bg-white text-sm font-medium text-slate-700 focus:outline-none focus:border-blue-500"
        >
          <option value="" disabled>
            Select a camera…
          </option>
          {deviceOptions.map((d) => (
            <option key={d.devicePath} value={d.devicePath}>
              {d.deviceName}
            </option>
          ))}
        </select>
      ) : (
        <p className="text-xs text-amber-600">No cameras detected on the server.</p>
      )}

      <div className="flex items-center gap-2">
        <label htmlFor="camera-delay-seconds" className="text-xs font-semibold text-slate-500">
          Check every
        </label>
        <input
          id="camera-delay-seconds"
          type="number"
          min={1}
          value={delayedIntervalSeconds}
          onChange={(e) => setDelayedIntervalSeconds(Math.max(1, Number(e.target.value) || 1))}
          className="w-20 px-2.5 py-1.5 rounded-lg border border-slate-200 bg-white text-sm font-medium text-slate-700 focus:outline-none focus:border-blue-500"
        />
        <span className="text-xs text-slate-500">seconds</span>
      </div>

      {mutation.isError && (
        <p className="text-xs font-medium text-red-600">Could not save the camera binding. Please try again.</p>
      )}

      <div className="flex items-center gap-2">
        <button
          onClick={closeEditor}
          disabled={mutation.isPending}
          className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
        >
          Cancel
        </button>
        <button
          onClick={() => mutation.mutate()}
          disabled={!devicePath || mutation.isPending}
          className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 disabled:hover:bg-slate-900 transition-colors shadow-sm"
        >
          <Save size={14} /> {mutation.isPending ? 'Saving…' : 'Save'}
        </button>
      </div>
    </div>
  );
}

function CanteenNameEditor({ id, name }: { id: string; name: string }) {
  const queryClient = useQueryClient();
  const [value, setValue] = useState(name);
  useEffect(() => setValue(name), [name]);

  const mutation = useMutation({
    mutationFn: () => updateCanteen(id, value.trim()),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: canteenKey(id) });
      queryClient.invalidateQueries({ queryKey: canteensListKey });
    },
  });

  const dirty = value.trim() !== name && value.trim().length > 0;

  return (
    <div className="rounded-2xl border border-slate-200 p-4">
      <label htmlFor="canteen-name" className="section-label">
        Canteen name
      </label>
      <div className="flex items-center gap-2">
        <input
          id="canteen-name"
          value={value}
          onChange={(e) => setValue(e.target.value)}
          className="flex-1 px-3.5 py-2.5 bg-slate-50 border border-slate-200 rounded-xl text-sm font-semibold text-slate-900 focus:outline-none focus:border-blue-500 focus:bg-white transition-all"
        />
        <SaveButton
          dirty={dirty}
          pending={mutation.isPending}
          saved={mutation.isSuccess && !dirty}
          onClick={() => mutation.mutate()}
        />
      </div>
    </div>
  );
}

type Drag =
  | { mode: 'vertex'; index: number }
  | { mode: 'shape'; startX: number; startY: number; base: Point[] }
  | null;

type Pulse = { x: number; y: number; kind: 'add' | 'delete'; key: number };
const NEW_TABLE_ID = '__new__';

function CalibrationBoard({ canteen }: { canteen: Canteen }) {
  const queryClient = useQueryClient();
  const tables = canteen.canteenTables;
  const camera = canteen.cameraSetting;

  const {
    data: frame,
    refetch: refetchFrame,
    isFetching: frameLoading,
  } = useQuery({
    queryKey: ['calibration-frame', canteen.id],
    queryFn: () => getCalibrationFrame(camera!.id, canteen.name),

    enabled: !!camera,
    staleTime: 60_000,
  });

  const [selectedId, setSelectedId] = useState<string>();
  const [working, setWorking] = useState<Point[]>([]);
  const [history, setHistory] = useState<Point[][]>([]);
  const [cursor, setCursor] = useState<{ imgX: number; imgY: number; px: number; py: number } | null>(null);
  const [drag, setDrag] = useState<Drag>(null);
  const [pulse, setPulse] = useState<Pulse | null>(null);
  const [switching, setSwitching] = useState(false);
  const [autoSaveError, setAutoSaveError] = useState<string | null>(null);
  const [newTableName, setNewTableName] = useState('');
  const [confirmDeleteTableId, setConfirmDeleteTableId] = useState<string | null>(null);

  const movedRef = useRef(false);
  const workingRef = useRef<Point[]>([]);
  const dragStartRef = useRef<Point[] | null>(null);
  const pendingAddRef = useRef<number | null>(null);
  const pulseKeyRef = useRef(0);
  const pulseTimerRef = useRef<number | null>(null);
  const svgRef = useRef<SVGSVGElement>(null);
  const containerRef = useRef<HTMLDivElement>(null);

  const selected = tables.find((t) => t.id === selectedId);
  const isCreating = selectedId === NEW_TABLE_ID;
  const canDraw = !!selected || isCreating;

  useEffect(() => {
    workingRef.current = working;
  }, [working]);

  useEffect(() => {
    setWorking(selected ? selected.points.map((p) => ({ ...p })) : []);
    setHistory([]);
    setDrag(null);
    setNewTableName('');
    if (pendingAddRef.current) window.clearTimeout(pendingAddRef.current);
    pendingAddRef.current = null;
  }, [selectedId])

  useEffect(() => {
    return () => {
      if (pendingAddRef.current) window.clearTimeout(pendingAddRef.current);
      if (pulseTimerRef.current) window.clearTimeout(pulseTimerRef.current);
    };
  }, []);

  const saveMutation = useMutation({
    mutationFn: () => updateCanteenTable(selected!.id, selected!.name, working),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: canteenKey(canteen.id) }),
  });

  const createMutation = useMutation({
    mutationFn: () => createCanteenTable(canteen.id, newTableName.trim(), working),
    onSuccess: async (created) => {
      await queryClient.invalidateQueries({ queryKey: canteenKey(canteen.id) });
      setSelectedId(created.id)
    },
  });

  const deleteTableMutation = useMutation({
    mutationFn: (tableId: string) => deleteCanteenTable(tableId),
    onSuccess: async (_data, tableId) => {
      await queryClient.invalidateQueries({ queryKey: canteenKey(canteen.id) });
      setConfirmDeleteTableId(null);
      if (selectedId === tableId) setSelectedId(undefined);
    },
  });

  const imgW = frame?.width ?? 1280;
  const imgH = frame?.height ?? 720;

  const toImageCoords = (clientX: number, clientY: number) => {
    const rect = svgRef.current!.getBoundingClientRect();
    return {
      x: Math.round(((clientX - rect.left) / rect.width) * imgW),
      y: Math.round(((clientY - rect.top) / rect.height) * imgH),
    };
  };

  const commit = (next: Point[]) => {
    const prev = workingRef.current;
    setHistory((h) => [...h, prev]);
    setWorking(next);
  };

  const firePulse = (x: number, y: number, kind: 'add' | 'delete') => {
    pulseKeyRef.current += 1;
    const key = pulseKeyRef.current;
    setPulse({ x, y, kind, key });
    if (pulseTimerRef.current) window.clearTimeout(pulseTimerRef.current);
    pulseTimerRef.current = window.setTimeout(
      () => setPulse((p) => (p && p.key === key ? null : p)),
      550,
    );
  };

  const cancelPendingAdd = () => {
    if (pendingAddRef.current) window.clearTimeout(pendingAddRef.current);
    pendingAddRef.current = null;
  };

  const handleMove = (e: React.MouseEvent) => {
    const { x, y } = toImageCoords(e.clientX, e.clientY);
    const cont = containerRef.current!.getBoundingClientRect();
    setCursor({ imgX: x, imgY: y, px: e.clientX - cont.left, py: e.clientY - cont.top });
    if (!drag) return;
    movedRef.current = true;
    if (drag.mode === 'vertex') {
      setWorking((prev) => prev.map((p, i) => (i === drag.index ? { ...p, x, y } : p)));
    } else {
      const dx = x - drag.startX;
      const dy = y - drag.startY;
      setWorking(drag.base.map((p) => ({ ...p, x: p.x + dx, y: p.y + dy })));
    }
  };

  const endDrag = () => {
    const snapshot = dragStartRef.current;
    if (drag && movedRef.current && snapshot) {
      setHistory((h) => [...h, snapshot]);
    }
    dragStartRef.current = null;
    movedRef.current = false;
    setDrag(null);
  };

  const startVertexDrag = (index: number) => {
    cancelPendingAdd();
    dragStartRef.current = workingRef.current;
    movedRef.current = false;
    setDrag({ mode: 'vertex', index });
  };

  const startShapeDrag = (e: React.MouseEvent) => {
    cancelPendingAdd();
    const { x, y } = toImageCoords(e.clientX, e.clientY);
    dragStartRef.current = workingRef.current;
    movedRef.current = false;
    setDrag({ mode: 'shape', startX: x, startY: y, base: working.map((p) => ({ ...p })) });
  };

  const removeVertex = (index: number) => {
    cancelPendingAdd();
    const p = workingRef.current[index];
    commit(workingRef.current.filter((_, i) => i !== index));
    if (p) firePulse(p.x, p.y, 'delete');
    dragStartRef.current = null;
    movedRef.current = false;
    setDrag(null);
  };

  const handleCanvasClick = (e: React.MouseEvent) => {
    if (!canDraw) return;
    if (e.detail > 1) {
      cancelPendingAdd();
      return;
    }
    const { x, y } = toImageCoords(e.clientX, e.clientY);
    cancelPendingAdd();
    pendingAddRef.current = window.setTimeout(() => {
      commit([...workingRef.current, { x, y }]);
      firePulse(x, y, 'add');
      pendingAddRef.current = null;
    }, 250);
  };

  const undo = () => {
    if (history.length === 0) return;
    const prev = history[history.length - 1];
    setWorking(prev.map((p) => ({ ...p })));
    setHistory((h) => h.slice(0, -1));
  };

  const cancelEdits = () => {
    cancelPendingAdd();
    if (isCreating) {

      setSelectedId(undefined);
      return;
    }
    if (!selected) return;
    setWorking(selected.points.map((p) => ({ ...p })));
    setHistory([]);
  };

  const dirty = !!selected && JSON.stringify(working) !== JSON.stringify(selected.points);
  const canSave = !!selected && working.length >= 3;
  const canCreate = isCreating && working.length >= 3 && newTableName.trim().length > 0;

  const selectTable = async (nextId: string) => {
    if (nextId === selectedId || switching) return;
    setAutoSaveError(null);

    if (selected && dirty) {
      if (working.length >= 3) {
        setSwitching(true);
        try {
          await updateCanteenTable(selected.id, selected.name, working);
          await queryClient.invalidateQueries({ queryKey: canteenKey(canteen.id) });
          setSelectedId(nextId);
        } catch {
          setWorking(selected.points.map((p) => ({ ...p })));
          setHistory([]);
          setAutoSaveError(
            `Auto-save failed for "${selected.name}". Reverted to the last saved version; switch cancelled.`,
          );
        } finally {
          setSwitching(false);
        }
        return;
      }

      setAutoSaveError(`"${selected.name}" needs at least 3 points to save; unsaved edits were discarded.`);
    }
    setSelectedId(nextId);
  };

  const activeVertex = drag?.mode === 'vertex' ? drag.index : undefined;

  return (
    <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_260px]">
      <div className="space-y-3">
        <div className="flex flex-wrap items-center gap-2 min-h-[40px]">
          {isCreating ? (
            <>
              <input
                autoFocus
                value={newTableName}
                onChange={(e) => setNewTableName(e.target.value)}
                placeholder="New table name"
                maxLength={100}
                className="px-3 py-1.5 w-48 bg-slate-50 border border-slate-200 rounded-lg text-sm font-semibold text-slate-900 placeholder-slate-400 focus:outline-none focus:border-blue-500 focus:bg-white transition-all"
              />
              <span
                className={`text-xs font-medium ${working.length >= 3 ? 'text-slate-400' : 'text-amber-600'}`}
              >
                {working.length} point{working.length === 1 ? '' : 's'}
                {working.length < 3 ? ' (min 3)' : ''}
              </span>
            </>
          ) : selected ? (
            <>
              <span className="text-sm font-semibold text-slate-800">{selected.name}</span>
              <span
                className={`text-xs font-medium ${working.length >= 3 ? 'text-slate-400' : 'text-amber-600'}`}
              >
                {working.length} point{working.length === 1 ? '' : 's'}
                {working.length < 3 ? ' (min 3)' : ''}
              </span>
            </>
          ) : (
            <span className="inline-flex items-center gap-1.5 text-xs text-slate-400">
              <MousePointerClick size={14} /> Select a table to edit its detection zone.
            </span>
          )}

          <div className="ml-auto flex items-center gap-2">
            {isCreating && (
              <>
                <button
                  onClick={undo}
                  disabled={history.length === 0}
                  className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
                >
                  <Undo2 size={14} /> Undo
                </button>
                <button
                  onClick={cancelEdits}
                  disabled={createMutation.isPending}
                  className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
                >
                  <X size={14} /> Discard
                </button>
                <button
                  onClick={() => createMutation.mutate()}
                  disabled={!canCreate || createMutation.isPending}
                  className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 disabled:hover:bg-slate-900 transition-colors shadow-sm"
                >
                  {createMutation.isPending ? (
                    <Loader2 size={14} className="animate-spin" />
                  ) : (
                    <Plus size={14} />
                  )}
                  {createMutation.isPending ? 'Creating…' : 'Create table'}
                </button>
                <div className="h-4 w-px bg-slate-200" />
              </>
            )}
            {selected && (
              <>
                <button
                  onClick={undo}
                  disabled={history.length === 0}
                  className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
                >
                  <Undo2 size={14} /> Undo
                </button>
                <button
                  onClick={cancelEdits}
                  disabled={!dirty}
                  className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
                >
                  <X size={14} /> Cancel
                </button>
                <button
                  onClick={() => saveMutation.mutate()}
                  disabled={!canSave || !dirty || saveMutation.isPending}
                  className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 disabled:hover:bg-slate-900 transition-colors shadow-sm"
                >
                  {saveMutation.isSuccess && !dirty ? <Check size={14} /> : <Save size={14} />}
                  {saveMutation.isSuccess && !dirty ? 'Saved' : saveMutation.isPending ? 'Saving…' : 'Save'}
                </button>
                <div className="h-4 w-px bg-slate-200" />
              </>
            )}
            <button
              onClick={() => refetchFrame()}
              disabled={!camera || frameLoading}
              title={camera ? undefined : 'Bind a camera to this canteen first.'}
              className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-60 transition-colors"
            >
              {frameLoading ? <Loader2 size={14} className="animate-spin" /> : <Camera size={14} />}
              {frameLoading ? 'Loading…' : 'Load calibration frame'}
            </button>
          </div>
        </div>

        {autoSaveError && (
          <div className="rounded-xl bg-red-50 border border-red-200 px-3.5 py-2.5 text-xs font-medium text-red-700">
            {autoSaveError}
          </div>
        )}

        {isCreating && (
          <div className="rounded-xl bg-blue-50 border border-blue-200 px-3.5 py-2.5 text-xs font-medium text-blue-700">
            Name the table, then click the frame to draw at least 3 points around its detection
            zone.
          </div>
        )}

        {createMutation.isError && (
          <div className="rounded-xl bg-red-50 border border-red-200 px-3.5 py-2.5 text-xs font-medium text-red-700">
            Could not create the table. Please try again.
          </div>
        )}

        <div
          ref={containerRef}
          className="relative w-full overflow-hidden rounded-2xl border border-slate-200 bg-slate-900 select-none"
          style={{ aspectRatio: `${imgW} / ${imgH}` }}
        >
          {frame && (
            <img
              src={frame.image}
              alt="Canteen camera reference frame"
              className="absolute inset-0 h-full w-full object-cover"
              draggable={false}
            />
          )}

          <svg
            ref={svgRef}
            viewBox={`0 0 ${imgW} ${imgH}`}
            className="absolute inset-0 h-full w-full"
            style={{ cursor: drag ? 'grabbing' : canDraw ? 'crosshair' : 'default' }}
            onMouseMove={handleMove}
            onMouseUp={endDrag}
            onMouseLeave={() => {
              setCursor(null);
              endDrag();
            }}
          >
            <rect x={0} y={0} width={imgW} height={imgH} fill="transparent" onClick={handleCanvasClick} />

            {tables
              .filter((t) => t.id !== selectedId && t.points.length >= 2)
              .map((t) => {
                const cx = t.points.reduce((sum, p) => sum + p.x, 0) / t.points.length;
                const cy = t.points.reduce((sum, p) => sum + p.y, 0) / t.points.length;

                return (
                  <g key={t.id}>
                    <polygon
                      points={toPointsAttr(t.points)}
                      fill="rgba(230, 144, 16, 0.25)"
                      stroke="rgba(230, 144, 16, 0.8)"
                      strokeWidth={2}
                      style={{ pointerEvents: 'none' }}
                    />
                    <text
                      x={cx}
                      y={cy}
                      fill="rgba(255, 255, 255, 1)"
                      fontSize="16"
                      fontWeight="semibold"
                      textAnchor="middle"
                      dominantBaseline="middle"
                      style={{ pointerEvents: 'none' }}
                    >
                      {t.name}
                    </text>
                  </g>
                );
              })}

            {canDraw && (
              <EditablePolygon
                points={working}
                status={selected?.status ?? 'unknown'}
                activeIndex={activeVertex}
                onShapeDown={startShapeDrag}
                onVertexDown={startVertexDrag}
                onVertexRemove={removeVertex}
              />
            )}

            {pulse && (
              <circle
                key={pulse.key}
                className="point-ping"
                cx={pulse.x}
                cy={pulse.y}
                r={14}
                fill="none"
                stroke={pulse.kind === 'add' ? '#2c6e6a' : '#7f0303'}
                strokeWidth={4}
              />
            )}
          </svg>

          {cursor && canDraw && (
            <div
              className="pointer-events-none absolute z-10 rounded-md bg-slate-900/85 px-2 py-1 text-[11px] font-semibold text-white tabular-nums"
              style={{ left: cursor.px + 12, top: cursor.py + 12 }}
            >
              X: {cursor.imgX}, Y: {cursor.imgY}
            </div>
          )}
        </div>

        <p className="text-xs text-slate-400">
          Click the frame to add a vertex, drag a handle to adjust, double-click a handle to delete
          it, or drag inside the shape to move all points together. Coordinates are camera-frame
          pixels ({imgW}×{imgH}).
        </p>
      </div>

      <aside className="rounded-2xl border border-slate-200 p-3 h-fit">
        <div className="flex items-center justify-between px-1">
          <p className="section-label !mb-0">Tables ({tables.length})</p>
          <button
            onClick={() => selectTable(NEW_TABLE_ID)}
            disabled={switching || isCreating}
            className="inline-flex items-center gap-1 px-2 py-1 rounded-lg text-xs font-semibold text-slate-600 hover:bg-slate-100 hover:text-slate-900 disabled:opacity-40 transition-colors"
          >
            <Plus size={13} /> Add
          </button>
        </div>

        {tables.length === 0 && !isCreating && (
          <p className="px-1 py-2 text-xs text-slate-400">
            No tables yet. Use <span className="font-semibold">Add</span> to draw a detection zone
            for the first one.
          </p>
        )}

        <div className="space-y-1 mt-1">
          {isCreating && (
            <div className="w-full flex items-center gap-2.5 px-3 py-2.5 rounded-xl bg-blue-50 border border-blue-200 text-blue-700">
              <span className="h-2.5 w-2.5 rounded-full shrink-0 bg-blue-400" />
              <span className="flex-1 text-sm font-semibold truncate">
                {newTableName.trim() || 'New table'}
              </span>
              <span className="text-xs tabular-nums text-blue-500">{working.length} pts</span>
            </div>
          )}
          {tables.map((t) => {
            const info = statusInfo[t.status];
            const active = t.id === selectedId;
            const confirming = confirmDeleteTableId === t.id;
            return (
              <div
                key={t.id}
                className={`group flex items-center rounded-xl transition-colors ${active ? 'bg-slate-900 text-white' : 'hover:bg-slate-50 text-slate-700'
                  }`}
              >
                <button
                  onClick={() => selectTable(t.id)}
                  disabled={switching}
                  className="flex-1 min-w-0 flex items-center gap-2.5 pl-3 py-2.5 text-left disabled:opacity-60"
                >
                  <span className={`h-2.5 w-2.5 rounded-full shrink-0 ${info.dot}`} />
                  <span className="flex-1 text-sm font-semibold truncate">{t.name}</span>
                  <span
                    className={`text-xs tabular-nums ${active ? 'text-slate-300' : 'text-slate-400'}`}
                  >
                    {(active ? working.length : t.points.length)} pts
                  </span>
                </button>
                {confirming ? (
                  <span className="flex items-center gap-1 pr-2 pl-2">
                    <button
                      onClick={() => deleteTableMutation.mutate(t.id)}
                      disabled={deleteTableMutation.isPending}
                      title={`Delete ${t.name}`}
                      className="px-2 py-1 rounded-lg bg-red-600 hover:bg-red-700 text-white text-[11px] font-semibold disabled:opacity-50 transition-colors"
                    >
                      {deleteTableMutation.isPending ? '…' : 'Delete'}
                    </button>
                    <button
                      onClick={() => setConfirmDeleteTableId(null)}
                      className={`px-1.5 py-1 rounded-lg text-[11px] font-semibold transition-colors ${active ? 'text-slate-300 hover:text-white' : 'text-slate-500 hover:text-slate-800'
                        }`}
                    >
                      No
                    </button>
                  </span>
                ) : (
                  <button
                    onClick={() => setConfirmDeleteTableId(t.id)}
                    title={`Delete ${t.name}`}
                    aria-label={`Delete ${t.name}`}
                    className={`mr-2 ml-1 p-1.5 rounded-lg opacity-0 group-hover:opacity-100 focus:opacity-100 transition-all ${active ? 'text-slate-300 hover:text-white hover:bg-white/10' : 'text-slate-400 hover:text-red-600 hover:bg-red-50'
                      }`}
                  >
                    <Trash2 size={14} />
                  </button>
                )}
              </div>
            );
          })}
        </div>
        {switching && <p className="mt-2 px-1 text-xs text-slate-400">Saving before switching…</p>}
      </aside>
    </div>
  );
}

function EditablePolygon({
  points,
  status,
  activeIndex,
  onShapeDown,
  onVertexDown,
  onVertexRemove,
}: {
  points: Point[];
  status: CanteenTable['status'];
  activeIndex?: number;
  onShapeDown: (e: React.MouseEvent) => void;
  onVertexDown: (i: number) => void;
  onVertexRemove: (i: number) => void;
}) {
  const info = statusInfo[status];
  return (
    <g>
      {points.length >= 2 && (
        <polygon
          points={toPointsAttr(points)}
          fill={`${info.fill}33`}
          stroke={info.fill}
          strokeWidth={3}
          strokeLinejoin="round"
          style={{ cursor: 'move', pointerEvents: 'all' }}
          onMouseDown={onShapeDown}
        />
      )}
      {points.map((p, i) => {
        const active = i === activeIndex;
        return (
          <g key={i}>
            <circle
              cx={p.x}
              cy={p.y}
              r={18}
              fill="transparent"
              style={{ cursor: 'grab', pointerEvents: 'all' }}
              onMouseDown={(e) => {
                e.stopPropagation();
                onVertexDown(i);
              }}
              onDoubleClick={(e) => {
                e.stopPropagation();
                onVertexRemove(i);
              }}
            />
            <circle
              cx={p.x}
              cy={p.y}
              r={active ? 12 : 9}
              fill={active ? info.fill : '#ffffff'}
              stroke={active ? '#ffffff' : info.fill}
              strokeWidth={active ? 4 : 3}
              style={{ pointerEvents: 'none', transition: 'r 0.1s' }}
            />
          </g>
        );
      })}
    </g>
  );
}

function SaveButton({
  dirty,
  pending,
  saved,
  onClick,
}: {
  dirty: boolean;
  pending: boolean;
  saved: boolean;
  onClick: () => void;
}) {
  return (
    <button
      onClick={onClick}
      disabled={!dirty || pending}
      className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 disabled:hover:bg-slate-900 transition-colors shadow-sm shrink-0"
    >
      {saved ? <Check size={14} /> : <Save size={14} />}
      {saved ? 'Saved' : pending ? 'Saving…' : 'Save'}
    </button>
  );
}
