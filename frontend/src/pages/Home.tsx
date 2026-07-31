import { useMemo, useState } from "react";
import { useParams, useNavigate, Link } from "react-router-dom";
import { useQueryClient } from "@tanstack/react-query";
import { Clock3, LayoutDashboard, LogIn, LogOut } from "lucide-react";
import { useCanteen, useCanteens } from "../hooks/useCanteen";
import { useSignalR } from "../hooks/useSignalR";
import { useAuth } from "../context/AuthContext";
import { ErrorState } from "../components/ErrorState";
import { Legend } from "../components/Legend";
import { LoadingSkeleton } from "../components/LoadingSkeleton";
import { OccupancySummary } from "../components/OccupancySummary";
import { TableTooltip } from "../components/TableTooltip";
import { PlacementCanvas } from "../components/layout/PlacementCanvas";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../components/ui/select";
import { occupancy } from "../utils/status";
import type { CanteenTable } from "../types/canteen";

export function Home() {
  const { id: paramId } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { isAuthenticated, logout } = useAuth();
  const queryClient = useQueryClient();

  const {
    data: canteensList,
    isPending: isListPending,
    isError: isListError,
  } = useCanteens();

  const id =
    paramId ||
    (canteensList && canteensList.length > 0 ? canteensList[0].id : "");

  const {
    data,
    isPending: isDetailPending,
    isError: isDetailError,
    refetch,
  } = useCanteen(id);
  const connection = useSignalR(id, queryClient);

  const [selected, setSelected] = useState<CanteenTable>();

  const summary = useMemo(() => occupancy(data?.canteenTables ?? []), [data]);

  const hasNoCanteens = !isListPending && !isListError && (canteensList?.length ?? 0) === 0;

  if (isListPending || (id && (isDetailPending || !data))) return <LoadingSkeleton />;
  if (isListError || (id && isDetailError)) {
    return (
      <ErrorState
        retry={() => {
          if (!id) window.location.reload();
          else refetch();
        }}
      />
    );
  }
  if (hasNoCanteens) return <NoCanteens isAuthenticated={isAuthenticated} />;
  if (!data) return null;

  const selectedLive =
    selected && data.canteenTables.find((t) => t.id === selected.id);

  return (
    <main className="min-h-screen bg-[#efe8df] p-4 sm:p-6 lg:p-8 font-sans">
      <div className="mx-auto max-w-7xl space-y-6">
        <header className="flex items-center justify-between">
          <Link to="/" className="flex items-center gap-3 group">
            <div>
              <h1 className="text-xl font-bold tracking-tight text-slate-900">
                LunchSpot
              </h1>
              <p className="text-xs text-slate-500">
                Live canteen tables availability
              </p>
            </div>
          </Link>

          <div className="flex items-center gap-3">
            {isAuthenticated ? (
              <div className="flex items-center gap-2">
                <Link
                  to="/dashboard"
                  className="inline-flex items-center gap-1.5 px-3 py-2 rounded-xl bg-slate-900 text-white text-xs font-semibold hover:bg-blue-600 transition-all shadow-sm"
                >
                  <LayoutDashboard size={14} />
                  <span>Admin Dashboard</span>
                </Link>
                <button
                  onClick={() => {
                    logout();
                    navigate("/login");
                  }}
                  className="p-2 rounded-xl text-slate-500 hover:text-red-600 hover:bg-red-50 transition-colors cursor-pointer"
                  title="Sign out"
                >
                  <LogOut size={16} />
                </button>
              </div>
            ) : (
              <Link
                to="/login"
                className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl bg-white border border-slate-200 text-xs font-semibold text-slate-700 hover:bg-slate-50 transition-colors shadow-sm"
              >
                <LogIn size={14} />
                <span>Admin Login</span>
              </Link>
            )}
          </div>
        </header>

        <section className="dashboard-card p-5 sm:p-6 space-y-5">
          <div className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
            <div className="flex items-center gap-3">
              <span className="section-label mb-0!">Canteen</span>
              <div className="min-w-[200px]">
                <Select
                  value={id}
                  onValueChange={(value) => navigate(`/canteen/${value}`)}
                >
                  <SelectTrigger
                    aria-label="Select canteen"
                    className="w-full font-semibold text-slate-800 bg-white border border-slate-200"
                  >
                    <SelectValue placeholder="Select canteen">
                      {canteensList?.find((c) => c.id === id)?.name ||
                        "Select canteen"}
                    </SelectValue>
                  </SelectTrigger>
                  <SelectContent>
                    {canteensList?.map((canteen) => (
                      <SelectItem key={canteen.id} value={canteen.id}>
                        {canteen.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
            </div>

            <div className="flex items-center gap-3">
              <p className="mt-0.5 text-xs text-slate-500">
                Select a table to inspect its status
              </p>
              <span className="shrink-0 rounded-full bg-slate-100 px-3 py-1.5 text-xs font-medium text-slate-600">
                {summary.available} of {summary.total} tables free
              </span>
            </div>
          </div>

          <div className="relative">
            {selectedLive && (
              <TableTooltip
                table={selectedLive}
                onClose={() => setSelected(undefined)}
              />
            )}
            {data.canteenTables.length === 0 ? (
              <div className="grid h-[420px] w-full place-items-center rounded-2xl border border-dashed border-slate-200 bg-slate-50 p-6 text-center sm:h-[520px]">
                <div>
                  <p className="text-sm font-semibold text-slate-500">
                    No tables set up for {data.name} yet
                  </p>
                  <p className="mt-1 text-xs text-slate-400">
                    Tables appear here once an admin adds and places them.
                  </p>
                </div>
              </div>
            ) : (
              <PlacementCanvas
                tables={data.canteenTables}
                selectedId={selected?.id}
                onSelect={setSelected}
              />
            )}
          </div>

          <div className="flex justify-center gap-6">
            <Legend />
          </div>
        </section>
      </div>
    </main>
  );
}

function NoCanteens({ isAuthenticated }: { isAuthenticated: boolean }) {
  return (
    <main className="min-h-screen bg-[#efe8df] p-4 sm:p-6 lg:p-8 font-sans grid place-items-center">
      <div className="dashboard-card max-w-md w-full p-8 text-center space-y-4">
        <div className="mx-auto grid h-12 w-12 place-items-center rounded-2xl bg-slate-100 text-slate-400">
          <LayoutDashboard size={22} />
        </div>
        <div>
          <h1 className="text-lg font-bold tracking-tight text-slate-900">No canteens yet</h1>
          <p className="mt-1 text-sm text-slate-500">
            There are no canteens to display. An admin needs to create one before live
            availability shows up here.
          </p>
        </div>
        <Link
          to={isAuthenticated ? '/dashboard' : '/login'}
          className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-xl bg-slate-900 hover:bg-blue-600 text-white text-xs font-semibold transition-colors shadow-sm"
        >
          {isAuthenticated ? (
            <>
              <LayoutDashboard size={14} /> Go to Admin Dashboard
            </>
          ) : (
            <>
              <LogIn size={14} /> Admin Login
            </>
          )}
        </Link>
      </div>
    </main>
  );
}
