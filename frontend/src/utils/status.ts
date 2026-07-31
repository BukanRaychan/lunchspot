import type { TableStatusName } from '../types/canteen';

export const statusInfo: Record<
  TableStatusName,
  { label: string; dot: string; fill: string; text: string }
> = {
  available: { label: 'Available', dot: 'bg-[#2c6e6a]', fill: '#2c6e6a', text: 'text-[#245f5b]' },
  occupied: { label: 'Occupied', dot: 'bg-[#7f0303]', fill: '#7f0303', text: 'text-[#7f0303]' },
  unknown: { label: 'Unknown', dot: 'bg-[#5b6e69]', fill: '#5b6e69', text: 'text-[#5b6e69]' },
};

export const statusOrder: TableStatusName[] = ['available', 'occupied', 'unknown'];

export function statusFromName(name?: string | null): TableStatusName {
  if (name === 'Available') return 'available';
  if (name === 'Occupied') return 'occupied';
  return 'unknown';
}

export function statusFromDetection(statusName?: string | null, statusId?: number | null): TableStatusName {
  if (statusName) return statusFromName(statusName);
  if (statusId === 1) return 'available';
  if (statusId === 2) return 'occupied';
  return 'unknown';
}

export function occupancy(tables: { status: TableStatusName }[]) {
  return {
    available: tables.filter((t) => t.status === 'available').length,
    occupied: tables.filter((t) => t.status === 'occupied').length,
    unknown: tables.filter((t) => t.status === 'unknown').length,
    total: tables.length,
  };
}
