// machine generated, do not edit
using System;
using System.Runtime.InteropServices;
using M = System.Runtime.InteropServices.MarshalAsAttribute;
using U = System.Runtime.InteropServices.UnmanagedType;

namespace Sokol
{
public static unsafe partial class Opus
{
#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_strerror", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_strerror", CallingConvention = CallingConvention.Cdecl)]
#endif
private static extern IntPtr opus_strerror_native(int error);

public static string opus_strerror(int error)
{
    IntPtr ptr = opus_strerror_native(error);
    if (ptr == IntPtr.Zero)
        return "";

    // Manual UTF-8 to string conversion to avoid marshalling corruption
    try
    {
        return Marshal.PtrToStringUTF8(ptr) ?? "";
    }
    catch
    {
        // Fallback in case of any marshalling issues
        return "";
    }
}

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_get_version_string", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_get_version_string", CallingConvention = CallingConvention.Cdecl)]
#endif
private static extern IntPtr opus_get_version_string_native();

public static string opus_get_version_string()
{
    IntPtr ptr = opus_get_version_string_native();
    if (ptr == IntPtr.Zero)
        return "";

    // Manual UTF-8 to string conversion to avoid marshalling corruption
    try
    {
        return Marshal.PtrToStringUTF8(ptr) ?? "";
    }
    catch
    {
        // Fallback in case of any marshalling issues
        return "";
    }
}

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_get_size", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_get_size", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encoder_get_size(int channels);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_create", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_create", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr opus_encoder_create(int Fs, int channels, int application, ref int error);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_init", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_init", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encoder_init(IntPtr st, int Fs, int channels, int application);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encode", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encode", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encode(IntPtr st, short* pcm, int frame_size, byte* data, int max_data_bytes);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encode24", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encode24", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encode24(IntPtr st, int* pcm, int frame_size, byte* data, int max_data_bytes);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encode_float", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encode_float", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encode_float(IntPtr st, float* pcm, int frame_size, byte* data, int max_data_bytes);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_destroy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_destroy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void opus_encoder_destroy(IntPtr st);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_get_size", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_get_size", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_get_size(int channels);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_create", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_create", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr opus_decoder_create(int Fs, int channels, ref int error);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_init", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_init", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_init(IntPtr st, int Fs, int channels);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decode", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decode", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decode(IntPtr st, byte* data, int len, short* pcm, int frame_size, int decode_fec);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decode24", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decode24", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decode24(IntPtr st, byte* data, int len, int* pcm, int frame_size, int decode_fec);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decode_float", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decode_float", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decode_float(IntPtr st, byte* data, int len, float* pcm, int frame_size, int decode_fec);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_destroy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_destroy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void opus_decoder_destroy(IntPtr st);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_decoder_get_size", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_decoder_get_size", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_dred_decoder_get_size();

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_decoder_create", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_decoder_create", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr opus_dred_decoder_create(ref int error);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_decoder_init", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_decoder_init", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_dred_decoder_init(IntPtr dec);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_decoder_destroy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_decoder_destroy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void opus_dred_decoder_destroy(IntPtr dec);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_get_size", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_get_size", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_dred_get_size();

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_alloc", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_alloc", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr opus_dred_alloc(ref int error);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_free", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_free", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void opus_dred_free(IntPtr dec);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_parse", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_parse", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_dred_parse(IntPtr dred_dec, IntPtr dred, byte* data, int len, int max_dred_samples, int sampling_rate, ref int dred_end, int defer_processing);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_dred_process", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_dred_process", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_dred_process(IntPtr dred_dec, IntPtr src, IntPtr dst);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_dred_decode", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_dred_decode", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_dred_decode(IntPtr st, IntPtr dred, int dred_offset, short* pcm, int frame_size);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_dred_decode24", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_dred_decode24", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_dred_decode24(IntPtr st, IntPtr dred, int dred_offset, int* pcm, int frame_size);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_dred_decode_float", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_dred_decode_float", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_dred_decode_float(IntPtr st, IntPtr dred, int dred_offset, float* pcm, int frame_size);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_get_bandwidth", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_get_bandwidth", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_get_bandwidth(byte* data);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_get_samples_per_frame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_get_samples_per_frame", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_get_samples_per_frame(byte* data, int Fs);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_get_nb_channels", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_get_nb_channels", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_get_nb_channels(byte* data);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_get_nb_frames", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_get_nb_frames", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_get_nb_frames(byte* packet, int len);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_get_nb_samples", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_get_nb_samples", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_get_nb_samples(byte* packet, int len, int Fs);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_has_lbrr", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_has_lbrr", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_has_lbrr(byte* packet, int len);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_get_nb_samples", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_get_nb_samples", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_get_nb_samples(IntPtr dec, byte* packet, int len);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_pcm_soft_clip", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_pcm_soft_clip", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void opus_pcm_soft_clip(float* pcm, int frame_size, int channels, float* softclip_mem);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_get_size", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_get_size", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_repacketizer_get_size();

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_init", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_init", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr opus_repacketizer_init(IntPtr rp);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_create", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_create", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern IntPtr opus_repacketizer_create();

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_destroy", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_destroy", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void opus_repacketizer_destroy(IntPtr rp);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_cat", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_cat", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_repacketizer_cat(IntPtr rp, byte* data, int len);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_out_range", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_out_range", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_repacketizer_out_range(IntPtr rp, int begin, int end, byte* data, int maxlen);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_get_nb_frames", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_get_nb_frames", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_repacketizer_get_nb_frames(IntPtr rp);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_repacketizer_out", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_repacketizer_out", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_repacketizer_out(IntPtr rp, byte* data, int maxlen);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_pad", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_pad", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_pad(byte* data, int len, int new_len);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_packet_unpad", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_packet_unpad", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_packet_unpad(byte* data, int len);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_multistream_packet_pad", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_multistream_packet_pad", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_multistream_packet_pad(byte* data, int len, int new_len, int nb_streams);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_multistream_packet_unpad", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_multistream_packet_unpad", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_multistream_packet_unpad(byte* data, int len, int nb_streams);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_ctl_set", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_ctl_set", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encoder_ctl_set(IntPtr st, int request, int value);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_ctl_get", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_ctl_get", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encoder_ctl_get(IntPtr st, int request, int* value);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_encoder_ctl_reset", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_encoder_ctl_reset", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_encoder_ctl_reset(IntPtr st);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_ctl_set", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_ctl_set", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_ctl_set(IntPtr st, int request, int value);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_ctl_get", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_ctl_get", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_ctl_get(IntPtr st, int request, int* value);

#if __IOS__
[DllImport("@rpath/opus.framework/opus", EntryPoint = "opus_decoder_ctl_reset", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("opus", EntryPoint = "opus_decoder_ctl_reset", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int opus_decoder_ctl_reset(IntPtr st);


    // OPUS_* constants of opus_defines.h (generated)
    public const int OPUS_OK = 0;
    public const int OPUS_BAD_ARG = -1;
    public const int OPUS_BUFFER_TOO_SMALL = -2;
    public const int OPUS_INTERNAL_ERROR = -3;
    public const int OPUS_INVALID_PACKET = -4;
    public const int OPUS_UNIMPLEMENTED = -5;
    public const int OPUS_INVALID_STATE = -6;
    public const int OPUS_ALLOC_FAIL = -7;
    public const int OPUS_SET_APPLICATION_REQUEST = 4000;
    public const int OPUS_GET_APPLICATION_REQUEST = 4001;
    public const int OPUS_SET_BITRATE_REQUEST = 4002;
    public const int OPUS_GET_BITRATE_REQUEST = 4003;
    public const int OPUS_SET_MAX_BANDWIDTH_REQUEST = 4004;
    public const int OPUS_GET_MAX_BANDWIDTH_REQUEST = 4005;
    public const int OPUS_SET_VBR_REQUEST = 4006;
    public const int OPUS_GET_VBR_REQUEST = 4007;
    public const int OPUS_SET_BANDWIDTH_REQUEST = 4008;
    public const int OPUS_GET_BANDWIDTH_REQUEST = 4009;
    public const int OPUS_SET_COMPLEXITY_REQUEST = 4010;
    public const int OPUS_GET_COMPLEXITY_REQUEST = 4011;
    public const int OPUS_SET_INBAND_FEC_REQUEST = 4012;
    public const int OPUS_GET_INBAND_FEC_REQUEST = 4013;
    public const int OPUS_SET_PACKET_LOSS_PERC_REQUEST = 4014;
    public const int OPUS_GET_PACKET_LOSS_PERC_REQUEST = 4015;
    public const int OPUS_SET_DTX_REQUEST = 4016;
    public const int OPUS_GET_DTX_REQUEST = 4017;
    public const int OPUS_SET_VBR_CONSTRAINT_REQUEST = 4020;
    public const int OPUS_GET_VBR_CONSTRAINT_REQUEST = 4021;
    public const int OPUS_SET_FORCE_CHANNELS_REQUEST = 4022;
    public const int OPUS_GET_FORCE_CHANNELS_REQUEST = 4023;
    public const int OPUS_SET_SIGNAL_REQUEST = 4024;
    public const int OPUS_GET_SIGNAL_REQUEST = 4025;
    public const int OPUS_GET_LOOKAHEAD_REQUEST = 4027;
    public const int OPUS_GET_SAMPLE_RATE_REQUEST = 4029;
    public const int OPUS_GET_FINAL_RANGE_REQUEST = 4031;
    public const int OPUS_GET_PITCH_REQUEST = 4033;
    public const int OPUS_SET_GAIN_REQUEST = 4034;
    public const int OPUS_GET_GAIN_REQUEST = 4045;
    public const int OPUS_SET_LSB_DEPTH_REQUEST = 4036;
    public const int OPUS_GET_LSB_DEPTH_REQUEST = 4037;
    public const int OPUS_GET_LAST_PACKET_DURATION_REQUEST = 4039;
    public const int OPUS_SET_EXPERT_FRAME_DURATION_REQUEST = 4040;
    public const int OPUS_GET_EXPERT_FRAME_DURATION_REQUEST = 4041;
    public const int OPUS_SET_PREDICTION_DISABLED_REQUEST = 4042;
    public const int OPUS_GET_PREDICTION_DISABLED_REQUEST = 4043;
    public const int OPUS_SET_PHASE_INVERSION_DISABLED_REQUEST = 4046;
    public const int OPUS_GET_PHASE_INVERSION_DISABLED_REQUEST = 4047;
    public const int OPUS_GET_IN_DTX_REQUEST = 4049;
    public const int OPUS_SET_DRED_DURATION_REQUEST = 4050;
    public const int OPUS_GET_DRED_DURATION_REQUEST = 4051;
    public const int OPUS_SET_DNN_BLOB_REQUEST = 4052;
    public const int OPUS_SET_OSCE_BWE_REQUEST = 4054;
    public const int OPUS_GET_OSCE_BWE_REQUEST = 4055;
    public const int OPUS_SET_QEXT_REQUEST = 4056;
    public const int OPUS_GET_QEXT_REQUEST = 4057;
    public const int OPUS_SET_IGNORE_EXTENSIONS_REQUEST = 4058;
    public const int OPUS_GET_IGNORE_EXTENSIONS_REQUEST = 4059;
    public const int OPUS_AUTO = -1000;
    public const int OPUS_BITRATE_MAX = -1;
    public const int OPUS_APPLICATION_VOIP = 2048;
    public const int OPUS_APPLICATION_AUDIO = 2049;
    public const int OPUS_APPLICATION_RESTRICTED_LOWDELAY = 2051;
    public const int OPUS_APPLICATION_RESTRICTED_SILK = 2052;
    public const int OPUS_APPLICATION_RESTRICTED_CELT = 2053;
    public const int OPUS_SIGNAL_VOICE = 3001;
    public const int OPUS_SIGNAL_MUSIC = 3002;
    public const int OPUS_BANDWIDTH_NARROWBAND = 1101;
    public const int OPUS_BANDWIDTH_MEDIUMBAND = 1102;
    public const int OPUS_BANDWIDTH_WIDEBAND = 1103;
    public const int OPUS_BANDWIDTH_SUPERWIDEBAND = 1104;
    public const int OPUS_BANDWIDTH_FULLBAND = 1105;
    public const int OPUS_FRAMESIZE_ARG = 5000;
    public const int OPUS_FRAMESIZE_2_5_MS = 5001;
    public const int OPUS_FRAMESIZE_5_MS = 5002;
    public const int OPUS_FRAMESIZE_10_MS = 5003;
    public const int OPUS_FRAMESIZE_20_MS = 5004;
    public const int OPUS_FRAMESIZE_40_MS = 5005;
    public const int OPUS_FRAMESIZE_60_MS = 5006;
    public const int OPUS_FRAMESIZE_80_MS = 5007;
    public const int OPUS_FRAMESIZE_100_MS = 5008;
    public const int OPUS_FRAMESIZE_120_MS = 5009;
    public const int OPUS_RESET_STATE = 4028;
}
}
