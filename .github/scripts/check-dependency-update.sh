#!/usr/bin/env bash
# Gates a Dependabot (or other dependency) update before it is allowed to merge.
# 1. Code inspection: only expected dependency files may change.
# 2. Security: no known vulnerable NuGet packages, and no new high/critical alerts.
# 3. Compatibility: the project builds, every mapper still matches hand-written output,
#    and the benchmarks still start on every measured framework.
set -euo pipefail

base_ref=${1:-origin/master}
repo_root=$(git rev-parse --show-toplevel)
cd "$repo_root"

if ! git rev-parse --verify "$base_ref" >/dev/null 2>&1; then
  git fetch origin master
  base_ref=origin/master
fi

echo "== Code inspection =="
mapfile -t changed < <(git diff --name-only "$base_ref"...HEAD)
if [ "${#changed[@]}" -eq 0 ]; then
  echo "No files changed against $base_ref."
  exit 1
fi

unexpected=()
for file in "${changed[@]}"; do
  case "$file" in
    TwinifyBenchmarks.csproj|TwinifyBenchmarks.slnx|.github/dependabot.yml) ;;
    .github/workflows/*|.github/actions/*) ;;
    *) unexpected+=("$file") ;;
  esac
done

printf 'Changed files:\n'
printf '  %s\n' "${changed[@]}"

if [ "${#unexpected[@]}" -ne 0 ]; then
  echo "Unexpected files in a dependency update:"
  printf '  %s\n' "${unexpected[@]}"
  exit 1
fi

if git diff --name-only "$base_ref"...HEAD | grep -Eq '\.cs$'; then
  echo "C# source changed; this needs a manual review."
  exit 1
fi

echo "== Security check =="
dotnet restore TwinifyBenchmarks.csproj

vuln_file=$(mktemp)
dotnet list TwinifyBenchmarks.csproj package --vulnerable --include-transitive --format json > "$vuln_file"
cat "$vuln_file"

python3 - "$vuln_file" <<'PY'
import json, sys

with open(sys.argv[1], encoding="utf-8") as handle:
    raw = handle.read()

start = raw.find("{")
if start < 0:
    raise SystemExit("dotnet list package --vulnerable did not return JSON.")

data = json.loads(raw[start:])
found = []
for project in data.get("projects", []):
    for framework in project.get("frameworks", []) or []:
        for bucket in ("topLevelPackages", "transitivePackages"):
            for package in framework.get(bucket, []) or []:
                for vuln in package.get("vulnerabilities", []) or []:
                    found.append(
                        f"{package.get('id')} {package.get('resolvedVersion')} "
                        f"{vuln.get('severity')} {vuln.get('advisoryurl')}"
                    )

if found:
    print("Vulnerable packages:")
    print("\n".join(found))
    raise SystemExit(1)

print("No known vulnerable NuGet packages.")
PY

if [ -n "${GITHUB_REPOSITORY:-}" ] && [ -n "${GH_TOKEN:-}${GITHUB_TOKEN:-}" ]; then
  export GH_TOKEN=${GH_TOKEN:-$GITHUB_TOKEN}
  alerts_file=$(mktemp)
  if gh api "repos/${GITHUB_REPOSITORY}/dependabot/alerts?state=open&per_page=100" > "$alerts_file" 2>/dev/null; then
    python3 - "$alerts_file" <<'PY'
import json, sys

with open(sys.argv[1], encoding="utf-8") as handle:
    alerts = json.load(handle)

blocking = []
for alert in alerts:
    severity = (alert.get("security_advisory") or {}).get("severity", "").lower()
    package = ((alert.get("dependency") or {}).get("package") or {}).get("name")
    if severity in {"high", "critical"}:
        blocking.append(f"{package}: {severity} {alert.get('html_url')}")

if blocking:
    print("Open high or critical Dependabot alerts:")
    print("\n".join(blocking))
    raise SystemExit(1)

print(f"Dependabot alerts checked: {len(alerts)} open, none high or critical.")
PY
  else
    echo "Dependabot alerts API was not available; NuGet vulnerability scan still ran."
  fi
fi

echo "== Compatibility check =="
if [ -z "${BenchmarkFrameworks:-}" ] || [ -z "${LATEST_FRAMEWORK:-}" ]; then
  echo "BenchmarkFrameworks and LATEST_FRAMEWORK must be set by setup-frameworks."
  exit 1
fi

dotnet build TwinifyBenchmarks.csproj -c Release

IFS=';' read -ra frameworks <<< "$BenchmarkFrameworks"
for framework in "${frameworks[@]}"; do
  echo "== verify $framework"
  dotnet run -c Release -f "$framework" --no-build -- verify
done

dotnet run -c Release -f "$LATEST_FRAMEWORK" --no-build -- --job Dry
echo "Dependency update passed inspection, security, and compatibility checks."
