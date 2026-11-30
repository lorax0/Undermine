#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
unity="${UNITY:-$HOME/Unity/Hub/Editor/6000.3.29f1/Editor/Unity}"
project="${PROJECT:-lorax0/undermine}"
version="$(sed -n 's/^  bundleVersion: //p' "$root/Undermine/ProjectSettings/ProjectSettings.asset")"
build="$root/Undermine/Builds/WebGL"
zip="$root/Undermine/Builds/undermine-webgl.zip"

rm -rf "$build" "$zip"
"$unity" -batchmode -nographics -quit -projectPath "$root/Undermine" \
  -executeMethod Undermine.EditorTools.BuildScript.BuildWebGL -buildPath "$build" -logFile -

(cd "$build" && zip -qr "$zip" .)

glab api --method PUT --header "Content-Type: application/octet-stream" \
  "projects/${project//\//%2F}/packages/generic/undermine-webgl/$version/undermine-webgl.zip" \
  --input "$zip" >/dev/null

echo "uploaded undermine-webgl $version"
