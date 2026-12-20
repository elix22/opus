using System;
using static Sokol.Opus;

// Opus round trip through the generated bindings: 2 s of a voiced, speech-like sound (a gliding pitch with five
// harmonics, syllable-like loudness) at 48 kHz, encoded in 20 ms frames at 48 kbps, decoded, and compared with the input
// (delayed by the codec's look-ahead). Also: a ctl set is read back, and the version string is readable.
unsafe
{
    const int Fs = 48000, Frame = 960, N = Fs * 2;
    int err = 0;
    var enc = opus_encoder_create(Fs, 1, OPUS_APPLICATION_AUDIO, ref err); if (err != OPUS_OK || enc == IntPtr.Zero) return Fail("encoder_create " + err);
    var dec = opus_decoder_create(Fs, 1, ref err); if (err != OPUS_OK || dec == IntPtr.Zero) return Fail("decoder_create " + err);
    if (opus_encoder_ctl_set(enc, OPUS_SET_BITRATE_REQUEST, 48000) != OPUS_OK) return Fail("set bitrate");
    int br = 0; if (opus_encoder_ctl_get(enc, OPUS_GET_BITRATE_REQUEST, &br) != OPUS_OK || br != 48000) return Fail("get bitrate " + br);
    int look = 0; opus_encoder_ctl_get(enc, OPUS_GET_LOOKAHEAD_REQUEST, &look);
    var x = new float[N]; double ph = 0;
    for (int i = 0; i < N; i++)
    {
        double t = (double)i / Fs, f0 = 220 + 60 * Math.Sin(2 * Math.PI * 0.7 * t); ph += 2 * Math.PI * f0 / Fs;
        double s = 0; for (int h = 1; h <= 5; h++) s += Math.Sin(h * ph) / h;
        x[i] = (float)(0.25 * s * (0.55 + 0.45 * Math.Sin(2 * Math.PI * 4 * t)));
    }
    var y = new float[N]; var pkt = new byte[1500]; long bytes = 0;
    fixed (float* px = x, py = y) fixed (byte* pp = pkt)
        for (int i = 0; i + Frame <= N; i += Frame)
        {
            int n = opus_encode_float(enc, px + i, Frame, pp, pkt.Length); if (n < 0) return Fail("encode " + n); bytes += n;
            int m = opus_decode_float(dec, pp, n, py + i, Frame, 0); if (m != Frame) return Fail("decode " + m);
        }
    double se = 0, sx = 0;
    for (int i = Fs / 10; i < N - look; i++) { double d = y[i + look] - x[i]; se += d * d; sx += (double)x[i] * x[i]; }
    double snr = 10 * Math.Log10(sx / Math.Max(se, 1e-20));
    Console.WriteLine($"{opus_get_version_string()}: {bytes} bytes for {N / (double)Fs:0.0} s ({bytes * 8 / (N / (double)Fs) / 1000:0} kbps), look-ahead {look}, SNR {snr:0.0} dB");
    opus_encoder_ctl_reset(enc); opus_decoder_ctl_reset(dec);
    opus_encoder_destroy(enc); opus_decoder_destroy(dec);
    if (snr < 10) return Fail($"SNR {snr:0.0} dB < 10 dB");
    Console.WriteLine("PASS: Opus round trip through the bindings");
    return 0;
}
static int Fail(string m) { Console.WriteLine("FAIL: " + m); return 1; }
