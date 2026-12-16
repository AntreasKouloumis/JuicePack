using System;

namespace LudoGrade.JuicePack
{
    /// <summary>
    /// Trauma-based shake after Squirrel Eiserloh (GDC 2016): impacts add trauma in [0, 1], trauma decays linearly, and the
    /// shake strength is trauma raised to a power, so small hits stay small and big ones stand out. Pure logic, no Unity calls.
    /// </summary>
    public sealed class TraumaModel
    {
        public float Trauma { get; private set; }

        /// <summary>Trauma lost per second.</summary>
        public float DecayPerSecond = 1.2f;

        /// <summary>2 or 3. Higher keeps light hits subtle.</summary>
        public float Exponent = 2f;

        public void Add(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount))
                return;

            Trauma = JuiceSettings.Clamp01(Trauma + amount);
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f)
                return;

            Trauma = Math.Max(0f, Trauma - DecayPerSecond * deltaSeconds);
        }

        /// <summary>Shake strength in [0, 1], before the player's shake setting.</summary>
        public float Shake => (float)Math.Pow(Trauma, Math.Max(1f, Exponent));

        public void Clear() => Trauma = 0f;
    }
}
