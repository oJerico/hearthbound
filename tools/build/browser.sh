#!/usr/bin/env bash
# Generate a static Pages artifact. Keep revision and build number in the entry page.
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/../.."
rev=$(git rev-parse HEAD)
number=${GITHUB_RUN_NUMBER:-local}
if [[ -n "${GITHUB_RUN_NUMBER:-}" ]]; then
  [[ "$number" =~ ^[0-9]+$ && "$rev" == "$GITHUB_SHA" ]]
  [[ "$(dotnet --version)" == 10.0.405 ]]
fi
out="$PWD/build/browser"
# Start clean, so files from an earlier build never ride along.
rm -rf "$out"
dotnet publish browser -c Release -o "$out" --nologo -v quiet
# The source link follows the repository's own name, so renaming the repository needs no change here.
repo=${GITHUB_REPOSITORY:-oJerico/inherit-the-winter}
sed -e "s/BUILD_NUMBER/$number/g" -e "s/SHORT_SHA/${rev:0:7}/g" -e "s/REVISION/$rev/g" -e "s|REPOSITORY|$repo|g" \
  browser/index.html > "$out/wwwroot/index.html"
echo "Built $number from $rev in $out/wwwroot"
