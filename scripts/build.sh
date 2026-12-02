#!/usr/bin/env bash
# Regenerates the embedded page and compile-checks the mod against the game's own DLLs.
# The game compiles the .cs files itself at launch; this check only catches errors early.
#
#   ./scripts/build.sh            # uses the default Steam install path on macOS
#   QUD_MANAGED=/path/to/Managed ./scripts/build.sh
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
MOD="$ROOT/mod/QudRepTracker"

python3 "$ROOT/scripts/make_page_cs.py" "$ROOT/page/index.html" "$MOD/RepTrackerPage.cs"
echo "Regenerated RepTrackerPage.cs from page/index.html"

MANAGED="${QUD_MANAGED:-$HOME/Library/Application Support/Steam/steamapps/common/Caves of Qud/CoQ.app/Contents/Resources/Data/Managed}"
if [ ! -f "$MANAGED/Assembly-CSharp.dll" ]; then
  echo "Skipping compile check: Assembly-CSharp.dll not found in $MANAGED (set QUD_MANAGED)." >&2
  exit 0
fi
if ! command -v dotnet >/dev/null 2>&1; then
  echo "Skipping compile check: dotnet SDK not installed (brew install --cask dotnet-sdk)." >&2
  exit 0
fi
SDK_LINE="$(dotnet --list-sdks | tail -1)"                 # e.g. 8.0.404 [/usr/local/share/dotnet/sdk]
SDK_VER="${SDK_LINE%% *}"; SDK_DIR="${SDK_LINE#*[}"; SDK_DIR="${SDK_DIR%]}"
CSC="$SDK_DIR/$SDK_VER/Roslyn/bincore/csc.dll"
mkdir -p "$ROOT/.build"
refs=()
for dll in mscorlib netstandard System System.Core System.Runtime Assembly-CSharp UnityEngine UnityEngine.CoreModule; do
  refs+=("-r:$MANAGED/$dll.dll")
done
# C# 9: the version the game's compiler accepts (Caves of Qud wiki, C# Scripting page).
rm -f "$ROOT/.build/RepTracker.dll"
set +e
out="$(dotnet "$CSC" -nologo -noconfig -nostdlib+ -langversion:9 -target:library \
  -out:"$ROOT/.build/RepTracker.dll" "${refs[@]}" "$MOD/RepTracker.cs" "$MOD/RepTrackerPage.cs" 2>&1)"
status=$?
set -e
printf '%s\n' "$out" | grep -v -E "CS1701|CS1702|^$" || true
if [ $status -ne 0 ]; then echo "Compile check FAILED." >&2; exit $status; fi
echo "Compile check passed."
