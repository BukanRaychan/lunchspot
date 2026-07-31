# LunchSpot

![lunchspot homepage](lunchspot-homepage.png)

## Description

LunchSpot is an intelligent canteen monitoring system that leverages computer vision to determine table availability in real-time. By processing live video feeds from mounted cameras, the system analyzes occupancy and provides up-to-date statuses for specific tables. Users can view these statuses through a web application, saving them the hassle of manually checking for a place to sit during busy lunch hours.

Check [the technical document here.](https://docs.google.com/document/d/1oTglIKJPqrzen8k8cDqrHqVfzIehGtzCkS61dUW4OCA/edit?tab=t.0)

### How it Works

1. **Camera Feed Capture:** Cameras installed in the canteen stream video feeds to the backend.
2. **Computer Vision Processing:** Using YOLO (You Only Look Once) object detection models and OpenCV, the system identifies people within predefined table polygon zones.
3. **Occupancy Evaluation:** The backend calculates if a table is occupied based on customizable thresholds (e.g., intersection over union (IoU), presence duration, confidence scores).
4. **Real-Time Updates:** Table statuses are broadcasted via SignalR to the frontend, allowing users to see availability instantly. Administrators can manage canteens, tables (drawing polygon zones), and camera settings via a REST API.

### Tech Stack

**Backend**

- **Framework:** .NET 8 (C#, ASP.NET Core Web API)
- **Architecture:** Clean Architecture
- **Database:** PostgreSQL / SQLite with Entity Framework Core
- **Computer Vision:** OpenCVSharp for .NET, YOLO for object detection
- **Real-Time Communication:** SignalR
- **Authentication:** JWT (JSON Web Tokens)

**Frontend**

- **Framework:** React 19 (with TypeScript and Vite)
- **Styling:** Tailwind CSS v4, shadcn/ui
- **State Management:** TanStack React Query
- **Routing:** React Router v7
- **Drag n Drop:** dnd kit
- **Real-Time Communication:** SignalR Client (`@microsoft/signalr`)

## Installation

**Prerequisites:**

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [dotnet-ef CLI tool](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
- [yolo11n model](https://huggingface.co/lunchspot/yolo11n)
- [Node.js](https://nodejs.org/) (v18+ recommended) and [pnpm](https://pnpm.io/installation)
- PostgreSQL or SQLite
- Visual Studio 2022 / VS Code / Rider

**Backend Setup:**

1. Clone the repository and navigate to the project directory:

   ```bash
   git clone https://gitlab.formulatrix.com/Software/bootcamp/lunchspot.git
   ```

2. Restore NuGet packages:

   ```bash
   dotnet restore
   ```

3. Update the database connection string in `src/LunchSpot.Api/appsettings.json` or `appsettings.Development.json` to point to your local PostgreSQL or SQLite instance. Ensure you place the `yolo11n` model files in the `src/LunchSpot.Core/MLModels`.

4. Apply database migrations:

   ```bash
   dotnet ef database update --project src/LunchSpot.Infrastructure --startup-project src/LunchSpot.Api
   ```

**Frontend Setup:**

1. Open a new terminal and navigate to the frontend directory:

   ```bash
   cd lunchspot/frontend
   ```

2. Install dependencies:

   ```bash
   pnpm install
   ```

3. (Optional) Copy `.env.example` to `.env` and configure any required environment variables.

## Usage

You need to run both the backend and frontend concurrently for the full application.

**1. Run the Backend API:**

```bash
dotnet run --project src/LunchSpot.Api
```

Once running, navigate to `https://localhost:<port>/swagger` in your browser to view the API documentation.

**2. Run the Frontend App:**

In a separate terminal, from the `frontend/` directory, run:

```bash
pnpm run dev
```

Open your browser to the URL displayed in the terminal (typically `http://localhost:5173`) to use the application.

## Test and Deploy

To run the automated tests:

```bash
dotnet test
```

For deployment, the project is configured for continuous integration via GitLab CI/CD. Push to the `main` branch to trigger the pipeline.

## Authors and acknowledgment

- Developed as part of the Formulatrix Software Bootcamp.
- Thanks to the contributors and reviewers.

Team:

1. [Abam](https://github.com/Zulfaabam)
2. [Ray](https://github.com/BukanRaychan)
3. [Putra](https://github.com/putramkti)

## Project status

Active development. Features are currently being built to handle real-time video processing and point coordinate management.
