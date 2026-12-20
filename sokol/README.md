# Opus for Sokol.NET

This branch (`sokol-dev`) is upstream Opus (github.com/xiph/opus, release **v1.6.1**; `main` here mirrors upstream) plus
what Sokol.NET needs: C# bindings, libraries for every platform, and the checks that keep both honest. Upstream files are
touched in one small, guarded place (`CMakeLists.txt`: the extension file below is compiled in when it exists), so
upstream merges stay easy. Upstream's own options do the rest: `OPUS_BUILD_SHARED_LIBRARY` (exports only the API,
hidden visibility / `DLL_EXPORT`) and `OPUS_BUILD_FRAMEWORK` (the iOS framework).

| Path | What |
|---|---|
| `bindings/csharp/Opus.cs` | the generated C# bindings (namespace `Sokol`, class `Opus`, library `opus`), with the `OPUS_*` constants of `opus_defines.h` |
| `sokol/opus_sokol.h` | fixed-signature forms of the variadic ctl calls: `opus_encoder_ctl_set / _get / _reset`, the same for the decoder |
| `sokol/opus_csharp_extension.c` | compiles those into the library (and the generated web wrappers, none today) |
| `sokol/opus_csharp_internal_wrappers.h` | generated: the web build cannot return structs by value through P/Invoke (Opus returns none) |
| `sokol/bindgen/` | `gen_csharp.py`, `gen_ir.py`, `gen_util.py` = copies of the public Sokol.NET generator; `gen_opus.py` = everything Opus-specific |
| `scripts/` | `generate-bindings.sh`, `build-opus-<platform>` (macOS, iOS, Android, Linux, Windows, web), `build-all.sh` |
| `sokol/checks/` | `exportcheck.py` (every C# entry point exported by a built library), `roundtrip.sh` (encode + decode through the bindings) |
| `libs/` | committed by CI only (`.github/workflows/build-libs.yml`), never by hand |
| `.github/workflows/generate-bindings.yml` | run by hand (Actions tab): regenerates the bindings, commits them, starts `build-libs.yml` |

## Libraries

| Platform | File |
|---|---|
| macOS | `libs/macos/{arm64,X64}/release/libopus.dylib` |
| iOS | `libs/ios/release/opus.framework` (`@rpath/opus.framework/opus`, MinimumOSVersion 15.0) |
| Android | `libs/android/{arm64-v8a,armeabi-v7a,x86_64}/release/libopus.so` (16 KB aligned, SONAME `libopus.so`) |
| Linux | `libs/linux/X64/release/libopus.so` |
| Windows | `libs/windows/x64/release/opus.dll` |
| Web | `libs/emscripten/x86/release/opus.a` (static; emsdk 3.1.56, no threads, no intrinsics) |

## Use from C#

```csharp
using static Sokol.Opus;
int err = 0;
IntPtr enc = opus_encoder_create(48000, 1, OPUS_APPLICATION_AUDIO, ref err);
opus_encoder_ctl_set(enc, OPUS_SET_BITRATE_REQUEST, 48000);
int n = opus_encode_float(enc, pcm, 960, packet, packet.Length);   // 20 ms at 48 kHz
IntPtr dec = opus_decoder_create(48000, 1, ref err);
int m = opus_decode_float(dec, packet, n, output, 960, 0);
```

Opus works at 8, 12, 16, 24 or 48 kHz; resample 44.1 kHz sound before encoding.

## Regenerate the bindings

```bash
./scripts/generate-bindings.sh                                   # python3 + clang
./scripts/build-opus-macos.sh arm64                              # a local build, for the checks only (CI commits libs/)
python3 sokol/checks/exportcheck.py libs/macos/arm64/release/libopus.dylib
bash sokol/checks/roundtrip.sh libs/macos/arm64/release
```

Not bound: the variadic `opus_encoder_ctl` / `opus_decoder_ctl` / `opus_dred_decoder_ctl` (C# cannot call a variadic C
function portably: on Apple arm64 the variadic arguments go on the stack; use the `_set / _get / _reset` forms) and
`opus_packet_parse` (an array-of-pointers parameter). DRED, OSCE and the other neural extras are off (upstream's
default), so the `opus_dred_*` calls return `OPUS_UNIMPLEMENTED`.

## Updating from upstream

```bash
git fetch upstream --tags && git checkout main && git merge --ff-only upstream/main && git push origin main
git checkout sokol-dev && git merge <new release tag>     # conflicts only in the guarded CMakeLists.txt lines
./scripts/generate-bindings.sh                            # then push; CI rebuilds libs/
```
