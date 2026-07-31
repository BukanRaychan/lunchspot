# LunchSpot API Documentation

This document provides a comprehensive overview of the REST APIs available in the LunchSpot backend, including endpoints, request/response formats, and core DTOs.

## Base Response Format

All API responses are wrapped in a generic `ApiResponseDto<T>` to maintain consistency across the application.

```json
{
  "success": true,
  "message": "Success",
  "data": { ... }, // The actual payload (varies by endpoint)
  "errors": [], // List of global error strings
  "fieldErrors": null // Dictionary of field-specific validation errors if any
}
```

For paginated lists, the `data` field contains a `PagedResponseDto<T>`:

```json
{
  "data": [ ... ], // List of items
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 5,
  "totalRecords": 50,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

---

## 1. Authentication API

**Base Route**: `/api/Auth`

| Method | Endpoint  | Auth Required | Description                                   |
| ------ | --------- | ------------- | --------------------------------------------- |
| `POST` | `/login`  | No            | Authenticates a user and returns a JWT token. |
| `POST` | `/logout` | No            | Invalidates a refresh token.                  |

**Login Request Example:**

```json
{
  "email": "admin@lunchspot.com",
  "password": "Password123!"
}
```

**Login Response Example:**

```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "accessToken": "eyJhbG...",
    "refreshToken": "d8f9...",
    "accessTokenExpiresAt": "2026-07-21T15:00:00Z"
  },
  "errors": [],
  "fieldErrors": null
}
```

**Logout Request Example:**

```json
{
  "refreshToken": "d8f9..."
}
```

**Logout Response Example:**

```json
{
  "success": true,
  "message": "Logout successful",
  "data": null,
  "errors": [],
  "fieldErrors": null
}
```

---

## 2. Canteen API

**Base Route**: `/api/Canteen`

| Method   | Endpoint | Auth Required | Description                                                                     |
| -------- | -------- | ------------- | ------------------------------------------------------------------------------- |
| `GET`    | `/`      | No            | Gets a paginated list of all canteens. Accepts `?pageNumber=1&pageSize=10`.     |
| `GET`    | `/{id}`  | No            | Gets detailed info of a specific canteen, including tables and camera settings. |
| `POST`   | `/`      | Yes           | Creates a new canteen.                                                          |
| `PUT`    | `/{id}`  | Yes           | Updates an existing canteen by ID.                                              |
| `DELETE` | `/{id}`  | Yes           | Deletes a canteen.                                                              |

**Create/Update Canteen Request Example:**

```json
{
  "name": "Main Building Cafeteria"
}
```

**Update Canteen Request Example (`PUT /{id}`):**

```json
{
  "name": "Edit Main Building Cafeteria"
}
```

**GET `/` (Paginated) Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "data": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "name": "Main Building Cafeteria",
        "createdAt": "2026-07-20T10:00:00Z",
        "updatedAt": "2026-07-20T10:00:00Z"
      }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 1,
    "totalRecords": 1,
    "hasNextPage": false,
    "hasPreviousPage": false
  },
  "errors": [],
  "fieldErrors": null
}
```

**GET `/{id}` (Details) Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Main Building Cafeteria",
    "createdAt": "2026-07-20T10:00:00Z",
    "updatedAt": "2026-07-20T10:00:00Z",
    "canteenTables": [
      {
        "id": "11111111-2222-3333-4444-555555555555",
        "name": "Table 1",
        "status": {
          "name": "Occupied"
        },
        "points": [ ... ]
      }
    ],
    "cameraSetting": {
      "id": "99999999-8888-7777-6666-555555555555",
      "canteenId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "devicePath": "/dev/video0",
      "deviceName": "Webcam",
      "delayedIntervalSeconds": 3,
      "isActive": true,
      "createdAt": "2026-07-20T10:00:00Z"
    }
  },
  "errors": [],
  "fieldErrors": null
}
```

---

## 3. Canteen Table API

**Base Route**: `/api/CanteenTable`

| Method   | Endpoint               | Auth Required | Description                                                      |
| -------- | ---------------------- | ------------- | ---------------------------------------------------------------- |
| `GET`    | `/`                    | No            | Gets a paginated list of all tables.                             |
| `GET`    | `/{id}`                | No            | Gets a specific table by ID.                                     |
| `GET`    | `/canteen/{canteenId}` | No            | Gets a paginated list of tables belonging to a specific canteen. |
| `POST`   | `/`                    | Yes           | Creates a new table with its polygon points.                     |
| `PUT`    | `/{id}`                | Yes           | Updates an existing table, its status, and points.               |
| `PUT`    | `/interface/{id}`      | Yes           | Updates interface position of an existing table.                 |
| `DELETE` | `/{id}`                | Yes           | Deletes a table.                                                 |

**Create Table Request Example:**

```json
{
  "canteenId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Table 1",
  "points": [
    { "x": 100.5, "y": 200.0 },
    { "x": 150.5, "y": 200.0 },
    { "x": 150.5, "y": 250.0 },
    { "x": 100.5, "y": 250.0 }
  ]
}
```

**Update Table Request Example (`PUT /{id}`):**

```json
{
  "name": "Table 2",
  "points": [
    { "x": 100.5, "y": 200.0 },
    { "x": 150.5, "y": 200.0 },
    { "x": 150.5, "y": 250.0 },
    { "x": 100.5, "y": 250.0 }
  ]
}
```

**Update Interface Position Request Example (`PUT /interface/{id}`):**

```json
{
  "interfacePositionX": 50,
  "interfacePositionY": 150,
  "nSidedPolygon": 4,
  "containerAreaWidth": 100,
  "containerAreaHeight": 200
}
```

**GET `/{id}` / Create / Update Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": "11111111-2222-3333-4444-555555555555",
    "name": "Table 1",
    "status": null,
    "interfacePositionX": 0,
    "interfacePositionY": 0,
    "nSidedPolygon": 4,
    "containerAreaWidth": 1920.0,
    "containerAreaHeight": 1080.0,
    "points": [
      {
        "id": 1,
        "x": 100.5,
        "y": 200.0,
        "canteenTableId": "11111111-2222-3333-4444-555555555555"
      }
    ]
  },
  "errors": [],
  "fieldErrors": null
}
```

---

## 4. Camera Device API

**Base Route**: `/api/CameraDevice`

| Method | Endpoint                               | Auth Required | Description                                                                                                |
| ------ | -------------------------------------- | ------------- | ---------------------------------------------------------------------------------------------------------- |
| `GET`  | `/available`                           | Yes           | Scans and lists all connected camera hardware devices on the server.                                       |
| `GET`  | `/calibration-frame/{cameraSettingId}` | Yes           | Captures and returns a single raw Base64-encoded frame from the camera to assist frontend polygon drawing. |

**GET `/available` Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": [
    {
      "deviceName": "Logitech HD Pro Webcam C920",
      "devicePath": "/dev/video0"
    }
  ],
  "errors": [],
  "fieldErrors": null
}
```

**GET `/calibration-frame/{cameraSettingId}` Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "image": "data:image/jpeg;base64,9j/4AAQSkZJRgABAQEASABIAAD/4QAwRXhpZgAATU0AKgAAAA...",
    "width": 1280,
    "height": 720
  },
  "errors": [],
  "fieldErrors": null
}
```

---

## 5. Camera Settings API

**Base Route**: `/api/CameraSetting`

| Method   | Endpoint               | Auth Required | Description                                                         |
| -------- | ---------------------- | ------------- | ------------------------------------------------------------------- |
| `GET`    | `/{id}`                | Yes           | Gets a specific camera setting by ID.                               |
| `GET`    | `/canteen/{canteenId}` | Yes           | Gets the camera setting attached to a specific canteen.             |
| `POST`   | `/`                    | Yes           | Creates a new camera configuration for a canteen.                   |
| `PUT`    | `/{id}`                | Yes           | Updates an existing camera setting (including toggling `isActive`). |
| `DELETE` | `/{id}`                | Yes           | Deletes a camera setting.                                           |

**Create Camera Setting Request Example:**

```json
{
  "canteenId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "devicePath": "/dev/video0",
  "deviceName": "Logitech HD Pro Webcam C920",
  "delayedIntervalSeconds": 3
}
```

**Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": "99999999-8888-7777-6666-555555555555",
    "canteenId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "devicePath": "/dev/video0",
    "deviceName": "Logitech HD Pro Webcam C920",
    "delayedIntervalSeconds": 3,
    "isActive": true,
    "createdAt": "2026-07-20T10:00:00Z"
  },
  "errors": [],
  "fieldErrors": null
}
```

---

## 6. Status API

**Base Route**: `/api/Status`

| Method | Endpoint | Auth Required | Description                         |
| ------ | -------- | ------------- | ----------------------------------- |
| `GET`  | `/`      | No            | Lists all available table statuses. |
| `GET`  | `/{id}`  | No            | Gets a specific status by ID.       |

**GET `/` Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": [
    {
      "id": 1,
      "name": "Available"
    },
    {
      "id": 2,
      "name": "Occupied"
    }
  ],
  "errors": [],
  "fieldErrors": null
}
```

---

## 7. Occupancy Setting API

**Base Route**: `/api/OccupancySetting`

| Method | Endpoint | Auth Required | Description                    |
| ------ | -------- | ------------- | ------------------------------ |
| `GET`  | `/`      | Yes           | Gets the occupancy setting.    |
| `PUT`  | `/`      | Yes           | Updates the occupancy setting. |

**Update Occupancy Setting Request Example (`PUT /`):**

```json
{
  "personEnterThresholdSeconds": 3.0,
  "personExitThresholdSeconds": 3.0,
  "minimumOverlapThreshold": 0.5,
  "cacheDurationSeconds": 60
}
```

**Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": 1,
    "personEnterThresholdSeconds": 3.0,
    "personExitThresholdSeconds": 3.0,
    "minimumOverlapThreshold": 0.5,
    "cacheDurationSeconds": 60
  },
  "errors": [],
  "fieldErrors": null
}
```

---

## 8. YOLO Setting API

**Base Route**: `/api/YoloSetting`

| Method | Endpoint | Auth Required | Description               |
| ------ | -------- | ------------- | ------------------------- |
| `GET`  | `/`      | Yes           | Gets the YOLO setting.    |
| `PUT`  | `/`      | Yes           | Updates the YOLO setting. |

**Update YOLO Setting Request Example (`PUT /`):**

```json
{
  "confidenceThreshold": 0.6,
  "iouThreshold": 0.45
}
```

**Response Example:**

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "id": 1,
    "confidenceThreshold": 0.6,
    "iouThreshold": 0.45
  },
  "errors": [],
  "fieldErrors": null
}
```

---

## Common Query Parameters

Endpoints that return lists usually support pagination:

- `pageNumber` (int, default: 1)
- `pageSize` (int, default: 10, max: 100)

_Example:_ `GET /api/Canteen?pageNumber=2&pageSize=15`
