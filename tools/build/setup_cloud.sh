#!/usr/bin/env bash
# Sets up a cloud workspace to compile and test Inherit the Winter's simulation without nuget.org.
# Carried over from Hollow Ground (oJerico/hollow-ground, tools/build/setup_cloud.sh) and cut down to what
# Step 0 needs: the .NET 10 SDK. Godot and the Windows export pieces stay in Hollow Ground until Step 1.
#
#   bash tools/build/setup_cloud.sh
#
# Safe to run more than once, and safe where a .NET 10 SDK is already installed (Codex): it then changes nothing.
# It never touches NuGet settings, so a workspace that can reach nuget.org keeps reaching it.
set -euo pipefail
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

has_sdk_10() { command -v dotnet >/dev/null && dotnet --list-sdks 2>/dev/null | grep -q '^10\.0\.'; }

echo "1/2 .NET 10 SDK"
if has_sdk_10; then
  echo "    already installed"
else
  # Ubuntu's own package store carries it, and the cloud can reach that store. Microsoft's download sites are blocked.
  SUDO=""; [ "$(id -u)" -eq 0 ] || SUDO="sudo"
  $SUDO apt-get update -qq
  DEBIAN_FRONTEND=noninteractive $SUDO apt-get install -y -qq dotnet-sdk-10.0 >/dev/null
fi

echo "2/2 Check the SDK satisfies global.json"
cd "$(dirname "${BASH_SOURCE[0]}")/../.."
dotnet --version >/dev/null || { echo "FAILED: no .NET SDK matches global.json"; dotnet --list-sdks; exit 1; }
echo "Ready: .NET SDK $(dotnet --version)"
