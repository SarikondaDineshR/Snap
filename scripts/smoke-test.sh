#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
source "$SCRIPT_DIR/common.sh"

require_cli curl

echo "Smoke test: backend health"
curl --fail --silent --show-error "$BACKEND_URL/api/health"
echo

echo "Smoke test: create event API"
EVENT_NAME="Smoke Test Event $(date +%Y%m%d%H%M%S)"
curl --fail --silent --show-error -X POST "$BACKEND_URL/api/events" \
  -H "Content-Type: application/json" \
  -d "{
    \"name\": \"$EVENT_NAME\",
    \"hostName\": \"Deployment Smoke Test\",
    \"eventDate\": \"2026-06-16\",
    \"location\": \"Cloud Run\",
    \"description\": \"Automated smoke test\"
  }"
echo

echo "Smoke test: frontend homepage"
curl --fail --silent --show-error --location "$FRONTEND_URL" >/dev/null
echo "OK $FRONTEND_URL"

echo "Smoke test: create event page"
curl --fail --silent --show-error --location "$FRONTEND_URL/create-event" >/dev/null
echo "OK $FRONTEND_URL/create-event"

print_urls

