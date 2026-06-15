#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
source "$SCRIPT_DIR/common.sh"

require_cli gcloud
require_cli docker
require_cli vercel
require_cli npm
require_cli curl

require_env DATABASE_URL
require_env SUPABASE_SERVICE_ROLE_KEY

CURRENT_PROJECT="$(gcloud config get-value project 2>/dev/null || true)"
if [[ "$CURRENT_PROJECT" != "$GCP_PROJECT_ID" ]]; then
  echo "Current gcloud project is '$CURRENT_PROJECT'. Expected '$GCP_PROJECT_ID'." >&2
  echo "Run: gcloud config set project $GCP_PROJECT_ID" >&2
  exit 1
fi

"$SCRIPT_DIR/deploy-backend-gcp.sh"
"$SCRIPT_DIR/deploy-frontend-vercel.sh"
"$SCRIPT_DIR/update-cloudrun-env.sh"
"$SCRIPT_DIR/smoke-test.sh"

print_urls

