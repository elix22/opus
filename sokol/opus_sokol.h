/* Sokol.NET: fixed-signature forms of Opus's variadic ctl calls, for C# (P/Invoke cannot call a variadic C function
   portably: on Apple arm64 the variadic arguments go on the stack, where a plain call puts them in registers).
   Each forwards to opus_encoder_ctl / opus_decoder_ctl with the request and its one argument, as the OPUS_SET_xxx /
   OPUS_GET_xxx macros of opus_defines.h do. Compiled into the library by sokol/opus_csharp_extension.c. */
#ifndef OPUS_SOKOL_H
#define OPUS_SOKOL_H
#include "opus.h"
#ifdef __cplusplus
extern "C" {
#endif

/* request: an OPUS_SET_xxx_REQUEST that takes one opus_int32 (bitrate, complexity, signal, application, ...). */
OPUS_EXPORT int opus_encoder_ctl_set(OpusEncoder *st, int request, opus_int32 value);
/* request: an OPUS_GET_xxx_REQUEST that writes one opus_int32 (or opus_uint32: final range) to value. */
OPUS_EXPORT int opus_encoder_ctl_get(OpusEncoder *st, int request, opus_int32 *value);
/* OPUS_RESET_STATE: no argument. */
OPUS_EXPORT int opus_encoder_ctl_reset(OpusEncoder *st);

OPUS_EXPORT int opus_decoder_ctl_set(OpusDecoder *st, int request, opus_int32 value);
OPUS_EXPORT int opus_decoder_ctl_get(OpusDecoder *st, int request, opus_int32 *value);
OPUS_EXPORT int opus_decoder_ctl_reset(OpusDecoder *st);

#ifdef __cplusplus
}
#endif
#endif
