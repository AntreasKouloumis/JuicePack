using UnityEngine;
using UnityEngine.XR;
using XRInputDevice = UnityEngine.XR.InputDevice;
#if JUICEPACK_INPUT_SYSTEM
using System.Collections;
using UnityEngine.InputSystem;
#endif

namespace LudoGrade.JuicePack
{
    public enum HapticTarget
    {
        Gamepad,
        LeftHand,
        RightHand,
        BothHands,
        All,
    }

    /// <summary>
    /// One call for a short vibration on a gamepad (Input System) or XR controllers (Unity XR). Gamepad rumble is stopped
    /// after the duration so it can never be left running. Scaled by JuiceSettings.HapticsScale.
    /// </summary>
    public sealed class HapticPulse : MonoBehaviour
    {
        private static HapticPulse _runner;
#if JUICEPACK_INPUT_SYSTEM
        private Coroutine _gamepadStop;
#endif

        /// <summary>amplitude in [0, 1], duration in seconds.</summary>
        public static void Play(float amplitude, float duration, HapticTarget target = HapticTarget.All)
        {
            float scaled = JuiceSettings.Clamp01(amplitude) * JuiceSettings.HapticsScale;
            if (scaled <= 0f || duration <= 0f)
                return;

            if (target == HapticTarget.LeftHand || target == HapticTarget.BothHands || target == HapticTarget.All)
                SendXR(XRNode.LeftHand, scaled, duration);

            if (target == HapticTarget.RightHand || target == HapticTarget.BothHands || target == HapticTarget.All)
                SendXR(XRNode.RightHand, scaled, duration);

            if (target == HapticTarget.Gamepad || target == HapticTarget.All)
                Runner().RumbleGamepad(scaled, duration);
        }

        private static void SendXR(XRNode node, float amplitude, float duration)
        {
            XRInputDevice device = InputDevices.GetDeviceAtXRNode(node);
            if (device.isValid && device.TryGetHapticCapabilities(out HapticCapabilities capabilities) && capabilities.supportsImpulse)
                device.SendHapticImpulse(0, amplitude, duration);
        }

        private static HapticPulse Runner()
        {
            if (_runner != null)
                return _runner;

            GameObject host = new("JuicePack Haptics") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(host);
            _runner = host.AddComponent<HapticPulse>();
            return _runner;
        }

        private void RumbleGamepad(float amplitude, float duration)
        {
#if JUICEPACK_INPUT_SYSTEM
            Gamepad gamepad = Gamepad.current;
            if (gamepad == null)
                return;

            gamepad.SetMotorSpeeds(amplitude * 0.6f, amplitude);
            if (_gamepadStop != null)
                StopCoroutine(_gamepadStop);
            _gamepadStop = StartCoroutine(StopAfter(gamepad, duration));
#endif
        }

#if JUICEPACK_INPUT_SYSTEM
        private IEnumerator StopAfter(Gamepad gamepad, float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            gamepad.SetMotorSpeeds(0f, 0f);
            _gamepadStop = null;
        }
#endif

        private void OnDisable()
        {
#if JUICEPACK_INPUT_SYSTEM
            Gamepad.current?.SetMotorSpeeds(0f, 0f);
#endif
        }
    }
}
