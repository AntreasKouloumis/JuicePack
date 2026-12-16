# Fix recipes

How to add each layer with the tools a Unity project already uses. Detect the library first (SKILL.md, Step 2) and use the matching column. Use the JuicePack package only for what the project's own tools do not cover.

API names below were checked against each library's documentation, but versions change: before writing code, open the project's copy of the library and confirm the method exists with that signature.

## Library detection

| Library | How to tell | Docs |
|---|---|---|
| Feel (More Mountains) | `MoreMountains.Feedbacks` namespace, `MMF_Player` components | [Feel documentation](https://feel-docs.moremountains.com/) |
| PrimeTween | `using PrimeTween;`, package `com.kyrylokuzyk.primetween` | [PrimeTween on GitHub](https://github.com/KyryloKuzyk/PrimeTween) |
| DOTween | `using DG.Tweening;`, `Assets/Plugins/Demigiant` | [DOTween documentation](https://dotween.demigiant.com/documentation.php) |
| Cinemachine | `CinemachineImpulseSource` components, package `com.unity.cinemachine` | [Cinemachine impulse](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineImpulse.html) |
| None | none of the above | use the JuicePack package or a coroutine |

If several are present, use the one the project uses most for the same kind of effect.

## hitstop

- **Feel:** add an `MMF_FreezeFrame` feedback to the action's `MMF_Player` and play it on hit.
- **PrimeTween:** set `Time.timeScale = 0` and restore it after a `Tween.Delay` that uses unscaled time, or ease it back with `Tween.GlobalTimeScale` (check its overloads in the project's version).
- **DOTween:** `DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, duration).From(0f).SetUpdate(true)`.
- **JuicePack:** `Hitstop.Play(seconds)` on a `Hitstop` component. Overlapping calls extend the freeze to the longest one instead of stacking, and the previous time scale is restored (so slow motion survives a hit).
- **Sizing:** scale the duration with the hit's strength. Light hits get a few frames or none.

## shake

- **Feel:** an `MMF_CameraShake` feedback, or Cinemachine impulse through Feel.
- **Cinemachine:** a `CinemachineImpulseSource` on the attacker, `GenerateImpulse()` (or `GenerateImpulseWithForce(force)` in Cinemachine 3) on hit, and an impulse listener on the camera.
- **PrimeTween:** `Tween.ShakeCamera(camera, strengthFactor: 0.5f)`.
- **DOTween:** `camera.transform.DOShakeRotation(duration, strength)` in 3D.
- **JuicePack:** `TraumaShake.AddTrauma(amount)` on a `TraumaShake` component on a camera child. Trauma decays on its own, shake is trauma squared by default, and `JuiceSettings.ShakeScale` lets an options menu turn it down or off.
- **Always:** route shake through one setting the player can lower to zero.

## easing

- **PrimeTween:** `Tween.LocalPosition(transform, endValue, duration, Ease.OutBack)`.
- **DOTween:** `transform.DOLocalMove(end, duration).SetEase(Ease.OutBack)`.
- **Feel:** an `MMF_Position` or `MMF_Scale` feedback with a curve.
- **None:** a coroutine that evaluates an `AnimationCurve` over unscaled time.

## squash

- **Feel:** a squash and stretch or scale feedback on the visual child, not the collider root.
- **PrimeTween:** `Tween.PunchScale(visual, strength, duration)`.
- **DOTween:** `visual.DOPunchScale(punch, duration)`.
- **JuicePack:** `SquashStretch.Pulse(amount)` on the visual child. It keeps volume by shrinking the other two axes as one axis grows.
- **Always:** animate a child that holds only visuals, so colliders and gameplay bounds stay put.

## particles

- Pool the effect, place it at the contact point, orient it along the hit normal, and call `Play()`. Use `Emit(count)` for bursts on a shared system.

## audio

- Play through one helper that picks a random clip from a small set and varies pitch slightly, and caps how many of the same sound play at once.

## permanence

- Leave decals, shells or debris and clear them on a cap (oldest first) or a timer. Pool them.

## haptics

- **Input System gamepad:** `Gamepad.current.SetMotorSpeeds(low, high)`, then set both back to 0 after the duration.
- **XR (any SDK through Unity XR):** `InputDevices.GetDeviceAtXRNode(XRNode.RightHand).SendHapticImpulse(0, amplitude, duration)`.
- **XR Interaction Toolkit:** a `HapticImpulsePlayer` and its `SendHapticImpulse(amplitude, duration)`.
- **JuicePack:** `HapticPulse.Play(amplitude, duration, HapticTarget.Gamepad)`. It stops gamepad rumble after the duration, so a missed stop cannot leave the controller buzzing, and `JuiceSettings.HapticsScale` lets players turn it down.

## Sources

- [Martin Jonasson and Petri Purho: Juice It or Lose It (2012)](https://www.youtube.com/watch?v=Fy0aCDmgnxg)
- [Squirrel Eiserloh: Juicing Your Cameras With Math (GDC 2016)](https://www.youtube.com/watch?v=tu-Qe66AvtY)
- [Unity Scripting API: XR InputDevice.SendHapticImpulse](https://docs.unity3d.com/ScriptReference/XR.InputDevice.SendHapticImpulse.html)
- [XR Interaction Toolkit: HapticImpulsePlayer](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.5/api/UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics.HapticImpulsePlayer.html)
