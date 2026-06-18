# DVT Meeting Room Booking

A full stack meeting room booking application built with a .NET 7 Web API backend and a Vue 3 + TypeScript frontend. The solution follows clean architecture principles with clear separation between domain rules, application services, infrastructure, and API layers.

## Solution Structure

```
RoomBooking/
├── src/
│   ├── RoomBooking.Domain/          # Entities and repository contracts
│   ├── RoomBooking.Application/     # Business logic, DTOs, validation, services
│   ├── RoomBooking.Infrastructure/  # EF Core SQLite persistence and repositories
│   └── RoomBooking.Api/             # REST API, Swagger, middleware, CORS
├── tests/
│   └── RoomBooking.Application.Tests/  # Unit tests for booking business rules
└── client/
    └── roombooking-ui/              # Vue 3 frontend (Pinia + Zod)
```

## Features

- Predefined seeded meeting rooms
- View existing bookings with room, title, and time range
- Create, edit, and cancel bookings
- Conflict prevention for overlapping room bookings
- Structured validation on backend (FluentValidation) and frontend (Zod)
- Clear user feedback for success, validation, and error states
- Swagger/OpenAPI documentation at `/swagger`

## Nice to Have

These extras go beyond the core challenge requirements:

| Feature | Description |
|---------|-------------|
| **Live expiry countdown** | Each booking card shows a ticking timer (`Ends in Xh Xm Xs`) with colour-coded urgency (green → amber → red). |
| **Auto-remove expired bookings** | When a booking’s end time passes, it is permanently removed from the queue via `POST /api/bookings/{id}/expire`. |
| **Background cleanup** | A hosted service purges expired bookings every 30 seconds, even when no browser is open. |
| **Office map** | OpenStreetMap (Leaflet) with pins for the Sandton office and each meeting room; highlighted pin follows room filter/selection. |
| **In-progress indicator** | Active meetings show an “In progress” badge while the current time is within the booking window. |
| **Toast notifications** | Success and error banners with detail (room name and location on create/update). |
| **Form validation styling** | Invalid fields get red borders, a summary banner, and a shake animation on submit. |
| **Room location** | Location text on rooms, bookings, map popups, and success messages. |

## Prerequisites

- [.NET 7 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) and npm

## Running the Backend

From the repository root:

```bash
dotnet restore
## Command to run the back-end
$dotnet = "C:\Program Files\dotnet\dotnet.exe"
dotnet run --project src/RoomBooking.Api/RoomBooking.Api.csproj
```

The API runs at `http://localhost:5237` by default.

- Swagger UI: `http://localhost:5237/swagger`
- SQLite database file: `src/RoomBooking.Api/roombooking.db` (created on first run)

### API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/rooms` | List seeded meeting rooms |
| GET | `/api/bookings` | List active bookings (`roomId`, `from`, `to` optional) |
| GET | `/api/bookings/{id}` | Get booking by id |
| POST | `/api/bookings` | Create a booking |
| PUT | `/api/bookings/{id}` | Update a booking |
| DELETE | `/api/bookings/{id}` | Cancel a booking (soft delete) |
| POST | `/api/bookings/{id}/expire` | Hard-delete a booking after its end time (nice to have) |

## Running the Frontend

```bash
##Command to run the front-end
cd client/roombooking-ui
npm install
npm run dev
```

The Vue app runs at `http://localhost:5173` and calls the API at `http://localhost:5237/api` (configured in `.env`).

Start the backend before the frontend.

## Running Tests

```bash
dotnet test tests/RoomBooking.Application.Tests/RoomBooking.Application.Tests.csproj
```

Or build and test the full solution:

```bash
dotnet test RoomBooking.sln
```

or

## Command to run the back-end
$env:PATH = "C:\Program Files\dotnet;" + $env:PATH; dotnet run --project src/RoomBooking.Api/RoomBooking.Api.csproj


Unit tests cover:

- Creating a valid booking
- Rejecting invalid time ranges
- Rejecting non-existent rooms
- Rejecting overlapping bookings
- Updating bookings while preserving business rules
- Cancelling bookings and handling already-cancelled bookings

## Implementation Overview

This section documents the main implementation decisions and where the behaviour lives in the codebase.

### Backend

| Area | Location | What was implemented |
|------|----------|----------------------|
| **Domain model** | `RoomBooking.Domain` | `MeetingRoom` (name, capacity, location, coordinates) and `Booking` entities. Repository interfaces keep persistence out of business logic. |
| **Business rules** | `BookingService` | Create, update, cancel, and query bookings. Validates input via FluentValidation, checks room exists, prevents overlaps, blocks edits to cancelled bookings. |
| **Overlap prevention** | `BookingRepository.HasOverlapAsync` | Rejects a booking when `start < existingEnd && existingStart < end` for the same room, excluding cancelled bookings and (on edit) the current booking id. |
| **Validation** | `CreateBookingRequestValidator`, `UpdateBookingRequestValidator` | Required fields, title length, and start-before-end rules. Business rules (room exists, overlap) stay in the service. |
| **Persistence** | `BookingDbContext`, repositories | EF Core + SQLite. Rooms seeded via migrations. Cancelled bookings use `IsCancelled = true` (soft delete). |
| **API** | `RoomsController`, `BookingsController` | REST endpoints with appropriate HTTP verbs and status codes. JSON serialised as camelCase. |
| **Errors** | `ExceptionHandlingMiddleware` | Maps validation failures to 400, not-found to 404, and returns structured problem-details JSON for the frontend. |
| **Date/time** | `LocalDateTimeConverter` | Stores and returns wall-clock office times without UTC offset conversion. |
| **Tests** | `BookingServiceTests` | Nine unit tests covering create, overlap rejection, invalid times, update rules, and cancel scenarios (mocked repositories). |

### Frontend

| Area | Location | What was implemented |
|------|----------|----------------------|
| **State** | `bookingStore` (Pinia) | Central state for rooms, bookings, loading, and toast messages. `refreshBookings()` reloads the list without clearing success toasts. |
| **API client** | `api/client.ts`, `bookingsApi.ts` | Axios client with base URL from `.env`. Normalises API validation errors into user-facing messages. |
| **Form validation** | `bookingSchema.ts`, `BookingForm.vue` | Zod schema aligned with backend rules. Invalid fields get red borders, a summary banner, and a shake animation on submit. |
| **Date/time display** | `utils/datetime.ts` | Keeps entered times consistent between form, API, and list (no timezone shift). |
| **User feedback** | `ToastNotification.vue` | Success and error toasts with title, detail (room + location), and dismiss button. |
| **Location & map** | `RoomMap.vue`, `constants/office.ts` | OpenStreetMap via Leaflet. Room pins at Sandton office coordinates; highlighted pin follows room selection/filter. |
| **Expiry countdown** | `BookingList.vue`, `utils/countdown.ts`, `useBookingExpiry.ts` | Live per-booking timer until end time; calls expire API when countdown reaches zero. |
| **Auto-expiry (API)** | `BookingService`, `ExpiredBookingCleanupService` | Hard-deletes past bookings on list fetch, via expire endpoint, and on a 30-second background timer. |
| **UI layout** | `App.vue`, `BookingList.vue` | Office header, room filter, office map, create/edit form, and booking list with countdown, location, and actions. |

### Key design choices

1. **API-first** — The Vue app is a thin client; all rules are enforced on the API so another frontend could be swapped in.
2. **Soft delete for cancel, hard delete for expiry** — User cancel sets `IsCancelled = true`. Expired bookings are permanently removed to free the slot.
3. **No auth** — Per challenge scope; a single office and seeded rooms only.
4. **OpenStreetMap over Google Maps** — Free, no API key, suitable for local run and submission review.
5. **Client-driven expiry with server backup** — The UI triggers removal when the countdown ends; the API also purges expired rows so the queue stays accurate without an open browser.

## Bonus: Tags, Branching Strategy & Automated Builds

### Branching strategy

A lightweight GitFlow-style workflow:

| Branch | Purpose |
|--------|---------|
| `main` | Stable, release-ready code |
| `develop` | Integration branch for ongoing work |
| `feature/*` | New features (e.g. `feature/booking-countdown`) |
| `release/*` | Release preparation and fixes before tagging |

**Typical flow:**

1. Branch from `develop`: `git checkout -b feature/my-feature develop`
2. Commit changes and open a pull request into `develop`
3. Merge to `develop` when CI passes
4. Merge `develop` → `main` when ready for a release
5. Tag the release on `main` (see below)

### Tags

Releases are marked with [semantic versioning](https://semver.org/) tags on `main`:

| Tag | Meaning |
|-----|---------|
| `v1.0.0` | Initial submission release |
| `v1.1.0` | New features, backward compatible |
| `v1.0.1` | Bug fixes only |

**Create and push a tag:**

```bash
git tag -a v1.0.0 -m "Initial submission release"
git push origin v1.0.0
```

**List tags:**

```bash
git tag -l
```

### Automated builds (CI)

GitHub Actions runs on every push and pull request to `main` or `develop`, and on version tags (`v*`).

Workflow file: [`.github/workflows/ci.yml`](.github/workflows/ci.yml)

| Job | What it does |
|-----|----------------|
| **Backend build & test** | `dotnet restore`, `dotnet build`, `dotnet test` (12 unit tests) |
| **Frontend build** | `npm ci`, `npm run build` (Vue production build) |
| **Release build** | On tag push only — publishes API artifact for download |

View build status on GitHub: **Actions** tab on the repository.

## Assumptions

- No authentication or authorization is required
- A single office location is supported
- Rooms are seeded and not managed through an admin UI
- Bookings are cancelled via a soft-delete (`IsCancelled` flag)
- Date/time values are stored and displayed as local office wall-clock times (no timezone conversion)

## Trade-offs and Limitations

- SQLite is used for simple local persistence rather than a production database
- Cancellation is implemented as a soft delete; cancelled bookings are excluded from listings and conflict checks
- No recurring bookings or email/push notifications (UI toasts and live countdown only)
- OpenStreetMap (Leaflet) for maps — no Google API key required
- Frontend validation mirrors core backend rules but the API remains the source of truth

## Design Notes

- **SOLID / Clean Architecture**: Domain contracts are defined in `RoomBooking.Domain`, business rules live in `RoomBooking.Application`, and persistence is isolated in `RoomBooking.Infrastructure`.
- **API-first**: The backend exposes REST endpoints with camelCase JSON and problem-details style error responses, independent of the Vue client.
- **Conflict detection**: Overlap is prevented when `existing.Start < new.End && new.Start < existing.End` for the same room.
- **Validation**: FluentValidation handles request validation; additional business rules (room existence, overlap, cancelled booking edits) are enforced in `BookingService`.
