#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
source "$SCRIPT_DIR/common.sh"

require_cli gcloud
require_env DATABASE_URL
require_env SUPABASE_SERVICE_ROLE_KEY

echo "Updating Cloud Run environment for $CLOUD_RUN_SERVICE in $GCP_PROJECT_ID/$GCP_REGION"

gcloud run services update "$CLOUD_RUN_SERVICE" \
  --project "$GCP_PROJECT_ID" \
  --region "$GCP_REGION" \
  --update-env-vars "ASPNETCORE_ENVIRONMENT=Production" \
  --update-env-vars "DATABASE_URL=$DATABASE_URL" \
  --update-env-vars "Storage__Provider=Supabase" \
  --update-env-vars "Supabase__Url=$SUPABASE_URL" \
  --update-env-vars "Supabase__ServiceRoleKey=$SUPABASE_SERVICE_ROLE_KEY" \
  --update-env-vars "Supabase__StorageBucket=$SUPABASE_STORAGE_BUCKET" \
  --update-env-vars "Supabase__StorageBucketIsPublic=$SUPABASE_STORAGE_BUCKET_IS_PUBLIC" \
  --update-env-vars "Supabase__SignedUrlExpiresInSeconds=$SUPABASE_SIGNED_URL_EXPIRES_IN_SECONDS" \
  --update-env-vars "Database__SkipMigrations=$DATABASE_SKIP_MIGRATIONS" \
  --update-env-vars "^@^Cors__AllowedOriginsCsv=$CORS_ALLOWED_ORIGINS_CSV"

echo "Cloud Run environment updated."

