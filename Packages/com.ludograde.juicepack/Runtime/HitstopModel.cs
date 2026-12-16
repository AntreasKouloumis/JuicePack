using System;

namespace LudoGrade.JuicePack
{
    /// <summary>
    /// Time-scale freeze with a recovery curve. Overlapping requests extend the freeze to the longest remaining one instead
    /// of stacking, and the time scale from before the freeze is restored. Pure logic: the component applies the result.
    /// </summary>
    public sealed class HitstopModel
    {
        private float _duration;
        private float _elapsed;

        public bool Active { get; private set; }

        /// <summary>The time scale to return to when the freeze ends.</summary>
        public float RestoreScale { get; private set; } = 1f;

        /// <summary>Remaining freeze in unscaled seconds.</summary>
        public float Remaining => Active ? Math.Max(0f, _duration - _elapsed) : 0f;

        /// <summary>Starts or extends a freeze. Returns false when hitstop is disabled or the duration is not positive.</summary>
        public bool Request(float seconds, float currentTimeScale)
        {
            if (!JuiceSettings.HitstopEnabled || seconds <= 0f || float.IsNaN(seconds))
                return false;

            if (!Active)
            {
                RestoreScale = currentTimeScale;
                _duration = seconds;
                _elapsed = 0f;
                Active = true;
                return true;
            }

            if (seconds > Remaining)
            {
                _duration = seconds;
                _elapsed = 0f;
            }

            return true;
        }

        /// <summary>
        /// Advances by unscaled time and returns the time scale to apply. curve maps progress in [0, 1] to a fraction of the
        /// restore scale; null holds a full freeze until the end.
        /// </summary>
        public float Tick(float unscaledDeltaSeconds, Func<float, float> curve = null)
        {
            if (!Active)
                return RestoreScale;

            _elapsed += Math.Max(0f, unscaledDeltaSeconds);
            if (_elapsed >= _duration)
            {
                Active = false;
                return RestoreScale;
            }

            float progress = _duration > 0f ? _elapsed / _duration : 1f;
            float fraction = curve == null ? 0f : JuiceSettings.Clamp01(curve(progress));
            return RestoreScale * fraction;
        }

        public float Cancel()
        {
            Active = false;
            return RestoreScale;
        }
    }
}
