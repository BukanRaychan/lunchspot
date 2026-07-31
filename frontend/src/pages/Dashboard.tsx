import { useEffect, useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { LogOut, Eye, LayoutGrid, PencilRuler, Plus, Building2, Loader2, Trash2, SlidersHorizontal } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import { useCanteens, canteensListKey } from '../hooks/useCanteen';
import { createCanteen, deleteCanteen } from '../services/api';
import { CanteenDataSection } from '../components/admin/CanteenDataSection';
import { LayoutEditorSection } from '../components/admin/LayoutEditorSection';
import { SettingsSection } from '../components/admin/SettingsSection';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '../components/ui/select';

type Tab = 'data' | 'layout' | 'settings';

const TAB_META: Record<Tab, { title: string; description: string }> = {
  data: {
    title: 'Canteen data',
    description: 'Edit the canteen name and each table’s name and detection points.',
  },
  layout: {
    title: 'Interface layout editor',
    description: 'Drag to place tables, rotate individual tables or the whole canvas in 90° steps.',
  },
  settings: {
    title: 'Detection settings',
    description: 'Global occupancy and YOLO detection settings, applied across all canteens.',
  },
};

export function Dashboard() {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const { data: canteens, isLoading } = useCanteens();

  const queryClient = useQueryClient();
  const [canteenId, setCanteenId] = useState('');
  const [tab, setTab] = useState<Tab>('data');
  const [creating, setCreating] = useState(false);
  const [confirmDelete, setConfirmDelete] = useState(false);

  const deleteMutation = useMutation({
    mutationFn: () => deleteCanteen(canteenId),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: canteensListKey });
      setConfirmDelete(false);
      setCanteenId('');
    },
  });

  useEffect(() => {
    if (!canteenId && canteens && canteens.length > 0) setCanteenId(canteens[0].id);
  }, [canteens, canteenId]);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const hasNoCanteens = !isLoading && (canteens?.length ?? 0) === 0;
  const canteenScoped = tab !== 'settings';

  return (
    <main className="h-[100dvh] bg-[#efe8df] p-3 sm:p-4 font-sans flex gap-3 sm:gap-4 overflow-hidden">
      <aside className="dashboard-card w-16 sm:w-56 lg:w-60 shrink-0 flex flex-col p-3 sm:p-4">
        <Link to="/" className="flex items-center gap-3 group px-1">
          <div className="hidden sm:block">
            <h1 className="text-lg font-bold tracking-tight text-slate-900 leading-tight">LunchSpot</h1>
            <p className="text-xs text-slate-500">Admin dashboard</p>
          </div>
        </Link>

        <nav className="mt-6 space-y-1 overflow-y-auto">
          <NavItem active={tab === 'data'} onClick={() => setTab('data')} icon={<LayoutGrid size={18} />}>
            Canteen data
          </NavItem>
          <NavItem active={tab === 'layout'} onClick={() => setTab('layout')} icon={<PencilRuler size={18} />}>
            Layout editor
          </NavItem>
          <NavItem active={tab === 'settings'} onClick={() => setTab('settings')} icon={<SlidersHorizontal size={18} />}>
            Settings
          </NavItem>
        </nav>

        <div className="mt-auto space-y-1 pt-4 border-t border-slate-100">
          <div className="flex items-center gap-2.5 px-1 pb-1">
            <div className="h-8 w-8 shrink-0 rounded-full bg-slate-100 border border-slate-200 grid place-items-center text-xs font-bold text-slate-800">
              {user?.name ? user.name.charAt(0).toUpperCase() : 'U'}
            </div>
            <span className="hidden sm:block text-xs font-semibold text-slate-800 truncate">
              {user?.name || 'Admin'}
            </span>
          </div>
          <Link
            to="/"
            className="w-full inline-flex items-center gap-2.5 px-3 py-2 rounded-xl text-sm font-semibold text-slate-600 hover:bg-slate-100 transition-colors"
          >
            <Eye size={18} className="shrink-0" />
            <span className="hidden sm:block">Public view</span>
          </Link>
          <button
            onClick={handleLogout}
            className="w-full inline-flex items-center gap-2.5 px-3 py-2 rounded-xl text-sm font-semibold text-slate-500 hover:text-red-600 hover:bg-red-50 transition-colors"
          >
            <LogOut size={18} className="shrink-0" />
            <span className="hidden sm:block">Sign out</span>
          </button>
        </div>
      </aside>

      <section className="flex-1 min-w-0 flex flex-col gap-3 sm:gap-4 overflow-hidden">
        {canteenScoped && (
          <div className="dashboard-card p-3 flex flex-wrap items-center gap-3 shrink-0">
            <span className="section-label !mb-0">Canteen</span>
            <Select value={canteenId} onValueChange={(v) => v && setCanteenId(v)} disabled={hasNoCanteens}>
              <SelectTrigger
                aria-label="Select canteen"
                className="min-w-[200px] font-semibold text-slate-800 bg-white border border-slate-200"
              >
                <SelectValue
                  placeholder={isLoading ? 'Loading…' : hasNoCanteens ? 'No canteens' : 'Select canteen'}
                >
                  {canteens?.find((c) => c.id === canteenId)?.name}
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                {canteens?.map((c) => (
                  <SelectItem key={c.id} value={c.id}>
                    {c.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
            <button
              onClick={() => setCreating(true)}
              className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 hover:text-slate-900 transition-colors"
            >
              <Plus size={14} /> New canteen
            </button>
            {canteenId && !confirmDelete && (
              <button
                onClick={() => setConfirmDelete(true)}
                title="Delete this canteen"
                aria-label="Delete this canteen"
                className="inline-flex items-center gap-1.5 px-2.5 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-400 hover:text-red-600 hover:border-red-200 hover:bg-red-50 transition-colors"
              >
                <Trash2 size={14} />
              </button>
            )}
          </div>
        )}

        {canteenScoped && creating && (
          <CreateCanteenCard
            onCancel={() => setCreating(false)}
            onCreated={(id) => {
              setCanteenId(id);
              setCreating(false);
            }}
          />
        )}

        {canteenScoped && confirmDelete && (
          <div className="dashboard-card p-4 border border-red-200 bg-red-50/60 shrink-0">
            <p className="text-sm font-semibold text-red-800">
              Delete “{canteens?.find((c) => c.id === canteenId)?.name}”?
            </p>
            <p className="mt-1 text-xs text-red-700">
              This also deletes all of its tables, their detection points, and its bound camera
              (including its detection settings). This can't be undone.
            </p>
            {deleteMutation.isError && (
              <p className="mt-2 text-xs font-semibold text-red-700">
                Could not delete the canteen. Please try again.
              </p>
            )}
            <div className="mt-3 flex items-center gap-2">
              <button
                onClick={() => setConfirmDelete(false)}
                disabled={deleteMutation.isPending}
                className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
              >
                Cancel
              </button>
              <button
                onClick={() => deleteMutation.mutate()}
                disabled={deleteMutation.isPending}
                className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-red-600 hover:bg-red-700 text-white text-xs font-semibold disabled:opacity-40 transition-colors shadow-sm"
              >
                {deleteMutation.isPending ? <Loader2 size={14} className="animate-spin" /> : <Trash2 size={14} />}
                {deleteMutation.isPending ? 'Deleting…' : 'Delete canteen'}
              </button>
            </div>
          </div>
        )}

        <div className="dashboard-card flex-1 min-h-0 flex flex-col overflow-y-auto">
          <div className="shrink-0 border-b border-slate-100 p-5 sm:p-6 pb-4">
            <h2 className="text-lg font-bold text-slate-900">{TAB_META[tab].title}</h2>
            <p className="text-xs text-slate-500 mt-0.5">{TAB_META[tab].description}</p>
          </div>

          <div className="flex-1 min-h-0  p-5 sm:p-6">
            {tab === 'settings' ? (
              <SettingsSection />
            ) : isLoading ? (
              <div className="h-[320px] rounded-2xl bg-slate-100 animate-pulse" />
            ) : hasNoCanteens ? (
              <div className="py-12 text-center">
                <div className="mx-auto grid h-12 w-12 place-items-center rounded-2xl bg-slate-100 text-slate-400">
                  <Building2 size={22} />
                </div>
                <p className="mt-3 text-sm font-semibold text-slate-700">No canteens yet</p>
                <p className="mt-1 text-xs text-slate-400">
                  Create your first canteen to start adding tables and binding a camera.
                </p>
                {!creating && (
                  <button
                    onClick={() => setCreating(true)}
                    className="mt-4 inline-flex items-center gap-1.5 px-4 py-2.5 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold transition-colors shadow-sm"
                  >
                    <Plus size={14} /> Create canteen
                  </button>
                )}
              </div>
            ) : !canteenId ? (
              <p className="text-sm text-slate-400 py-8 text-center">Select a canteen to begin.</p>
            ) : tab === 'data' ? (
              <CanteenDataSection canteenId={canteenId} />
            ) : (
              <LayoutEditorSection canteenId={canteenId} />
            )}
          </div>
        </div>
      </section>
    </main>
  );
}

function CreateCanteenCard({
  onCancel,
  onCreated,
}: {
  onCancel: () => void;
  onCreated: (id: string) => void;
}) {
  const queryClient = useQueryClient();
  const [name, setName] = useState('');

  const mutation = useMutation({
    mutationFn: () => createCanteen(name.trim()),
    onSuccess: async (created) => {
      await queryClient.invalidateQueries({ queryKey: canteensListKey });
      onCreated(created.id);
    },
  });

  const canSubmit = name.trim().length > 0 && !mutation.isPending;

  return (
    <div className="dashboard-card p-4 shrink-0">
      <label htmlFor="new-canteen-name" className="section-label">
        New canteen name
      </label>
      <form
        className="flex items-center gap-2"
        onSubmit={(e) => {
          e.preventDefault();
          if (canSubmit) mutation.mutate();
        }}
      >
        <input
          id="new-canteen-name"
          autoFocus
          value={name}
          onChange={(e) => setName(e.target.value)}
          placeholder="e.g. Ridgeline Hall"
          maxLength={100}
          className="flex-1 px-3.5 py-2.5 bg-slate-50 border border-slate-200 rounded-xl text-sm font-semibold text-slate-900 placeholder-slate-400 focus:outline-none focus:border-blue-500 focus:bg-white transition-all"
        />
        <button
          type="button"
          onClick={onCancel}
          disabled={mutation.isPending}
          className="inline-flex items-center gap-1.5 px-3 py-2.5 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-600 hover:bg-slate-50 disabled:opacity-40 transition-colors"
        >
          Cancel
        </button>
        <button
          type="submit"
          disabled={!canSubmit}
          className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold disabled:opacity-40 disabled:hover:bg-slate-900 transition-colors shadow-sm shrink-0"
        >
          {mutation.isPending ? <Loader2 size={14} className="animate-spin" /> : <Plus size={14} />}
          {mutation.isPending ? 'Creating…' : 'Create'}
        </button>
      </form>
      {mutation.isError && (
        <p className="mt-2 text-xs font-medium text-red-600">
          Could not create the canteen. Please try again.
        </p>
      )}
    </div>
  );
}

function NavItem({
  active,
  onClick,
  icon,
  children,
}: {
  active: boolean;
  onClick: () => void;
  icon: React.ReactNode;
  children: React.ReactNode;
}) {
  return (
    <button
      onClick={onClick}
      title={typeof children === 'string' ? children : undefined}
      className={`w-full inline-flex items-center gap-2.5 px-2 sm:px-3 py-2.5 rounded-xl text-sm font-semibold transition-colors justify-center sm:justify-start ${
        active ? 'bg-slate-900 text-white shadow-sm' : 'text-slate-600 hover:bg-slate-100'
      }`}
    >
      <span className="shrink-0">{icon}</span>
      <span className="hidden sm:block">{children}</span>
    </button>
  );
}
