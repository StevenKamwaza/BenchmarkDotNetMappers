#!/usr/bin/env bash
# Finds every generally available .NET release from .NET 8 upwards.
# Writes BenchmarkFrameworks and LATEST_FRAMEWORK to GITHUB_ENV when that file is set,
# and prints the SDK list (one "x.y.x" channel per line) to stdout.
set -euo pipefail

channels=$(curl -fsSL --retry 3 https://raw.githubusercontent.com/dotnet/core/main/release-notes/releases-index.json \
  | jq -r '[."releases-index"[]
      | select(."support-phase" | IN("active", "maintenance", "eol"))
      | ."channel-version"
      | select((split(".")[0] | tonumber) >= 8)]
    | sort_by(split(".") | map(tonumber))
    | .[]')
test -n "$channels"

frameworks=$(echo "$channels" | sed 's/^/net/' | paste -sd ';' -)
echo "Frameworks: $frameworks" >&2

if [ -n "${GITHUB_ENV:-}" ]; then
  echo "BenchmarkFrameworks=$frameworks" >> "$GITHUB_ENV"
  echo "LATEST_FRAMEWORK=net$(echo "$channels" | tail -n 1)" >> "$GITHUB_ENV"
fi

echo "$channels" | sed 's/$/.x/'
