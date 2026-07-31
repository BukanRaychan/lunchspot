import { useCallback, useEffect, useRef, useState } from 'react';
import type { QueryClient } from '@tanstack/react-query';
import type { HubConnection } from '@microsoft/signalr';
import { canteenKey } from './useCanteen';
import {
  createDetectionConnection,
  DETECTION_EVENT,
  HubConnectionState,
  JOIN_CANTEEN_GROUP,
  LEAVE_CANTEEN_GROUP,
} from '../services/signalr';
import { statusFromDetection } from '../utils/status';
import type { Canteen, DetectionResult, TableStatusName } from '../types/canteen';

export type ConnectionStatus = 'live' | 'reconnecting' | 'disconnected';

const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true';

function applyStatus(
  queryClient: QueryClient,
  canteenId: string,
  tableId: string,
  status: TableStatusName,
) {
  queryClient.setQueryData<Canteen>(canteenKey(canteenId), (old) =>
    old
      ? {
          ...old,
          updatedAt: new Date().toISOString(),
          canteenTables: old.canteenTables.map((t) =>
            t.id === tableId ? { ...t, status } : t,
          ),
        }
      : old,
  );
}

export function useSignalR(canteenId: string, queryClient: QueryClient): ConnectionStatus {
  const [status, setStatus] = useState<ConnectionStatus>(USE_MOCK ? 'live' : 'disconnected');

  const connectionRef = useRef<HubConnection | null>(null);
  const canteenIdRef = useRef(canteenId);
  const joinedGroupRef = useRef<string | null>(null);

  const syncGroup = useCallback(async (nextCanteenId: string) => {
    const connection = connectionRef.current;
    if (!connection || connection.state !== HubConnectionState.Connected) return;

    const previous = joinedGroupRef.current;
    if (previous === (nextCanteenId || null)) return;

    joinedGroupRef.current = nextCanteenId || null;

    try {
      if (previous) await connection.invoke(LEAVE_CANTEEN_GROUP, previous);
      if (nextCanteenId) await connection.invoke(JOIN_CANTEEN_GROUP, nextCanteenId);
    } catch {
      joinedGroupRef.current = null;
    }
  }, []);

  useEffect(() => {
    if (!USE_MOCK || !canteenId) return;
    setStatus('live');
    const flip: TableStatusName[] = ['available', 'occupied'];
    const interval = setInterval(() => {
      const canteen = queryClient.getQueryData<Canteen>(canteenKey(canteenId));
      if (!canteen || canteen.canteenTables.length === 0) return;
      const table = canteen.canteenTables[Math.floor(Math.random() * canteen.canteenTables.length)];
      applyStatus(queryClient, canteenId, table.id, flip[Math.floor(Math.random() * flip.length)]);
    }, 2500);
    return () => clearInterval(interval);
  }, [canteenId, queryClient]);

  useEffect(() => {
    if (USE_MOCK) return;

    const connection = createDetectionConnection();
    connectionRef.current = connection;

    connection.on(DETECTION_EVENT, (payload: DetectionResult) => {
      const currentCanteenId = canteenIdRef.current;
      if (!currentCanteenId) return;
      applyStatus(
        queryClient,
        currentCanteenId,
        payload.canteenTableId,
        statusFromDetection(payload.status?.name, payload.statusId),
      );
    });

    connection.onreconnecting(() => setStatus('reconnecting'));
    connection.onreconnected(() => {
      setStatus('live');
      joinedGroupRef.current = null;
      void syncGroup(canteenIdRef.current);
    });
    connection.onclose(() => setStatus('disconnected'));

    connection
      .start()
      .then(() => {
        setStatus('live');
        return syncGroup(canteenIdRef.current);
      })
      .catch(() => setStatus('disconnected'));

    return () => {
      connectionRef.current = null;
      joinedGroupRef.current = null;
      connection.stop();
    };
  }, [queryClient, syncGroup]);

  useEffect(() => {
    canteenIdRef.current = canteenId;
    if (USE_MOCK) return;
    void syncGroup(canteenId);
  }, [canteenId, syncGroup]);

  return status;
}
