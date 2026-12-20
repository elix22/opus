#!/bin/bash
# Build every Opus library this machine can (CI builds them all: .github/workflows/build-libs.yml).
set -e
D="$(dirname "$0")"
case "$(uname -s)" in
    Darwin*) "$D/build-opus-macos.sh" arm64; "$D/build-opus-macos.sh" x86_64; "$D/build-opus-ios.sh" ;;
    Linux*)  "$D/build-opus-linux.sh" ;;
esac
if [ -n "$ANDROID_NDK$ANDROID_NDK_HOME" ]; then "$D/build-opus-android-all.sh"; fi
if command -v emcmake > /dev/null; then "$D/build-opus-web.sh"; fi
