# EventMemory AI Online MVP Test Runbook

Use this runbook to deploy the MVP and verify the real phone flow.

## What You Need

- GitHub repository containing this project
- Supabase account
- Render or Railway account
- Vercel account
- A real phone with mobile browser

## 1. Supabase Project Setup

1. Go to Supabase.
2. Create a new project.
3. Save the database password somewhere private.
4. Wait for the project to finish provisioning.

## 2. Supabase PostgreSQL Connection String

1. In Supabase, open Project Settings -> Database.
2. Copy a PostgreSQL connection string.
3. Prefer the direct pooled or direct connection string that starts with:

```text
postgresql://...
```

4. Replace `[YOUR-PASSWORD]` with the database password.
5. Use this value as backend env var:

```text
DATABASE_URL=postgresql://...
```

The backend accepts both `postgresql://...` and normal Npgsql connection strings.

## 3. Supabase Storage Bucket Setup

1. In Supabase, open Storage.
2. Create a bucket:

```text
event-memories
```

3. Choose `Public bucket` for the MVP phone test.
4. In Project Settings -> API, copy:
   - Project URL
   - `service_role` key

Backend env vars:

```text
Storage__Provider=Supabase
Supabase__Url=https://<project-ref>.supabase.co
Supabase__ServiceRoleKey=<service-role-key>
Supabase__StorageBucket=event-memories
Supabase__StorageBucketIsPublic=true
Supabase__SignedUrlExpiresInSeconds=604800
```

Security rule: never put `Supabase__ServiceRoleKey` in Vercel or frontend env vars.

## 4. Backend Deployment: Render

1. Push the repository to GitHub.
2. In Render, create a new Web Service.
3. Connect the GitHub repository.
4. Choose Docker.
5. Dockerfile path:

```text
src/EventMemory.Api/Dockerfile
```

6. Add env vars:

```text
ASPNETCORE_ENVIRONMENT=Production
DATABASE_URL=<supabase-postgres-url>
Storage__Provider=Supabase
Supabase__Url=https://<project-ref>.supabase.co
Supabase__ServiceRoleKey=<service-role-key>
Supabase__StorageBucket=event-memories
Supabase__StorageBucketIsPublic=true
Supabase__SignedUrlExpiresInSeconds=604800
Database__SkipMigrations=false
Frontend__BaseUrl=https://TEMP-UNTIL-VERCEL-URL
Api__BaseUrl=https://<render-api-url>
Cors__AllowedOriginsCsv=https://TEMP-UNTIL-VERCEL-URL
```

7. Deploy.
8. Copy the Render public URL.
9. Verify:

```powershell
curl https://<render-api-url>/api/health
```

Expected:

```json
{"status":"ok","service":"EventMemory.Api"}
```

## 5. Backend Deployment: Railway Alternative

1. Create Railway project.
2. Add service from GitHub repository.
3. Use Dockerfile deployment.
4. Dockerfile path:

```text
src/EventMemory.Api/Dockerfile
```

5. Add the same backend env vars as Render.
6. Deploy.
7. Verify:

```powershell
curl https://<railway-api-url>/api/health
```

## 6. Frontend Deployment: Vercel

1. In Vercel, create a new project.
2. Import the GitHub repository.
3. Set root directory:

```text
web/eventmemory-web
```

4. Framework: Next.js.
5. Env vars:

```text
NEXT_PUBLIC_API_BASE_URL=https://<backend-api-url>
NEXT_PUBLIC_WEB_BASE_URL=https://<vercel-url>
```

6. Deploy.
7. Copy the Vercel public URL.

## 7. Update Backend After Vercel URL Exists

In Render/Railway, update:

```text
Frontend__BaseUrl=https://<vercel-url>
Cors__AllowedOriginsCsv=https://<vercel-url>
Api__BaseUrl=https://<backend-api-url>
```

Redeploy backend.

Verify health again:

```powershell
curl https://<backend-api-url>/api/health
```

## 8. Public Phone Smoke Test

Use real deployed URLs, not localhost.

1. Open public landing page:

```text
https://<vercel-url>
```

2. Click `Create Event`.
3. Create event with any test details.
4. Confirm you land on host dashboard.
5. Confirm QR code appears.
6. Copy guest link or scan QR from phone.
7. On phone, open guest page.
8. Tap `Open Camera / Upload Photo`.
9. Take or choose a photo.
10. Confirm upload progress and success message.
11. Open gallery:

```text
https://<vercel-url>/events/{slug}/gallery
```

12. Confirm uploaded photo appears.
13. Open slideshow:

```text
https://<vercel-url>/events/{slug}/slideshow
```

14. Confirm uploaded photo appears.
15. Open guest wall:

```text
https://<vercel-url>/events/{slug}/wall
```

16. Submit a guest wish.
17. Confirm wish appears.
18. In Render/Railway, restart or redeploy backend.
19. Reopen gallery.
20. Confirm uploaded photo still appears.

## 9. Troubleshooting

### API health fails

Check backend env vars:

```text
DATABASE_URL
Storage__Provider
Supabase__Url
Supabase__ServiceRoleKey
Supabase__StorageBucket
```

Check backend logs for migration or Supabase errors.

### Frontend cannot call API

Check Vercel env:

```text
NEXT_PUBLIC_API_BASE_URL=https://<backend-api-url>
```

Check backend env:

```text
Cors__AllowedOriginsCsv=https://<vercel-url>
Frontend__BaseUrl=https://<vercel-url>
```

Then redeploy both services.

### Upload fails

Check:

```text
Storage__Provider=Supabase
Supabase__StorageBucket=event-memories
Supabase__ServiceRoleKey=<service-role-key>
Supabase__StorageBucketIsPublic=true
```

Confirm the bucket exists and is public.

### Photo uploads but does not show

Check browser console and API upload response.
If bucket is private, signed URL expiry may be the issue. For MVP test, use a public bucket.

## Final URLs To Record

```text
Frontend public URL:
Backend public URL:
API health URL:
Create event URL:
Demo event URL:
```
