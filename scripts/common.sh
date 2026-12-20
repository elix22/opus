# Shared settings for the Opus library builds (sourced by build-opus-*.sh).
OPUS_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OPUS_CMAKE_COMMON=(
    -DOPUS_BUILD_SHARED_LIBRARY=ON
    -DOPUS_BUILD_TESTING=OFF
    -DOPUS_BUILD_PROGRAMS=OFF
    -DOPUS_INSTALL_PKG_CONFIG_MODULE=OFF
    -DOPUS_INSTALL_CMAKE_CONFIG_MODULE=OFF
    -DCMAKE_PLATFORM_NO_VERSIONED_SONAME=ON
)
lower() { echo "$1" | tr '[:upper:]' '[:lower:]'; }
