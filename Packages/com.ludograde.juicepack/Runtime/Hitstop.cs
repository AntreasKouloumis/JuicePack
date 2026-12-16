using UnityEngine;

namespace LudoGrade.JuicePack
{
    /// <summary>
    /// Freezes the game for a moment when something hits. Put one in the scene and call Play with a duration scaled to the
    /// hit. Uses unscaled time, restores the time scale from before the freeze, and respects JuiceSettings.HitstopEnabled.
    /// </summary>
    [AddComponentMenu("LudoGrade/JuicePack/Hitstop")]
    public sealed class Hitstop : MonoBehaviour
    {
        [Tooltip("Time scale over the freeze, as a fraction of the time scale before it. 0 is a full stop. Empty keeps a full stop.")]
        [SerializeField] private AnimationCurve _recovery = AnimationCurve.Constant(0f, 1f, 0f);

        private readonly HitstopModel _model = new();

        public static Hitstop Instance { get; private set; }

        public bool Active => _model.Active;

        /// <summary>Freezes for this many unscaled seconds. Light hits: 0.03 to 0.06. Heavy hits: 0.08 to 0.15.</summary>
        public void Play(float seconds)
        {
            if (!_model.Request(seconds, Time.timeScale))
                return;

            Time.timeScale = _model.Tick(0f, EvaluateCurve);
        }

        private void Awake() => Instance = this;

        private void Update()
        {
            if (!_model.Active)
                return;

            Time.timeScale = _model.Tick(Time.unscaledDeltaTime, EvaluateCurve);
        }

        private void OnDisable()
        {
            if (_model.Active)
                Time.timeScale = _model.Cancel();

            if (Instance == this)
                Instance = null;
        }

        private float EvaluateCurve(float progress) => _recovery == null || _recovery.length == 0 ? 0f : _recovery.Evaluate(progress);
    }
}
