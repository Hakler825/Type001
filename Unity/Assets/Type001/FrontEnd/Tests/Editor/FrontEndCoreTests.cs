using System;
using NUnit.Framework;

namespace SinMage.Type001.FrontEnd.Tests
{
    public sealed class FrontEndCoreTests
    {
        [Test]
        public void StartupVisitsEveryPlaceholderAndWaitsAtMenu()
        {
            var flow = new FrontEndFlow();
            Assert.That(flow.Screen, Is.EqualTo(FrontEndScreen.Studio));
            foreach (FrontEndScreen expected in new[] { FrontEndScreen.LegalPlaceholder,
                FrontEndScreen.IntroPlaceholder, FrontEndScreen.Title, FrontEndScreen.MainMenu })
            {
                Assert.That(flow.Advance(), Is.True);
                Assert.That(flow.Screen, Is.EqualTo(expected));
            }
            Assert.That(flow.Advance(), Is.False);
            Assert.That(flow.Screen, Is.EqualTo(FrontEndScreen.MainMenu));
            Assert.That(flow.IsTimedScreen, Is.False);
        }

        [Test]
        public void OptionsOnlyOpenFromMenuAndReturnToMenu()
        {
            var flow = new FrontEndFlow();
            Assert.That(flow.OpenOptions(), Is.False);
            Assert.That(flow.Back(), Is.False);
            for (int i = 0; i < 4; i++) flow.Advance();
            Assert.That(flow.OpenOptions(), Is.True);
            Assert.That(flow.Advance(), Is.False);
            Assert.That(flow.Back(), Is.True);
            Assert.That(flow.Screen, Is.EqualTo(FrontEndScreen.MainMenu));
        }

        [Test]
        public void TitleNeverAutoAdvances()
        {
            var flow = new FrontEndFlow();
            for (int i = 0; i < 3; i++) flow.Advance();
            Assert.That(flow.Screen, Is.EqualTo(FrontEndScreen.Title));
            Assert.That(flow.IsTimedScreen, Is.False);
        }

        [Test]
        public void InvalidStoredValuesUseSafeDefaultsAndClampLimits()
        {
            var value = new AudioPreferences(float.NaN, float.PositiveInfinity, -99f, 99f);
            Assert.That(value.Master, Is.EqualTo(AudioPreferences.DefaultMaster));
            Assert.That(value.Treble, Is.Zero);
            Assert.That(value.Bass, Is.EqualTo(-12f));
            Assert.That(value.Balance, Is.EqualTo(1f));
        }

        [Test]
        public void NeutralToneAndCenterBalancePreserveQuietStereoSamples()
        {
            float[] data = Tone(1000, 2);
            float[] original = (float[])data.Clone();
            new StereoToneProcessor(new AudioPreferences(1f, 0f, 0f, 0f)).Process(data, 2, 48000);
            for (int i = 0; i < data.Length; i++) Assert.That(data[i], Is.EqualTo(original[i]).Within(1e-6f));
        }

        [TestCase(-1f, 1)]
        [TestCase(1f, 0)]
        public void FullBalanceMutesOppositeSpeaker(float balance, int mutedChannel)
        {
            float[] data = Tone(1000, 2);
            new StereoToneProcessor(new AudioPreferences(1f, 0f, 0f, balance)).Process(data, 2, 48000);
            for (int i = mutedChannel; i < data.Length; i += 2) Assert.That(data[i], Is.Zero);
            Assert.That(Rms(data, 2, 1 - mutedChannel), Is.GreaterThan(0.02));
        }

        [Test]
        public void MonoDoesNotDisappearAtRightBalance()
        {
            float[] data = Tone(1000, 1);
            new StereoToneProcessor(new AudioPreferences(1f, 0f, 0f, 1f)).Process(data, 1, 48000);
            Assert.That(Rms(data, 1), Is.GreaterThan(0.02));
        }

        [Test]
        public void MasterAtZeroProducesSilence()
        {
            float[] data = Tone(1000, 2);
            new StereoToneProcessor(new AudioPreferences(0f, 12f, 12f, 0f)).Process(data, 2, 48000);
            foreach (float sample in data) Assert.That(sample, Is.Zero);
        }

        [Test]
        public void BassBoostAffectsLowFrequenciesMoreThanHighFrequencies()
        {
            double lowGain = GainAt(60, new AudioPreferences(1f, 0f, 12f, 0f));
            double highGain = GainAt(8000, new AudioPreferences(1f, 0f, 12f, 0f));
            Assert.That(lowGain, Is.GreaterThan(3.0));
            Assert.That(lowGain, Is.GreaterThan(highGain * 2.0));
        }

        [Test]
        public void TrebleBoostAffectsHighFrequenciesMoreThanLowFrequencies()
        {
            double lowGain = GainAt(60, new AudioPreferences(1f, 12f, 0f, 0f));
            double highGain = GainAt(10000, new AudioPreferences(1f, 12f, 0f, 0f));
            Assert.That(highGain, Is.GreaterThan(2.0));
            Assert.That(highGain, Is.GreaterThan(lowGain * 1.8));
        }

        [Test]
        public void AudioRemainsFiniteAndBoundedWithBothBoosts()
        {
            float[] data = Tone(8000, 2, 2f);
            data[8] = float.NaN;
            data[9] = float.PositiveInfinity;
            new StereoToneProcessor(new AudioPreferences(1f, 12f, 12f, 0f)).Process(data, 2, 48000);
            foreach (float sample in data)
            {
                Assert.That(float.IsNaN(sample) || float.IsInfinity(sample), Is.False);
                Assert.That(Math.Abs(sample), Is.LessThanOrEqualTo(1f));
            }
        }

        [Test]
        public void ChunkBoundariesDoNotChangeAudio()
        {
            float[] whole = Tone(600, 2);
            float[] chunked = (float[])whole.Clone();
            var preferences = new AudioPreferences(0.75f, 4f, -3f, 0.2f);
            new StereoToneProcessor(preferences).Process(whole, 2, 48000);
            var processor = new StereoToneProcessor(preferences);
            for (int offset = 0; offset < chunked.Length; offset += 512)
            {
                int count = Math.Min(512, chunked.Length - offset);
                var chunk = new float[count];
                Array.Copy(chunked, offset, chunk, 0, count);
                processor.Process(chunk, 2, 48000);
                Array.Copy(chunk, 0, chunked, offset, count);
            }
            for (int i = 0; i < whole.Length; i++) Assert.That(chunked[i], Is.EqualTo(whole[i]).Within(1e-6f));
        }

        [Test]
        public void MutingDuringPlaybackSettlesWithoutResettingTheProcessor()
        {
            var processor = new StereoToneProcessor(new AudioPreferences(1f, 0f, 0f, 0f));
            processor.Process(Tone(500, 2), 2, 48000);
            processor.SetPreferences(new AudioPreferences(0f, 0f, 0f, 0f));
            float[] data = Tone(500, 2);
            processor.Process(data, 2, 48000);
            Assert.That(Rms(data, 2), Is.LessThan(1e-6));
        }

        private static double GainAt(double frequency, AudioPreferences preferences)
        {
            float[] data = Tone(frequency, 1);
            double input = Rms(data, 1);
            new StereoToneProcessor(preferences).Process(data, 1, 48000);
            return Rms(data, 1) / input;
        }

        private static float[] Tone(double frequency, int channels, float amplitude = 0.05f)
        {
            var result = new float[48000 * channels];
            for (int i = 0; i < 48000; i++)
                for (int channel = 0; channel < channels; channel++)
                    result[i * channels + channel] = amplitude * (float)Math.Sin(2 * Math.PI * frequency * i / 48000);
            return result;
        }

        private static double Rms(float[] data, int channels, int channel = 0)
        {
            double sum = 0;
            int count = 0;
            for (int i = data.Length / 2 + channel; i < data.Length; i += channels)
            {
                sum += data[i] * data[i];
                count++;
            }
            return Math.Sqrt(sum / count);
        }
    }
}
