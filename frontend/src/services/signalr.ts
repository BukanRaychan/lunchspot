import { HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';


const HUB_URL = import.meta.env.VITE_SIGNALR_URL ?? 'http://localhost:57679/detectionHub';

export const createDetectionConnection = () =>
  new HubConnectionBuilder()
    .withUrl(HUB_URL)
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build();

export const DETECTION_EVENT = 'CanteenTableStatus';

export const JOIN_CANTEEN_GROUP = 'JoinCanteenGroup';
export const LEAVE_CANTEEN_GROUP = 'LeaveCanteenGroup';

export { HubConnectionState };
