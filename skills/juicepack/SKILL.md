---
name: juicepack
description: Audits game feel in a Unity project, action by action, for feedback that is missing, weak or overdone (hitstop, shake, easing, squash and stretch, particles, audio, permanence, haptics), and fixes it with the tween or feedback library the project already uses. Use when the user says the game feels flat, floaty, has no punch or no weight, asks about juice or game feel, or wants an action to feel better.
---

# JuicePack

Every player action should answer back. JuicePack lists the actions in a Unity project, checks which feedback layers each one has, reports what is missing, weak or overdone, and fixes it with the tools the project already uses. Report in the LudoGrade findings format.

Feedback emphasises an action that works; it cannot rescue one that responds late. Check response first.

## What you need

- The Unity project, or the scripts for the action in question.
- Which actions matter most. If the user names one ("the sword swing feels weak"), audit that one. If they say "the whole game", start with the action the player does most.
- The platform: gamepad, mouse and keyboard, touch or XR. It decides which layers apply (no camera shake in XR; haptics only where there is a device to rumble).

## Step 1: List the actions

Find what the player does and what the world does back. Read input handling (Input System actions, `Input.GetButton`, XR interactors) and follow each input to the code that runs it. List each action once: jump, land, attack, hit an enemy, take damage, pick up, open a menu, buy.

For each action, note where in the code it happens: the file, the method and the line where the action takes effect. That line is where feedback belongs.

## Step 2: Detect the tools

Before suggesting any fix, find which feedback and tween libraries the project uses: Feel, PrimeTween, DOTween, Cinemachine impulse, or none. How to tell is in [references/fix-recipes.md](references/fix-recipes.md). Also note an existing options menu or settings class, since shake and haptics need a player setting.

## Step 3: Map the layers per action

For each action, check every layer in [references/layers.md](references/layers.md): response, hitstop, shake, easing, squash, particles, audio, permanence, haptics. Mark each as:

- `present`: the code or scene does it, at a strength that fits the action.
- `missing`: nothing does it, and the action would benefit.
- `weak`: it exists but is too small to notice, or identical on every repeat.
- `overdone`: it hits the "overdone" sign in layers.md.
- `n/a`: the layer does not fit this action or platform. Not every action needs every layer: a menu click needs audio and easing, not hitstop.

Show the result as a table, one row per action, one column per layer. Base every mark on code or scene evidence and quote the file and line. If a layer is set up in a scene or prefab you cannot read, say so and mark it `unknown`.

Weigh the actions against each other. The strongest action should get the strongest feedback; if a light jab shakes as much as a finisher, the finisher has nowhere to go.

## Step 4: Write the findings

One finding per action and layer gap, merged when the same fix covers several actions. Use [references/findings-format.md](references/findings-format.md). JuicePack ids are `JP-001`, `JP-002` and so on, and `version` is `0.1.0`. When you write the findings to a file, write the JSON object with `tool`, `version`, `target` and `findings`.

**Severity:**

- `critical`: the action the player does most has slow response, or has no feedback in any layer.
- `major`: a core action is missing a layer that its genre relies on (hitstop or shake on a heavy hit, audio on any action), or a layer is overdone in a way that hurts readability or comfort (shake with no off switch, shake in XR, rumble that never stops).
- `minor`: a secondary action is missing a layer, or a layer is weak or repeats identically.
- `info`: a taste call, or a layer the user may want later.

**Confidence:** `high` when the code shows the gap; `medium` when the layer could live in a scene or prefab you could not inspect; `low` when it is a matter of taste.

**Evidence** names the action, the file and line where it takes effect, and what is or is not there. **Fix** comes from [references/fix-recipes.md](references/fix-recipes.md) in the project's own library, with the values to start from. **Source** is the layer's source.

## Step 5: Present and fix

1. One line: how many actions, how many layer gaps, and the findings by severity.
2. The action and layer table.
3. The findings, sorted by severity, then by how often the player does the action.

Offer to apply the fixes. When you do:

- Use the project's library. Add the JuicePack package only for what the project's tools lack (hitstop, trauma shake, squash and stretch, haptics). Install it from `https://github.com/AntreasKouloumis/JuicePack.git?path=/Packages/com.ludograde.juicepack`, after asking.
- Put feedback calls where the action takes effect, not in input code, so the feedback matches what happened.
- Route shake and haptics through one player setting (the package's `JuiceSettings`, or the project's own options). Never add shake without a way to turn it down.
- Animate visual children, not collider roots.
- Ask the user to play the action before and after, since feel is judged in play.

## Limits

- JuicePack reads code and data. It cannot feel the game; final tuning is a play-and-adjust loop with the user.
- Frame cost of effects is HitchHunt's job; design incentives are WaterCrack's. XR comfort rules are in SteadyHead.
