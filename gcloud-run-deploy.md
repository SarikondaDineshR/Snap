# EventMemory API: Google Cloud Run Deployment

This guide deploys only the .NET 8 backend API to Google Cloud Run.

Keep using:

- Frontend: Vercel
- Database: Supabase PostgreSQL
- Storage: Supabase Storage bucket `event-memories`

Do not commit real secrets. Paste secrets only into Google Cloud Run environment variables or your local terminal session.

## 1. Create or Select a GCP Project

Open:

https://console.cloud.google.com/

Click the project selector in the top bar, then either:

- Click **New Project**, create a project such as `eventmemory-mvp`, and copy the **Project ID**
- Or select an existing project and copy its **Project ID**

Set these local variables in PowerShell:

```powershell
$PROJECT_ID="your-gcp-project-id"
$REGION="us-central1"
$SERVICE_NAME="eventmemory-api"
$REPOSITORY="eventmemory"
$IMAGE_NAME="eventmemory-api"
gcloud config set project $PROJECT_ID
```

## 2. Enable Required Google Cloud APIs

Open:

https://console.cloud.google.com/apis/library

Enable these APIs, or run:

```powershell
gcloud services enable run.googleapis.com
gcloud services enable artifactregistry.googleapis.com
gcloud services enable cloudbuild.googleapis.com
```

## 3. Create Artifact Registry Docker Repository

Open:

https://console.cloud.google.com/artifacts

Click:

1. **Create Repository**
2. Name: `eventmemory`
3. Format: **Docker**
4. Mode: **Standard**
5. Region: `us-central1`
6. Click **Create**

Or run:

```powershell
gcloud artifacts repositories create $REPOSITORY --repository-format=docker --location=$REGION --description="EventMemory Docker images"
```

Configure Docker auth:

```powershell
gcloud auth configure-docker "$REGION-docker.pkg.dev"
```

## 4. Build and Push Docker Image

From the repository root:

```powershell
$IMAGE="$REGION-docker.pkg.dev/$PROJECT_ID/$REPOSITORY/$IMAGE_NAME:latest"
docker build -f src/EventMemory.Api/Dockerfile -t $IMAGE .
docker push $IMAGE
```

## 5. Deploy to Cloud Run

Use Supabase values from your Supabase dashboard:

- `DATABASE_URL`: Supabase PostgreSQL connection string
- `Supabase__Url`: `https://tgixmajbyowappiprrzu.supabase.co`
- `Supabase__ServiceRoleKey`: Supabase service role key
- `Supabase__StorageBucket`: `event-memories`

For the first deployment, keep `Database__SkipMigrations=true` so health check can come up before migration work.

```powershell
$DATABASE_URL="postgresql://postgres.your-ref:your-password@aws-0-us-east-1.pooler.supabase.com:6543/postgres"
$SUPABASE_SERVICE_ROLE_KEY="paste-service-role-key-here"
$CORS_ORIGINS="http://localhost:3000,http://localhost:3001"

gcloud run deploy $SERVICE_NAME `
  --image $IMAGE `
  --region $REGION `
  --platform managed `
  --allow-unauthenticated `
  --port 8080 `
  --set-env-vars "ASPNETCORE_ENVIRONMENT=Production" `
  --set-env-vars 'ASPNETCORE_URLS=http://0.0.0.0:${PORT}' `
  --set-env-vars "DATABASE_URL=$DATABASE_URL" `
  --set-env-vars "Storage__Provider=Supabase" `
  --set-env-vars "Supabase__Url=https://tgixmajbyowappiprrzu.supabase.co" `
  --set-env-vars "Supabase__ServiceRoleKey=$SUPABASE_SERVICE_ROLE_KEY" `
  --set-env-vars "Supabase__StorageBucket=event-memories" `
  --set-env-vars "Supabase__StorageBucketIsPublic=true" `
  --set-env-vars "Supabase__SignedUrlExpiresInSeconds=604800" `
  --set-env-vars "Database__SkipMigrations=true" `
  --set-env-vars "^@^Cors__AllowedOriginsCsv=$CORS_ORIGINS"
```

Cloud Run prints a service URL after deployment. Copy it.

Example:

```text
https://eventmemory-api-abc123-uc.a.run.app
```

## 6. Test Health Check

```powershell
$API_URL="https://your-cloud-run-url"
curl "$API_URL/api/health"
```

Expected response:

```json
{
  "status": "ok",
  "service": "EventMemory.Api",
  "utc": "..."
}
```

## 7. Update CORS After Vercel Deploys

After Vercel gives you a frontend URL, update the backend CORS origins:

```powershell
$VERCEL_URL="https://your-vercel-app.vercel.app"
$CORS_ORIGINS="$VERCEL_URL,http://localhost:3000,http://localhost:3001"

gcloud run services update $SERVICE_NAME `
  --region $REGION `
  --set-env-vars "^@^Cors__AllowedOriginsCsv=$CORS_ORIGINS"
```

## 8. Run Migrations Later

This deployment starts with:

```text
Database__SkipMigrations=true
```

That is intentional for the first health check.

After health is confirmed, either run migrations from a trusted local machine against Supabase or temporarily deploy with:

```text
Database__SkipMigrations=false
```

Then return it to `true` after migrations and demo seed data have completed.

## 9. Useful Cloud Run Commands

View service URL:

```powershell
gcloud run services describe $SERVICE_NAME --region $REGION --format="value(status.url)"
```

View logs:

```powershell
gcloud run services logs read $SERVICE_NAME --region $REGION --limit 100
```

Update one environment variable:

```powershell
gcloud run services update $SERVICE_NAME --region $REGION --update-env-vars "Database__SkipMigrations=true"
```
