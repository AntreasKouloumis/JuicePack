using UnityEngine;

namespace LudoGrade.JuicePack
{
    /// <summary>
    /// Eiserloh-style trauma shake. Put it on a child of the camera (so the camera's own movement stays clean) and call
    /// AddTrauma on impacts: 0.2 for a light hit, 0.5 for a heavy one. In 3D, keep translation at 0 and shake by rotation.
    /// Scaled by JuiceSettings.ShakeScale so players can turn it down or off.
    /// </summary>
    [AddComponentMenu("LudoGrade/JuicePack/Trauma Shake")]
    public sealed class TraumaShake : MonoBehaviour
    {
        [SerializeField] private float _maxAngleDegrees = 4f;
        [SerializeField] private float _maxOffset = 0f;
        [SerializeField] private float _frequency = 18f;
        [SerializeField] private float _decayPerSecond = 1.2f;
        [SerializeField, Range(1f, 3f)] private float _exponent = 2f;
        [SerializeField] private bool _useUnscaledTime = true;

        private readonly TraumaModel _model = new();
        private Vector3 _basePosition;
        private Quaternion _baseRotation;
        private float _seed;

        public float Trauma => _model.Trauma;

        public void AddTrauma(float amount) => _model.Add(amount);

        private void Awake()
        {
            _basePosition = transform.localPosition;
            _baseRotation = transform.localRotation;
            _seed = Random.Range(0f, 1000f);
        }

        private void LateUpdate()
        {
            _model.DecayPerSecond = _decayPerSecond;
            _model.Exponent = _exponent;
            _model.Tick(_useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);

            float shake = _model.Shake * JuiceSettings.ShakeScale;
            if (shake <= 0f)
            {
                transform.localPosition = _basePosition;
                transform.localRotation = _baseRotation;
                return;
            }

            float time = (_useUnscaledTime ? Time.unscaledTime : Time.time) * _frequency;
            Vector3 angles = new(Noise(1f, time), Noise(2f, time), Noise(3f, time));
            Vector3 offset = new(Noise(4f, time), Noise(5f, time), Noise(6f, time));

            transform.localRotation = _baseRotation * Quaternion.Euler(angles * (_maxAngleDegrees * shake));
            transform.localPosition = _basePosition + offset * (_maxOffset * shake);
        }

        private void OnDisable()
        {
            _model.Clear();
            transform.localPosition = _basePosition;
            transform.localRotation = _baseRotation;
        }

        /// <summary>Smooth noise in [-1, 1], a different stream per channel.</summary>
        private float Noise(float channel, float time) => Mathf.PerlinNoise(_seed + channel * 31.7f, time) * 2f - 1f;
    }
}
