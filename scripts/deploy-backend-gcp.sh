#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
source "$SCRIPT_DIR/common.sh"

require_cli gcloud
require_cli docker
require_env DATABASE_URL
require_env SUPABASE_SERVICE_ROLE_KEY

CURRENT_PROJECT="$(gcloud config get-value project 2>/dev/null || true)"
if [[ "$CURRENT_PROJECT" != "$GCP_PROJECT_ID" ]]; then
  echo "Current gcloud project is '$CURRENT_PROJECT'. Expected '$GCP_PROJECT_ID'." >&2
  echo "Run: gcloud config set project $GCP_PROJECT_ID" >&2
  exit 1
fi

IMAGE="$GCP_REGION-docker.pkg.dev/$GCP_PROJECT_ID/$ARTIFACT_REPOSITORY/$IMAGE_NAME:$(git rev-parse --short HEAD 2>/dev/null || date +%Y%m%d%H%M%S)"

echo "Enabling required GCP services..."
gcloud services enable run.googleapis.com artifactregistry.googleapis.com cloudbuild.googleapis.com --project "$GCP_PROJECT_ID"

if ! gcloud artifacts repositories describe "$ARTIFACT_REPOSITORY" --location "$GCP_REGION" --project "$GCP_PROJECT_ID" >/dev/null 2>&1; then
  echo "Creating Artifact Registry repository: $ARTIFACT_REPOSITORY"
  gcloud artifacts repositories create "$ARTIFACT_REPOSITORY" \
    --repository-format=docker \
    --location="$GCP_REGION" \
    --description="EventMemory Docker images" \
    --project "$GCP_PROJECT_ID"
fi

gcloud auth configure-docker "$GCP_REGION-docker.pkg.dev" --quiet

echo "Building backend image: $IMAGE"
docker build -f "$ROOT_DIR/$BACKEND_DOCKERFILE" -t "$IMAGE" "$ROOT_DIR"

echo "Pushing backend image..."
docker push "$IMAGE"

echo "Deploying backend to Cloud Run..."
gcloud run deploy "$CLOUD_RUN_SERVICE" \
  --project "$GCP_PROJECT_ID" \
  --image "$IMAGE" \
  --region "$GCP_REGION" \
  --platform managed \
  --allow-unauthenticated \
  --port 8080 \
  --set-env-vars "ASPNETCORE_ENVIRONMENT=Production" \
  --set-env-vars 'ASPNETCORE_URLS=http://0.0.0.0:${PORT}' \
  --set-env-vars "DATABASE_URL=$DATABASE_URL" \
  --set-env-vars "Storage__Provider=Supabase" \
  --set-env-vars "Supabase__Url=$SUPABASE_URL" \
  --set-env-vars "Supabase__ServiceRoleKey=$SUPABASE_SERVICE_ROLE_KEY" \
  --set-env-vars "Supabase__StorageBucket=$SUPABASE_STORAGE_BUCKET" \
  --set-env-vars "Supabase__StorageBucketIsPublic=$SUPABASE_STORAGE_BUCKET_IS_PUBLIC" \
  --set-env-vars "Supabase__SignedUrlExpiresInSeconds=$SUPABASE_SIGNED_URL_EXPIRES_IN_SECONDS" \
  --set-env-vars "Database__SkipMigrations=$DATABASE_SKIP_MIGRATIONS" \
  --set-env-vars "^@^Cors__AllowedOriginsCsv=$CORS_ALLOWED_ORIGINS_CSV"

BACKEND_URL="$(gcloud run services describe "$CLOUD_RUN_SERVICE" --project "$GCP_PROJECT_ID" --region "$GCP_REGION" --format='value(status.url)')"
echo "Backend deployed: $BACKEND_URL"

curl --fail --silent --show-error "$BACKEND_URL/api/health"
echo

