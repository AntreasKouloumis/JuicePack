using UnityEngine;

namespace LudoGrade.JuicePack
{
    /// <summary>
    /// Volume-preserving squash and stretch pulse. Put it on a visual child, not the collider root, and call Pulse on jumps,
    /// landings and hits: a positive amount stretches along the axis, a negative one squashes.
    /// </summary>
    [AddComponentMenu("LudoGrade/JuicePack/Squash Stretch")]
    public sealed class SquashStretch : MonoBehaviour
    {
        [SerializeField] private SquashAxis _axis = SquashAxis.Y;
        [SerializeField] private float _frequency = 6f;
        [SerializeField] private float _damping = 8f;
        [SerializeField] private bool _useUnscaledTime = false;

        private Vector3 _baseScale;
        private float _amount;
        private float _elapsed;
        private bool _playing;

        /// <summary>Starts a pulse. 0.2 is a clear bounce; above 0.5 reads as cartoonish.</summary>
        public void Pulse(float amount)
        {
            _amount = amount;
            _elapsed = 0f;
            _playing = true;
            Apply(SquashMath.Pulse(_amount, 0f, _frequency, _damping));
        }

        private void Awake() => _baseScale = transform.localScale;

        private void Update()
        {
            if (!_playing)
                return;

            _elapsed += _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            if (SquashMath.Settled(_amount, _elapsed, _damping))
            {
                _playing = false;
                transform.localScale = _baseScale;
                return;
            }

            Apply(SquashMath.Pulse(_amount, _elapsed, _frequency, _damping));
        }

        private void OnDisable()
        {
            _playing = false;
            transform.localScale = _baseScale;
        }

        private void Apply(float stretch)
        {
            (float x, float y, float z) = SquashMath.VolumePreserving(_axis, stretch);
            transform.localScale = new Vector3(_baseScale.x * x, _baseScale.y * y, _baseScale.z * z);
        }
    }
}
