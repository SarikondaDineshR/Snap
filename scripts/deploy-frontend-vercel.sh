#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
source "$SCRIPT_DIR/common.sh"

require_cli npm
require_cli vercel

cd "$ROOT_DIR/$FRONTEND_ROOT"

if [[ -n "${VERCEL_ORG_ID:-}" && -n "${VERCEL_PROJECT_ID:-}" ]]; then
  mkdir -p .vercel
  printf '{\n  "orgId": "%s",\n  "projectId": "%s"\n}\n' "$VERCEL_ORG_ID" "$VERCEL_PROJECT_ID" > .vercel/project.json
fi

echo "Installing frontend dependencies..."
npm install

VERCEL_ARGS=(--prod --yes)
if [[ -n "${VERCEL_TOKEN:-}" ]]; then
  VERCEL_ARGS+=(--token "$VERCEL_TOKEN")
fi

echo "Deploying frontend to Vercel production..."
DEPLOY_OUTPUT="$(vercel deploy "${VERCEL_ARGS[@]}" \
  --build-env "NEXT_PUBLIC_API_BASE_URL=$NEXT_PUBLIC_API_BASE_URL" \
  --build-env "NEXT_PUBLIC_WEB_BASE_URL=$NEXT_PUBLIC_WEB_BASE_URL" \
  --env "NEXT_PUBLIC_API_BASE_URL=$NEXT_PUBLIC_API_BASE_URL" \
  --env "NEXT_PUBLIC_WEB_BASE_URL=$NEXT_PUBLIC_WEB_BASE_URL")"

echo "$DEPLOY_OUTPUT"

DEPLOYED_URL="$(printf '%s\n' "$DEPLOY_OUTPUT" | grep -Eo 'https://[^ ]+\.vercel\.app' | tail -n 1 || true)"
if [[ -n "$DEPLOYED_URL" ]]; then
  echo "Frontend deployed: $DEPLOYED_URL"
else
  echo "Frontend deployed. Could not parse Vercel URL from output; using configured URL: $FRONTEND_URL"
fi
