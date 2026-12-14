using System;
using System.Threading;

namespace SinMage.Type001.FrontEnd
{
    /// <summary>
    /// Allocation-free audio-thread output processing. Two first-order shelves:
    /// bass at 200 Hz, treble at 4 kHz. This changes listening output, never song data.
    /// SetPreferences and RequestReset may be called by the main thread.
    /// Process must have exactly one audio-thread caller.
    /// </summary>
    public sealed class StereoToneProcessor
    {
        private const int MaxChannels = 8;
        private readonly double[] low = new double[MaxChannels];
        private readonly double[] highLowPass = new double[MaxChannels];
        private AudioPreferences preferences;
        private int resetRequested;
        private int previousSampleRate;
        private int previousChannels;
        private double master;
        private double bassGain;
        private double trebleGain;
        private double balance;

        public StereoToneProcessor(AudioPreferences initial)
        {
            preferences = initial ?? AudioPreferences.Defaults;
            SnapToPreferences(preferences);
        }

        public void SetPreferences(AudioPreferences value)
        {
            if (value != null) Volatile.Write(ref preferences, value);
        }

        public void RequestReset() => Interlocked.Exchange(ref resetRequested, 1);

        public void Process(float[] data, int channels, int sampleRate)
        {
            if (data == null || channels < 1 || channels > MaxChannels ||
                sampleRate < 8000 || data.Length % channels != 0) return;

            AudioPreferences target = Volatile.Read(ref preferences);
            if (Interlocked.Exchange(ref resetRequested, 0) != 0 ||
                previousSampleRate != sampleRate || previousChannels != channels)
            {
                Array.Clear(low, 0, MaxChannels);
                Array.Clear(highLowPass, 0, MaxChannels);
                previousSampleRate = sampleRate;
                previousChannels = channels;
                SnapToPreferences(target);
            }

            double lowAlpha = 1.0 - Math.Exp(-2.0 * Math.PI * 200.0 / sampleRate);
            double highAlpha = 1.0 - Math.Exp(-2.0 * Math.PI * 4000.0 / sampleRate);
            double smoothing = 1.0 - Math.Exp(-1.0 / (0.015 * sampleRate));
            double targetBass = Math.Pow(10.0, target.Bass / 20.0);
            double targetTreble = Math.Pow(10.0, target.Treble / 20.0);

            for (int frame = 0; frame < data.Length; frame += channels)
            {
                master += smoothing * (target.Master - master);
                bassGain += smoothing * (targetBass - bassGain);
                trebleGain += smoothing * (targetTreble - trebleGain);
                balance += smoothing * (target.Balance - balance);
                double left = 1.0 - Math.Max(0.0, balance);
                double right = 1.0 + Math.Min(0.0, balance);

                for (int channel = 0; channel < channels; channel++)
                {
                    float input = data[frame + channel];
                    if (float.IsNaN(input) || float.IsInfinity(input)) input = 0f;
                    low[channel] += lowAlpha * (input - low[channel]);
                    highLowPass[channel] += highAlpha * (input - highLowPass[channel]);
                    double value = input + (bassGain - 1.0) * low[channel] +
                        (trebleGain - 1.0) * (input - highLowPass[channel]);
                    double channelGain = channels == 1 ? 1.0 :
                        channel == 0 ? left : channel == 1 ? right : 1.0;
                    value *= master * channelGain;
                    // Transparent below 0.9; soft saturation bounds boosted output to +/-1.
                    double magnitude = Math.Abs(value);
                    if (magnitude > 0.9)
                        value = Math.Sign(value) * (0.9 + 0.1 * Math.Tanh((magnitude - 0.9) / 0.1));
                    data[frame + channel] = (float)value;
                }
            }
        }

        private void SnapToPreferences(AudioPreferences value)
        {
            master = value.Master;
            bassGain = Math.Pow(10.0, value.Bass / 20.0);
            trebleGain = Math.Pow(10.0, value.Treble / 20.0);
            balance = value.Balance;
        }
    }
}
