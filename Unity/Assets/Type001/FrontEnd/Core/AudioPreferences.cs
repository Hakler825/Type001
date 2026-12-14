using System;

namespace SinMage.Type001.FrontEnd
{
    /// <summary>Immutable, validated output settings. EQ values are decibels.</summary>
    public sealed class AudioPreferences
    {
        public const float DefaultMaster = 0.8f;
        public readonly float Master;
        public readonly float Treble;
        public readonly float Bass;
        public readonly float Balance;

        public AudioPreferences(float master, float treble, float bass, float balance)
        {
            Master = FiniteClamp(master, 0f, 1f, DefaultMaster);
            Treble = FiniteClamp(treble, -12f, 12f, 0f);
            Bass = FiniteClamp(bass, -12f, 12f, 0f);
            Balance = FiniteClamp(balance, -1f, 1f, 0f);
        }

        public static AudioPreferences Defaults => new AudioPreferences(DefaultMaster, 0f, 0f, 0f);

        private static float FiniteClamp(float value, float min, float max, float fallback)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return fallback;
            return Math.Max(min, Math.Min(max, value));
        }
    }
}
