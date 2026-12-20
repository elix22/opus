#!/bin/bash
# Opus round trip through bindings/csharp/Opus.cs and a built library: ./roundtrip.sh <folder holding libopus.dylib / libopus.so / opus.dll>
set -e
D="$(cd "$(dirname "$0")" && pwd)"; LIB="$(cd "$1" && pwd)"
OUT="$D/roundtrip/bin/out"; dotnet build "$D/roundtrip/roundtrip.csproj" -c Release -o "$OUT" -nologo -clp:ErrorsOnly
cp "$LIB"/*opus* "$OUT/"
dotnet "$OUT/roundtrip.dll"
