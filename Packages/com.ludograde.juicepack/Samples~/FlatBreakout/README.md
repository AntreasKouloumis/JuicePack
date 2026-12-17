# Flat Breakout

Breakout with no game feel at all, as the "before" for a JuicePack audit: no hitstop, no shake, no easing, no particles, no sound, no squash and stretch, and nothing that stays behind after a hit.

## Use

1. Import the sample from **Window > Package Manager > JuicePack > Samples**.
2. Pick **Tools > JuicePack Lab > Build Flat Breakout Scene**. It saves `Assets/JuicePackLab/FlatBreakout.unity`.
3. Press Play. Move with the mouse or A and D, click or press Space to launch, press R to restart.

## Auditing it

Ask your agent to audit the game feel of `FlatBreakout.cs`, or run `/juicepack` in Claude Code. The player actions are launch, paddle hit, wall hit, brick broken, ball lost, board cleared and game over. Each one is a C# event on `FlatBreakout`, so fixes can attach without changing the game's rules.

Save the audited version as a second scene, so the flat and juiced builds can be compared side by side.
