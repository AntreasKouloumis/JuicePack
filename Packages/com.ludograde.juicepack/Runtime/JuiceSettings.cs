using System;

namespace LudoGrade.JuicePack
{
    /// <summary>
    /// Player-facing intensity settings for every JuicePack effect. Hook these to an options menu: the Xbox Accessibility
    /// Guidelines ask games to avoid camera shake or let players turn it off.
    /// </summary>
    public static class JuiceSettings
    {
        private static float _shakeScale = 1f;
        private static float _hapticsScale = 1f;

        /// <summary>0 turns shake off, 1 is full strength.</summary>
        public static float ShakeScale
        {
            get => _shakeScale;
            set => _shakeScale = Clamp01(value);
        }

        /// <summary>0 turns haptics off, 1 is full strength.</summary>
        public static float HapticsScale
        {
            get => _hapticsScale;
            set => _hapticsScale = Clamp01(value);
        }

        /// <summary>False skips every hitstop.</summary>
        public static bool HitstopEnabled { get; set; } = true;

        public static void ResetToDefaults()
        {
            _shakeScale = 1f;
            _hapticsScale = 1f;
            HitstopEnabled = true;
        }

        internal static float Clamp01(float value) => float.IsNaN(value) ? 0f : Math.Max(0f, Math.Min(1f, value));
    }
}
