#!/bin/bash
# Opus for the web (static, linked into the .NET WebAssembly app): ./build-opus-web.sh [Release|Debug]
#   ->  libs/emscripten/x86/<release|debug>/opus.a
# Needs emcmake on PATH (CI: setup-emsdk 3.1.56, the version .NET 10's WebAssembly runtime uses). No threads, no SIMD.
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
command -v emcmake > /dev/null || { echo "emcmake not on PATH (source emsdk_env.sh)"; exit 1; }
BUILD_DIR="$OPUS_DIR/build-emscripten"
emcmake cmake -S "$OPUS_DIR" -B "$BUILD_DIR" -DOPUS_BUILD_SHARED_LIBRARY=OFF -DBUILD_SHARED_LIBS=OFF -DOPUS_BUILD_TESTING=OFF \
    -DOPUS_BUILD_PROGRAMS=OFF -DOPUS_INSTALL_PKG_CONFIG_MODULE=OFF -DOPUS_INSTALL_CMAKE_CONFIG_MODULE=OFF \
    -DOPUS_DISABLE_INTRINSICS=ON -DOPUS_STACK_PROTECTOR=OFF -DCMAKE_BUILD_TYPE="$BUILD_TYPE"
cmake --build "$BUILD_DIR" --target opus -j 8
SRC=$(find "$BUILD_DIR" -name "libopus.a" -type f | head -1)
OUT="$OPUS_DIR/libs/emscripten/x86/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/opus.a"; ls -l "$OUT/opus.a"
