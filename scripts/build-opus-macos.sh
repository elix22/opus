#!/bin/bash
# Opus for macOS: ./build-opus-macos.sh [arm64|x86_64] [Release|Debug]  ->  libs/macos/<arm64|X64>/<release|debug>/libopus.dylib
set -e
source "$(dirname "$0")/common.sh"
ARCH="${1:-arm64}"; BUILD_TYPE="${2:-Release}"
ARCH_DIR="$ARCH"; [ "$ARCH" = "x86_64" ] && ARCH_DIR="X64"
BUILD_DIR="$OPUS_DIR/build-macos-$ARCH"
cmake -S "$OPUS_DIR" -B "$BUILD_DIR" "${OPUS_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" \
    -DCMAKE_OSX_ARCHITECTURES="$ARCH" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target opus -j 8
SRC=$(find "$BUILD_DIR" -name "libopus*.dylib" -type f | head -1)
OUT="$OPUS_DIR/libs/macos/$ARCH_DIR/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; rm -f "$OUT"/libopus*.dylib
cp "$SRC" "$OUT/libopus.dylib"
install_name_tool -id "@loader_path/libopus.dylib" "$OUT/libopus.dylib"
codesign --force --sign - "$OUT/libopus.dylib"
file "$OUT/libopus.dylib"
