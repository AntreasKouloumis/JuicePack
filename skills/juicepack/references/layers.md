# Feedback layers

Each layer is one way a game answers a player's action. Findings name a layer by its id. For each layer: what it is, how to spot it in a Unity project, the sign that it is overdone, and the source.

Steve Swink defines game feel as real-time control of virtual objects in a simulated space, with interactions emphasised by polish. These layers are the polish. They emphasise an action that already works; they cannot fix controls that respond late or wrongly, so check response first (see `response` below).

## response: the action happens at once

- **What:** The time from input to the first visible change. Everything else rests on it.
- **Spot it:** Input read in `FixedUpdate` only, actions queued behind animations with no early frame, `Animator` transitions with exit time on an attack, input polled after the logic that uses it.
- **Overdone:** not applicable. If response is slow, report it first and say the other layers will not hide it.
- **Source:** [Steve Swink: Game Feel (2008)](https://shop.elsevier.com/books/game-feel/swink/9780123743282)

## hitstop: freeze on impact

- **What:** The game, or the two objects involved, freeze for a few frames when a hit lands. It sells weight and makes the moment readable.
- **Spot it:** writes to `Time.timeScale` near damage code, `MMF_FreezeFrame` in Feel, or a per-object pause of animators and velocity. Absent if hits apply damage with no pause anywhere.
- **Overdone:** every small hit freezes, or freezes stack so combos stutter; input is dropped during the freeze. Scale the stop with the hit's strength. Sakurai's techniques include shaking the character that was hit more than the attacker, keeping the hitbox still while shaking, decreasing the shake as the stop runs, and controlling the amount per move.
- **Source:** [Masahiro Sakurai: Eight Hit Stop Techniques](https://www.youtube.com/watch?v=tycbMSjDDLg)

## shake: camera or screen shake

- **What:** The view jolts to signal force. Squirrel Eiserloh's model keeps a trauma value from 0 to 1 that impacts add to and that decays over time; the shake is trauma squared or cubed, driven by smooth noise. In 3D, prefer rotational shake; in 2D, rotation and translation both work.
- **Spot it:** `Random.insideUnitSphere` on the camera position (jittery), Cinemachine Impulse sources, `MMF_CameraShake`, PrimeTween `Tween.ShakeCamera`, DOTween `DOShakePosition`.
- **Overdone:** shake on every shot, shake that does not decay, shake in VR, or no setting to turn it down. The Xbox Accessibility Guidelines ask games to avoid camera shake or let players disable it. Reports without an intensity setting are a finding.
- **Source:** [Squirrel Eiserloh: Math for Game Programmers, Juicing Your Cameras With Math (GDC 2016)](https://www.youtube.com/watch?v=tu-Qe66AvtY), [Xbox Accessibility Guideline 117](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117)

## easing: motion that accelerates and settles

- **What:** UI and objects move with acceleration, overshoot and settle, instead of linear or instant changes.
- **Spot it:** `transform.position =` jumps, `Vector3.Lerp(a, b, t)` with linear `t`, UI panels toggled with `SetActive` and no transition. Present if a tween library animates them with an ease.
- **Overdone:** transitions that block input, menus that take longer than a few tenths of a second, everything bouncing.
- **Source:** [Martin Jonasson and Petri Purho: Juice It or Lose It (2012)](https://www.youtube.com/watch?v=Fy0aCDmgnxg)

## squash: squash and stretch

- **What:** A brief scale change along the direction of force, keeping volume roughly constant, on jumps, landings, hits and pickups.
- **Spot it:** scale tweens on impact (`DOPunchScale`, `Tween.PunchScale`, `MMF_SquashAndStretch`), or none at all on bodies that collide and land.
- **Overdone:** shapes that wobble at rest, or squash on objects whose shape the player must read precisely (hitboxes, platforms).
- **Source:** [Martin Jonasson and Petri Purho: Juice It or Lose It (2012)](https://www.youtube.com/watch?v=Fy0aCDmgnxg)

## particles: bursts, trails and impact marks

- **What:** Sparks, dust, debris and muzzle flashes at the moment and place of the action.
- **Spot it:** `ParticleSystem.Play` or `Emit` in action code, VFX Graph events, pooled effect prefabs.
- **Overdone:** effects that hide enemies or the player, or that cost frame time (check with HitchHunt).
- **Source:** [Jan Willem Nijman: The Art of Screenshake (2013)](https://www.youtube.com/watch?v=AJdEqssNZ-U)

## audio: a sound for every action

- **What:** Each action has a sound, with small pitch and volume variation so repeats do not grate, and bigger actions sound bigger.
- **Spot it:** `AudioSource.PlayOneShot` in action code, FMOD or Wwise events, `MMF_Sound`. Missing if an action calls no audio at all; flat if every repeat plays the same clip at the same pitch.
- **Overdone:** the same loud clip many times a second, no limit on how many play at once.
- **Source:** [Jan Willem Nijman: The Art of Screenshake (2013)](https://www.youtube.com/watch?v=AJdEqssNZ-U)

## permanence: the world remembers

- **What:** Shells, scorch marks, bodies and debris that stay for a while, so the player sees what they did.
- **Spot it:** effects and corpses destroyed right away, no decals, no pooled leftovers.
- **Overdone:** leftovers that never clear and cost frame time or memory.
- **Source:** [Jan Willem Nijman: The Art of Screenshake (2013)](https://www.youtube.com/watch?v=AJdEqssNZ-U)

## haptics: rumble and controller vibration

- **What:** Gamepad rumble or XR controller impulses, scaled to the action.
- **Spot it:** `Gamepad.SetMotorSpeeds` in the Input System, `InputDevice.SendHapticImpulse` for XR, `HapticImpulsePlayer` in the XR Interaction Toolkit. Absent if a gamepad or XR game has none.
- **Overdone:** constant rumble, rumble that never stops (a missed stop call), no setting to turn it off.
- **Source:** [Unity Scripting API: XR InputDevice.SendHapticImpulse](https://docs.unity3d.com/ScriptReference/XR.InputDevice.SendHapticImpulse.html)
