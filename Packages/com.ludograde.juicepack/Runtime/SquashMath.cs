using System;

namespace LudoGrade.JuicePack
{
    public enum SquashAxis
    {
        X = 0,
        Y = 1,
        Z = 2,
    }

    /// <summary>Squash and stretch maths. Pure logic, no Unity calls.</summary>
    public static class SquashMath
    {
        /// <summary>
        /// Scale factors that stretch one axis by s and shrink the other two by 1/sqrt(s), so the product stays 1 and the
        /// object keeps its volume.
        /// </summary>
        public static (float x, float y, float z) VolumePreserving(SquashAxis axis, float stretch)
        {
            float s = Math.Max(0.05f, stretch);
            float other = (float)(1.0 / Math.Sqrt(s));

            switch (axis)
            {
                case SquashAxis.X: return (s, other, other);
                case SquashAxis.Z: return (other, other, s);
                default: return (other, s, other);
            }
        }

        /// <summary>
        /// A damped spring pulse: 1 + amount at the start, oscillating back to 1. t is seconds since the pulse began.
        /// </summary>
        public static float Pulse(float amount, float t, float frequency = 6f, float damping = 8f)
        {
            if (t <= 0f)
                return 1f + amount;

            double decay = Math.Exp(-damping * t);
            return (float)(1.0 + amount * decay * Math.Cos(2.0 * Math.PI * frequency * t));
        }

        /// <summary>True once a pulse has settled to within epsilon of rest.</summary>
        public static bool Settled(float amount, float t, float damping = 8f, float epsilon = 0.001f) =>
            Math.Abs(amount) * Math.Exp(-damping * t) < epsilon;
    }
}
