#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

GCP_PROJECT_ID="${GCP_PROJECT_ID:-moneymoindai}"
GCP_REGION="${GCP_REGION:-us-central1}"
CLOUD_RUN_SERVICE="${CLOUD_RUN_SERVICE:-eventmemory-api}"
ARTIFACT_REPOSITORY="${ARTIFACT_REPOSITORY:-eventmemory}"
IMAGE_NAME="${IMAGE_NAME:-eventmemory-api}"
BACKEND_DOCKERFILE="${BACKEND_DOCKERFILE:-src/EventMemory.Api/Dockerfile}"
FRONTEND_ROOT="${FRONTEND_ROOT:-web/eventmemory-web}"

BACKEND_URL="${BACKEND_URL:-https://eventmemory-api-7428391256-uc.a.run.app}"
FRONTEND_URL="${FRONTEND_URL:-${NEXT_PUBLIC_WEB_BASE_URL:-https://snap-ctul-umber.vercel.app}}"
NEXT_PUBLIC_API_BASE_URL="${NEXT_PUBLIC_API_BASE_URL:-$BACKEND_URL}"
NEXT_PUBLIC_WEB_BASE_URL="${NEXT_PUBLIC_WEB_BASE_URL:-$FRONTEND_URL}"

SUPABASE_URL="${SUPABASE_URL:-https://tgixmajbyowappiprrzu.supabase.co}"
SUPABASE_STORAGE_BUCKET="${SUPABASE_STORAGE_BUCKET:-event-memories}"
SUPABASE_STORAGE_BUCKET_IS_PUBLIC="${SUPABASE_STORAGE_BUCKET_IS_PUBLIC:-true}"
SUPABASE_SIGNED_URL_EXPIRES_IN_SECONDS="${SUPABASE_SIGNED_URL_EXPIRES_IN_SECONDS:-604800}"
DATABASE_SKIP_MIGRATIONS="${DATABASE_SKIP_MIGRATIONS:-true}"
CORS_ALLOWED_ORIGINS_CSV="${CORS_ALLOWED_ORIGINS_CSV:-$FRONTEND_URL,http://localhost:3000,http://localhost:3001}"

require_cli() {
  local name="$1"
  if ! command -v "$name" >/dev/null 2>&1; then
    echo "Missing required CLI: $name" >&2
    exit 1
  fi
}

require_env() {
  local name="$1"
  if [[ -z "${!name:-}" ]]; then
    echo "Missing required environment variable: $name" >&2
    exit 1
  fi
}

print_urls() {
  echo
  echo "Final URLs"
  echo "Website: $FRONTEND_URL"
  echo "Backend API: $BACKEND_URL"
  echo "Create event: $FRONTEND_URL/create-event"
  echo "Demo guest: $FRONTEND_URL/events/ramesh-geeta-wedding"
  echo "Gallery: $FRONTEND_URL/events/ramesh-geeta-wedding/gallery"
  echo "Slideshow: $FRONTEND_URL/events/ramesh-geeta-wedding/slideshow"
}

