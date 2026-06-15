# Deployment Automation

This project now has repeatable deployment scripts and a manual GitHub Actions workflow.

The automation does not add product features. It deploys the existing MVP.

## Current Public URLs

- Backend API: `https://eventmemory-api-7428391256-uc.a.run.app`
- Frontend: `https://snap-ctul-umber.vercel.app`
- Create event: `https://snap-ctul-umber.vercel.app/create-event`
- Demo guest: `https://snap-ctul-umber.vercel.app/events/ramesh-geeta-wedding`
- Gallery: `https://snap-ctul-umber.vercel.app/events/ramesh-geeta-wedding/gallery`
- Slideshow: `https://snap-ctul-umber.vercel.app/events/ramesh-geeta-wedding/slideshow`

## Scripts

- `scripts/deploy-backend-gcp.sh`: builds Docker image, pushes to Artifact Registry, deploys Cloud Run, applies backend env vars, tests `/api/health`.
- `scripts/deploy-frontend-vercel.sh`: installs frontend dependencies and deploys Vercel production with the public Next.js env vars.
- `scripts/update-cloudrun-env.sh`: reapplies Cloud Run env vars and CORS.
- `scripts/smoke-test.sh`: tests backend health, event creation, frontend homepage, and `/create-event`.
- `scripts/deploy-all.sh`: runs the full deployment sequence.

## GitHub Secrets To Add

Open:

`https://github.com/SarikondaDineshR/Snap/settings/secrets/actions`

Click **New repository secret** and add:

| Secret | Value |
|---|---|
| `GCP_PROJECT_ID` | `moneymoindai` |
| `GCP_REGION` | `us-central1` |
| `GCP_SA_KEY` | Full JSON key for a GCP service account allowed to deploy Cloud Run and push Artifact Registry images |
| `DATABASE_URL` | Supabase PostgreSQL connection string |
| `SUPABASE_SERVICE_ROLE_KEY` | Supabase service role key |
| `SUPABASE_URL` | `https://tgixmajbyowappiprrzu.supabase.co` |
| `SUPABASE_STORAGE_BUCKET` | `event-memories` |
| `VERCEL_TOKEN` | Vercel account token |
| `VERCEL_ORG_ID` | Vercel team/user org ID |
| `VERCEL_PROJECT_ID` | Vercel project ID for `eventmemory-web` |
| `NEXT_PUBLIC_API_BASE_URL` | `https://eventmemory-api-7428391256-uc.a.run.app` |
| `NEXT_PUBLIC_WEB_BASE_URL` | `https://snap-ctul-umber.vercel.app` |

Never add `DATABASE_URL` or `SUPABASE_SERVICE_ROLE_KEY` to frontend/Vercel public env vars.

## Where To Get Secrets

### Supabase

Open your Supabase project.

- `DATABASE_URL`: **Project Settings** -> **Database** -> **Connection string**
- `SUPABASE_SERVICE_ROLE_KEY`: **Project Settings** -> **API** -> **service_role key**
- `SUPABASE_URL`: **Project Settings** -> **API** -> **Project URL**
- `SUPABASE_STORAGE_BUCKET`: **Storage** -> bucket name, currently `event-memories`

### Vercel

Open the Vercel project.

- `VERCEL_TOKEN`: **Account Settings** -> **Tokens**
- `VERCEL_ORG_ID` and `VERCEL_PROJECT_ID`: project **Settings** -> **General**, or run `vercel project ls` / inspect `.vercel/project.json` after linking locally

### Google Cloud

Create a service account with permissions for:

- Cloud Run Admin
- Artifact Registry Writer
- Service Account User

Then create a JSON key and save the full JSON as `GCP_SA_KEY`.

## Run Full Deployment Locally

Use Git Bash, WSL, Linux, macOS, or Google Cloud Shell.

```bash
export GCP_PROJECT_ID="moneymoindai"
export GCP_REGION="us-central1"
export DATABASE_URL="paste-supabase-database-url"
export SUPABASE_SERVICE_ROLE_KEY="paste-supabase-service-role-key"
export SUPABASE_URL="https://tgixmajbyowappiprrzu.supabase.co"
export SUPABASE_STORAGE_BUCKET="event-memories"
export NEXT_PUBLIC_API_BASE_URL="https://eventmemory-api-7428391256-uc.a.run.app"
export NEXT_PUBLIC_WEB_BASE_URL="https://snap-ctul-umber.vercel.app"
export BACKEND_URL="$NEXT_PUBLIC_API_BASE_URL"
export FRONTEND_URL="$NEXT_PUBLIC_WEB_BASE_URL"
export VERCEL_TOKEN="paste-vercel-token-if-not-logged-in"

gcloud config set project moneymoindai
bash scripts/deploy-all.sh
```

## Run Smoke Test Only

```bash
export BACKEND_URL="https://eventmemory-api-7428391256-uc.a.run.app"
export FRONTEND_URL="https://snap-ctul-umber.vercel.app"
bash scripts/smoke-test.sh
```

## Trigger GitHub Actions Deployment

Open:

`https://github.com/SarikondaDineshR/Snap/actions/workflows/deploy-all.yml`

Click:

1. **Run workflow**
2. Branch: `main`
3. **Run workflow**

The workflow prints the final URLs in the smoke test output.

## Notes

- `Database__SkipMigrations=true` is kept for normal deployments.
- If Supabase schema is missing, run migrations separately or temporarily deploy with `DATABASE_SKIP_MIGRATIONS=false`.
- CORS is applied as:
  `https://snap-ctul-umber.vercel.app,http://localhost:3000,http://localhost:3001`
- The scripts do not print database URLs or Supabase service role keys.

