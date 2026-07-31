import { useEffect, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Check, Save, Undo2, Timer, ScanEye } from 'lucide-react';
import {
  getOccupancySetting,
  getYoloSetting,
  updateOccupancySetting,
  updateYoloSetting,
} from '../../services/api';
import type { OccupancySetting, YoloSetting } from '../../types/settings';

export const occupancySettingKey = ['occupancy-setting'] as const;
export const yoloSettingKey = ['yolo-setting'] as const;

export function SettingsSection() {
  return (
    <div className="space-y-5">
      <OccupancyPanel />
      <YoloPanel />
    </div>
  );
}

function OccupancyPanel() {
  const queryClient = useQueryClient();
  const { data, isPending } = useQuery({
    queryKey: occupancySettingKey,
    queryFn: getOccupancySetting,
    staleTime: Infinity,
  });

  const [form, setForm] = useState<OccupancySetting | null>(null);
  useEffect(() => {
    if (data) setForm(data);
  }, [data]);

  const mutation = useMutation({
    mutationFn: () => updateOccupancySetting(form!),
    onSuccess: (saved) => queryClient.setQueryData(occupancySettingKey, saved),
  });

  if (isPending || !form) {
    return <div className="h-56 rounded-2xl bg-slate-100 animate-pulse" />;
  }

  const dirty = JSON.stringify(form) !== JSON.stringify(data);
  const set = <K extends keyof OccupancySetting>(key: K, value: number) =>
    setForm((f) => (f ? { ...f, [key]: value } : f));

  const overlapValid = form.minimumOverlapThreshold > 0 && form.minimumOverlapThreshold < 1;
  const cacheValid = form.cacheDurationSeconds > 0;
  const thresholdsValid = [form.personEnterThresholdSeconds, form.personExitThresholdSeconds].every(
    (v) => v >= 0,
  );
  const valid = overlapValid && cacheValid && thresholdsValid;

  return (
    <PanelShell
      icon={<Timer size={16} />}
      title="Occupancy detection"
      description="How long presence must persist before a table flips state, and how detections overlap."
    >
      <div className="grid gap-4 sm:grid-cols-2">
        <NumberField
          label="Person enter threshold"
          hint="Seconds a person must stay before a table counts as occupied."
          value={form.personEnterThresholdSeconds}
          onChange={(v) => set('personEnterThresholdSeconds', v)}
          min={0}
          step={0.5}
          unit="s"
        />
        <NumberField
          label="Person exit threshold"
          hint="Seconds a person must be gone before the table frees up."
          value={form.personExitThresholdSeconds}
          onChange={(v) => set('personExitThresholdSeconds', v)}
          min={0}
          step={0.5}
          unit="s"
        />
        <NumberField
          label="Minimum overlap"
          hint="Fraction of overlap (0–1, exclusive) needed to associate a person with a table."
          value={form.minimumOverlapThreshold}
          onChange={(v) => set('minimumOverlapThreshold', v)}
          min={0}
          max={1}
          step={0.01}
          invalid={!overlapValid}
        />
        <NumberField
          label="Cache duration"
          hint="How long detection results are cached."
          value={form.cacheDurationSeconds}
          onChange={(v) => set('cacheDurationSeconds', v)}
          min={1}
          step={1}
          unit="s"
          invalid={!cacheValid}
        />
      </div>

      {!valid && (
        <p className="mt-3 text-xs font-medium text-amber-600">
          Overlap must be between 0 and 1 (exclusive), cache duration greater than 0, and thresholds
          cannot be negative.
        </p>
      )}

      <SaveRow
        dirty={dirty && valid}
        pending={mutation.isPending}
        saved={mutation.isSuccess && !dirty}
        error={mutation.isError}
        onReset={() => setForm(data ?? null)}
        onSave={() => mutation.mutate()}
      />
    </PanelShell>
  );
}

function YoloPanel() {
  const queryClient = useQueryClient();
  const { data, isPending } = useQuery({
    queryKey: yoloSettingKey,
    queryFn: getYoloSetting,
    staleTime: Infinity,
  });

  const [form, setForm] = useState<YoloSetting | null>(null);
  useEffect(() => {
    if (data) setForm(data);
  }, [data]);

  const mutation = useMutation({
    mutationFn: () => updateYoloSetting(form!),
    onSuccess: (saved) => queryClient.setQueryData(yoloSettingKey, saved),
  });

  if (isPending || !form) {
    return <div className="h-44 rounded-2xl bg-slate-100 animate-pulse" />;
  }

  const dirty = JSON.stringify(form) !== JSON.stringify(data);
  const inRange = (v: number) => v > 0 && v < 1;
  const valid = inRange(form.confidenceThreshold) && inRange(form.iouThreshold);
  const set = <K extends keyof YoloSetting>(key: K, value: number) =>
    setForm((f) => (f ? { ...f, [key]: value } : f));

  return (
    <PanelShell
      icon={<ScanEye size={16} />}
      title="YOLO detection model"
      description="Detector sensitivity. Both values must be between 0 and 1 (exclusive)."
    >
      <div className="grid gap-4 sm:grid-cols-2">
        <NumberField
          label="Confidence threshold"
          hint="Minimum score to accept a detection. Higher = fewer, surer detections."
          value={form.confidenceThreshold}
          onChange={(v) => set('confidenceThreshold', v)}
          min={0}
          max={1}
          step={0.01}
          invalid={!inRange(form.confidenceThreshold)}
        />
        <NumberField
          label="IoU threshold"
          hint="Overlap cutoff for merging duplicate boxes."
          value={form.iouThreshold}
          onChange={(v) => set('iouThreshold', v)}
          min={0}
          max={1}
          step={0.01}
          invalid={!inRange(form.iouThreshold)}
        />
      </div>

      {!valid && (
        <p className="mt-3 text-xs font-medium text-amber-600">
          Both thresholds must be greater than 0 and less than 1.
        </p>
      )}

      <SaveRow
        dirty={dirty && valid}
        pending={mutation.isPending}
        saved={mutation.isSuccess && !dirty}
        error={mutation.isError}
        onReset={() => setForm(data ?? null)}
        onSave={() => mutation.mutate()}
      />
    </PanelShell>
  );
}

function PanelShell({
  icon,
  title,
  description,
  badge,
  children,
}: {
  icon: React.ReactNode;
  title: string;
  description: string;
  badge?: string;
  children: React.ReactNode;
}) {
  return (
    <div className="rounded-2xl border border-slate-200 p-5">
      <div className="mb-4 flex items-start gap-3">
        <div className="h-9 w-9 shrink-0 rounded-xl bg-slate-100 text-slate-600 grid place-items-center">
          {icon}
        </div>
        <div className="flex-1">
          <div className="flex items-center gap-2">
            <h3 className="text-sm font-bold text-slate-900">{title}</h3>
            {badge && (
              <span className="rounded-full bg-amber-50 border border-amber-200 px-2 py-0.5 text-[10px] font-semibold text-amber-700">
                {badge}
              </span>
            )}
          </div>
          <p className="mt-0.5 text-xs text-slate-500">{description}</p>
        </div>
      </div>
      {children}
    </div>
  );
}

function NumberField({
  label,
  hint,
  value,
  onChange,
  min,
  max,
  step,
  unit,
  invalid,
}: {
  label: string;
  hint: string;
  value: number;
  onChange: (v: number) => void;
  min?: number;
  max?: number;
  step?: number;
  unit?: string;
  invalid?: boolean;
}) {
  return (
    <div className="flex flex-col gap-1">
      <label className="text-xs font-semibold text-slate-700">{label}</label>
      <div className="relative">
        <input
          type="number"
          value={value}
          min={min}
          max={max}
          step={step}
          onChange={(e) => onChange(Number(e.target.value))}
          className={`w-full px-3 py-2 pr-8 rounded-lg border bg-white text-sm font-medium text-slate-800 tabular-nums focus:outline-none transition-colors ${
            invalid ? 'border-red-300 focus:border-red-500' : 'border-slate-200 focus:border-blue-500'
          }`}
        />
        {unit && (
          <span className="pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-xs text-slate-400">
            {unit}
          </span>
        )}
      </div>
      <p className="text-[11px] leading-snug text-slate-400">{hint}</p>
    </div>
  );
}

function SaveRow({
  dirty,
  pending,
  saved,
  error,
  onReset,
  onSave,
}: {
  dirty: boolean;
  pending: boolean;
  saved: boolean;
  error: boolean;
  onReset: () => void;
  onSave: () => void;
}) {
  return (
    <div className="mt-4 flex items-center gap-2">
      <button
        onClick={onSave}
        disabled={!dirty || pending}
        className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 disabled:hover:bg-slate-900 transition-colors shadow-sm"
      >
        {saved ? <Check size={14} /> : <Save size={14} />}
        {saved ? 'Saved' : pending ? 'Saving…' : 'Save'}
      </button>
      <button
        onClick={onReset}
        disabled={!dirty || pending}
        className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
      >
        <Undo2 size={14} /> Reset
      </button>
      {error && <span className="text-xs font-medium text-red-600">Could not save. Please try again.</span>}
    </div>
  );
}
