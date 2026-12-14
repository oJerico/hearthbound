#!/usr/bin/env bash
# Everything that must pass before a revision is handed over: build the simulation and its tests, then run the tests.
# Carried over from Hollow Ground's tools/build/check.sh. Step 0 has no Godot game, so the game checks stay there.
#
#   bash tools/build/check.sh            build, then run every test
#   bash tools/build/check.sh Smoke      build, then run only the tests whose name contains "Smoke"
#
# Exits with 0 only when the build is clean and every test that ran passed. GitHub runs this on every push.
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/../.."
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

echo "== .NET SDK $(dotnet --version)"

echo "== build the simulation and its tests"
# Warnings are errors in both projects, so a clean build has neither. A failed build stops here,
# so an old copy of the tests is never run by mistake.
if ! build_output="$(dotnet build sim-tests -c Release -v quiet --nologo 2>&1)"; then
  echo "$build_output" | grep -E "error|warning" || echo "$build_output"
  echo "FAILED: the build"
  exit 1
fi
echo "clean"

echo "== tests"
# The runner has no time limit of its own, so a test stuck in a loop is stopped here after five minutes.
if ! timeout 300 dotnet sim-tests/bin/Release/net10.0/InheritTheWinter.SimTests.dll "$@"; then
  echo "FAILED: the tests (a stop after 300 seconds means a test never finished)"
  exit 1
fi
