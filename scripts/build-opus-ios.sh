#!/bin/bash
# Opus for iOS (device): ./build-opus-ios.sh [Release|Debug]  ->  libs/ios/<release|debug>/opus.framework
# Upstream's own OPUS_BUILD_FRAMEWORK makes the framework (loaded by the app as @rpath/opus.framework/opus).
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
BUILD_DIR="$OPUS_DIR/build-ios"
rm -rf "$BUILD_DIR"
cmake -S "$OPUS_DIR" -B "$BUILD_DIR" -G Xcode "${OPUS_CMAKE_COMMON[@]}" -DOPUS_BUILD_FRAMEWORK=ON -DCMAKE_BUILD_TYPE="$BUILD_TYPE" \
    -DCMAKE_SYSTEM_NAME=iOS -DCMAKE_OSX_ARCHITECTURES=arm64 -DCMAKE_OSX_DEPLOYMENT_TARGET=15.0 \
    -DCMAKE_XCODE_ATTRIBUTE_CODE_SIGNING_ALLOWED=NO -DCMAKE_XCODE_ATTRIBUTE_DEVELOPMENT_TEAM="" \
    -DCMAKE_XCODE_ATTRIBUTE_IPHONEOS_DEPLOYMENT_TARGET=15.0
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target opus
# Upstream names it Opus.framework/Opus; the bindings (as every Sokol.NET plugin) load @rpath/opus.framework/opus.
FW=$(find "$BUILD_DIR" -name "Opus.framework" -type d -path "*iphoneos*" | head -1)
[ -n "$FW" ] || { echo "Opus.framework not found"; exit 1; }
OUT="$OPUS_DIR/libs/ios/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; rm -rf "$OUT/opus.framework"; cp -R "$FW" "$OUT/opus.framework"
F="$OUT/opus.framework"; mv "$F/Opus" "$F/opus.tmp" && mv "$F/opus.tmp" "$F/opus"
install_name_tool -id "@rpath/opus.framework/opus" "$F/opus"
/usr/libexec/PlistBuddy -c "Set :CFBundleExecutable opus" "$F/Info.plist"
# MinimumOSVersion is required by the App Store.
/usr/libexec/PlistBuddy -c "Set :MinimumOSVersion 15.0" "$F/Info.plist" 2>/dev/null || /usr/libexec/PlistBuddy -c "Add :MinimumOSVersion string 15.0" "$F/Info.plist"
file "$F/opus"; otool -D "$F/opus" | tail -1
