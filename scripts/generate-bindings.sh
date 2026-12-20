#!/bin/bash
# Regenerate bindings/csharp/Opus.cs and sokol/opus_csharp_internal_wrappers.h (needs python3 + clang).
set -e
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
python3 "$DIR/sokol/bindgen/gen_opus.py" 2>&1 | grep -v "^Checking override\|^Applying override"
rm -rf "$DIR/sokol/bindgen/__pycache__" "$DIR"/sokol/bindgen/*.json
