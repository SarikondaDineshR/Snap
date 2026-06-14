# EventMemory AI

QR-powered event memory platform for weddings and events. Guests scan a QR code, open the browser camera, upload photos or videos without logging in, and memories appear in a shared event album.

## MVP Features

- Landing page with product flow and `Create Event` CTA
- Host event creation with slug, guest link, QR code, and PNG QR download
- No-login guest upload flow with camera-first UX, gallery upload, image compression, progress, success state, and optional guest info after upload
- Public gallery with masonry layout, fullscreen preview, individual downloads, and full ZIP download
- Host dashboard with upload totals, guest count, approve/hide/delete, selected downloads, full album ZIP, QR code, and share link
- Live slideshow at `/events/{slug}/slideshow`, polling for new uploads and rotating every 5 seconds
- Guest wall with text wishes and placeholder structure for future audio/video
- PostgreSQL EF Core data model with local and Supabase Storage providers behind `IStorageService`
- Future-ready placeholders: `IFaceRecognitionService`, `IAiHighlightService`, `IStorageService`, `IZipDownloadService`
- Demo event: `Ramesh & Geeta Wedding`

## Structure

```text
src/EventMemory.Api
src/EventMemory.Application
src/EventMemory.Domain
src/EventMemory.Infrastructure
tests/EventMemory.Tests
web/eventmemory-web
```

## Requirements

- .NET 8 SDK
- Node.js 20+
- PostgreSQL 16+ or Docker

## Hosted Deployment

Deployment-first setup is documented in [DEPLOYMENT.md](DEPLOYMENT.md).

Recommended public MVP stack:

- Frontend: Vercel
- Backend: Render or Railway
- Database: Supabase PostgreSQL or Railway PostgreSQL
- Storage: Supabase Storage for durable hosted uploads; local provider for localhost development

## Backend Setup

Start PostgreSQL:

```powershell
docker compose up -d postgres
```

Configure environment values from:

```text
src/EventMemory.Api/.env.example
```

Run migrations:

```powershell
dotnet restore EventMemory.slnx
dotnet ef database update --project src/EventMemory.Infrastructure --startup-project src/EventMemory.Api
```

Run the API:

```powershell
$env:DOTNET_ROLL_FORWARD="Major"
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/EventMemory.Api --urls http://localhost:5050
```

Or use the helper script:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/run-api-local.ps1
```

`DOTNET_ROLL_FORWARD=Major` is only needed on machines that have the .NET 8 SDK but do not have the ASP.NET Core 8 runtime installed. The API also runs migrations and seeds demo data on startup unless `Database__SkipMigrations=true`.

## Frontend Setup

Configure environment values from:

```text
web/eventmemory-web/.env.example
```

Run the web app:

```powershell
cd web/eventmemory-web
npm install
npm run dev
```

Open:

```text
http://localhost:3000
```

If port `3000` is occupied, Next.js will choose another port such as `http://localhost:3001`.

## Main Routes

- `/`
- `/create-event`
- `/host/events/{slug}`
- `/events/{slug}`
- `/events/{slug}/gallery`
- `/events/{slug}/slideshow`
- `/events/{slug}/wall`

Demo guest link:

```text
http://localhost:3000/events/ramesh-geeta-wedding
```

## API Endpoints

- `POST /api/events`
- `GET /api/events/{slug}`
- `GET /api/events/{slug}/qr`
- `POST /api/events/{slug}/uploads`
- `GET /api/events/{slug}/uploads`
- `PATCH /api/uploads/{id}/status`
- `DELETE /api/uploads/{id}`
- `GET /api/events/{slug}/downloads/all`
- `GET /api/uploads/{id}/download`
- `POST /api/events/{slug}/wishes`
- `GET /api/events/{slug}/wishes`

Extra MVP helper endpoint:

- `PATCH /api/uploads/{id}/guest-info`
- `GET /api/events/{slug}/uploads/stats`

## Local Testing

Backend:

```powershell
dotnet build EventMemory.slnx
dotnet test EventMemory.slnx
```

Frontend:

```powershell
cd web/eventmemory-web
npm run lint
npm run build
```

Manual flow:

1. Create an event at `/create-event`.
2. Copy or scan the generated QR code.
3. Upload a photo from `/events/{slug}`.
4. Add optional guest info after upload.
5. Confirm it appears in `/events/{slug}/gallery`.
6. Open `/host/events/{slug}` and test approve, hide, delete, selected download, ZIP download, share link, and QR download.
7. Open `/events/{slug}/slideshow` and upload another image from a second tab.
8. Leave a wish at `/events/{slug}/wall`.

## Verification Completed

- `dotnet build EventMemory.slnx --no-restore` passed
- `dotnet test EventMemory.slnx --no-build` passed: 4 tests
- `npm run lint` passed with warnings for raw `<img>` usage on API-hosted uploaded media
- `npm run build` passed

Note: `npm audit --omit=dev` reports a moderate advisory in Next.js' transitive `postcss` dependency. The app is on the current stable Next.js package available during implementation (`16.2.9`); the audit fix currently suggests a breaking downgrade, so it was not applied.
