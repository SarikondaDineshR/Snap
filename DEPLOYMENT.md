# EventMemory AI Hosted MVP Deployment

This project is set up for a deploy-first MVP:

- Frontend: Vercel, project root `web/eventmemory-web`
- Backend: Render or Railway, Dockerfile `src/EventMemory.Api/Dockerfile`
- Database: Supabase PostgreSQL or Railway PostgreSQL
- Storage: Supabase Storage for hosted durable photo uploads; local filesystem remains available for local development.

## Current Hosted MVP Success Flow

After deployment you should be able to test:

```text
Create Event
-> Generate QR/link
-> Open guest page on mobile
-> Upload photo
-> View in gallery
-> View in slideshow
```

## 1. Database

### Supabase PostgreSQL

1. Create a Supabase project.
2. Open Project Settings -> Database.
3. Copy the PostgreSQL connection string.
4. Use the direct connection string if available. If Supabase gives a `postgresql://...` URL, the API supports that through `DATABASE_URL`.
5. Keep SSL enabled.

Backend environment variable:

```text
DATABASE_URL=postgresql://postgres:[PASSWORD]@[HOST]:5432/postgres
```

### Railway PostgreSQL

1. Create a Railway project.
2. Add PostgreSQL.
3. Copy `DATABASE_URL` from the PostgreSQL service variables.
4. Add that value to the backend service environment.

## 2. Backend on Render

Recommended for the first public test because Docker deployment is straightforward.

1. Push this repository to GitHub.
2. Create a new Render Web Service.
3. Connect the GitHub repository.
4. Choose Docker.
5. Set Dockerfile path:

```text
src/EventMemory.Api/Dockerfile
```

6. Set environment variables:

```text
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
DATABASE_URL=<your Supabase or Railway PostgreSQL URL>
Frontend__BaseUrl=https://<your-vercel-app>.vercel.app
Api__BaseUrl=https://<your-render-api>.onrender.com
Cors__AllowedOriginsCsv=https://<your-vercel-app>.vercel.app
Storage__Provider=Supabase
Supabase__Url=https://<your-project-ref>.supabase.co
Supabase__ServiceRoleKey=<your-service-role-key>
Supabase__StorageBucket=event-memories
Supabase__StorageBucketIsPublic=true
Supabase__SignedUrlExpiresInSeconds=604800
Database__SkipMigrations=false
```

7. Deploy.
8. Confirm the health endpoint:

```text
https://<your-render-api>.onrender.com/api/health
```

Expected response:

```json
{ "status": "ok", "service": "EventMemory.Api" }
```

### Render Storage Rule

Use `Storage__Provider=Supabase` for public phone testing. `Storage__Provider=Local` stores uploaded files on the web service filesystem and is only appropriate for local development or throwaway smoke tests:

- files can disappear on redeploy
- files can disappear when the service restarts
- multiple instances will not share files

Supabase Storage avoids that by storing uploaded files outside the backend container.

## 3. Backend on Railway

1. Create a Railway project.
2. Add PostgreSQL or connect an existing database.
3. Add a backend service from the GitHub repo.
4. Use Dockerfile path:

```text
src/EventMemory.Api/Dockerfile
```

5. Add variables:

```text
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
DATABASE_URL=${{Postgres.DATABASE_URL}}
Frontend__BaseUrl=https://<your-vercel-app>.vercel.app
Api__BaseUrl=https://<your-railway-api-domain>
Cors__AllowedOriginsCsv=https://<your-vercel-app>.vercel.app
Storage__Provider=Supabase
Supabase__Url=https://<your-project-ref>.supabase.co
Supabase__ServiceRoleKey=<your-service-role-key>
Supabase__StorageBucket=event-memories
Supabase__StorageBucketIsPublic=true
Supabase__SignedUrlExpiresInSeconds=604800
Database__SkipMigrations=false
```

6. Deploy and test:

```text
https://<your-railway-api-domain>/api/health
```

## 4. Frontend on Vercel

1. Push the repository to GitHub.
2. Create a new Vercel project.
3. Import the GitHub repository.
4. Set Root Directory:

```text
web/eventmemory-web
```

5. Framework should be detected as Next.js.
6. Set environment variables:

```text
NEXT_PUBLIC_API_BASE_URL=https://<your-backend-api-domain>
NEXT_PUBLIC_WEB_BASE_URL=https://<your-vercel-app>.vercel.app
```

7. Deploy.

After Vercel gives you a URL, update the backend variables:

```text
Frontend__BaseUrl=https://<your-vercel-app>.vercel.app
Cors__AllowedOriginsCsv=https://<your-vercel-app>.vercel.app
```

Redeploy the backend after changing those values.

## 5. Mobile Test Steps

1. Open the Vercel URL on desktop or phone.
2. Create an event.
3. Open the host dashboard.
4. Copy the guest link or download the QR code.
5. Open the guest link on a real phone over HTTPS.
6. Tap `Open Camera`.
7. Take or choose a photo.
8. Confirm the upload success message appears.
9. Open `/events/{slug}/gallery`.
10. Confirm the uploaded photo appears.
11. Open `/events/{slug}/slideshow`.
12. Upload another photo from the phone and confirm the slideshow updates after polling.

## 6. Supabase Storage Setup

Use Supabase Storage for the hosted MVP so uploaded photos survive backend restarts and redeploys.

1. Create or open your Supabase project.
2. Go to `Storage`.
3. Create a bucket:

```text
event-memories
```

4. Choose bucket visibility:
   - Public bucket: recommended for fastest MVP testing. Gallery images load directly from Supabase public URLs.
   - Private bucket: supported with signed URLs, but links expire after `Supabase__SignedUrlExpiresInSeconds`.
5. Go to Project Settings -> API.
6. Copy:
   - Project URL -> `Supabase__Url`
   - service_role key -> `Supabase__ServiceRoleKey`
7. Add backend environment variables:

```text
Storage__Provider=Supabase
Supabase__Url=https://<your-project-ref>.supabase.co
Supabase__ServiceRoleKey=<service-role-key>
Supabase__StorageBucket=event-memories
Supabase__StorageBucketIsPublic=true
Supabase__SignedUrlExpiresInSeconds=604800
```

8. Redeploy the backend.
9. Test upload from a phone.
10. Restart or redeploy the backend.
11. Reopen the gallery and confirm the uploaded photo still appears.

Uploaded files are stored as:

```text
events/{eventSlug}/{yyyy}/{MM}/{guid}-{safeFileName}
```

Example:

```text
events/ramesh-geeta-wedding/2026/06/11111111222233334444555555555555-photo.jpg
```

## 7. Local Deployment Parity

Start PostgreSQL:

```powershell
docker compose up -d postgres
```

Run backend:

```powershell
$env:DOTNET_ROLL_FORWARD="Major"
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/EventMemory.Api --urls http://localhost:5050 --no-launch-profile
```

Run frontend:

```powershell
cd web/eventmemory-web
npm install
npm run dev
```

Local URLs:

```text
Frontend: http://localhost:3000 or http://localhost:3001
Backend:  http://localhost:5050
Health:   http://localhost:5050/api/health
```

## 8. Do Not Build AI Yet

The deployment-first milestone is complete when this hosted flow works:

```text
Create Event -> Guest mobile upload -> Gallery -> Slideshow
```

Do not add AI highlights, face recognition, payments, or authentication until this public hosted flow is verified end-to-end.
