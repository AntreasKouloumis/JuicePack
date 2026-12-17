using UnityEngine;
#if LAB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace LudoGrade.JuicePack.Lab
{
    /// <summary>Pointer and keys through the Input System when the project uses it, and the legacy Input Manager otherwise.</summary>
    internal static class LabInput
    {
#if LAB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        public static bool TryPointer(out Vector2 screen)
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                screen = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }

            if (Mouse.current != null)
            {
                screen = Mouse.current.position.ReadValue();
                return true;
            }

            screen = default;
            return false;
        }

        public static float Horizontal()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return 0f;

            float value = 0f;
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
                value -= 1f;
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
                value += 1f;
            return value;
        }

        public static bool PrimaryPressed() =>
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            || (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

        public static bool RestartPressed() => Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        public static bool TryPointer(out Vector2 screen)
        {
            screen = Input.mousePosition;
            return Input.mousePresent || Input.touchCount > 0;
        }

        public static float Horizontal() => Input.GetAxisRaw("Horizontal");

        public static bool PrimaryPressed() => Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);

        public static bool RestartPressed() => Input.GetKeyDown(KeyCode.R);
#endif
    }
}
