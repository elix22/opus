#!/bin/bash
# Opus for Linux x64: ./build-opus-linux.sh [Release|Debug]  ->  libs/linux/X64/<release|debug>/libopus.so
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
BUILD_DIR="$OPUS_DIR/build-linux"
cmake -S "$OPUS_DIR" -B "$BUILD_DIR" "${OPUS_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE"
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target opus -j "$(nproc)"
SRC=$(find "$BUILD_DIR" -name "libopus.so*" -type f | head -1)
OUT="$OPUS_DIR/libs/linux/X64/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/libopus.so"; file "$OUT/libopus.so"
