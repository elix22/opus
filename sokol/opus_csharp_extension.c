/* Sokol.NET: compiled into the Opus library (CMakeLists.txt, guarded). The fixed-signature ctl wrappers of opus_sokol.h,
   and the generated WebAssembly struct-return wrappers (none today: Opus returns no struct by value). */
#include "opus.h"
#include "opus_sokol.h"
#include "opus_csharp_internal_wrappers.h"

int opus_encoder_ctl_set(OpusEncoder *st, int request, opus_int32 value) { return opus_encoder_ctl(st, request, value); }
int opus_encoder_ctl_get(OpusEncoder *st, int request, opus_int32 *value) { return opus_encoder_ctl(st, request, value); }
int opus_encoder_ctl_reset(OpusEncoder *st) { return opus_encoder_ctl(st, OPUS_RESET_STATE); }

int opus_decoder_ctl_set(OpusDecoder *st, int request, opus_int32 value) { return opus_decoder_ctl(st, request, value); }
int opus_decoder_ctl_get(OpusDecoder *st, int request, opus_int32 *value) { return opus_decoder_ctl(st, request, value); }
int opus_decoder_ctl_reset(OpusDecoder *st) { return opus_decoder_ctl(st, OPUS_RESET_STATE); }
