<p align="center"><img src=".github/icon.png" width="96" alt="JuicePack"></p>

# JuicePack

Game feel audit for Unity, from hitstop to haptics.

**Pack a punch.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Lists every player action in a Unity project and follows each one to the line where it takes effect.
- Checks nine feedback layers per action: response, hitstop, shake, easing, squash and stretch, particles, audio, permanence and haptics.
- Flags what is missing, weak or overdone, including shake with no off switch and rumble that never stops.
- Fixes it with the library the project already uses (Feel, PrimeTween, DOTween, Cinemachine), and adds the JuicePack package only for what those lack.

## Install

**Agent skill.** In the open [Agent Skills](https://agentskills.io) format, so it runs in Claude Code, Codex, Cursor, GitHub Copilot and other agents that read SKILL.md files. Copy `skills/juicepack` into your agent's skills folder (for Claude Code: `.claude/skills/`), or:

```
npx skills add AntreasKouloumis/JuicePack
```

**Unity package (optional).** Hitstop, trauma shake, squash and stretch, and one-call haptics, each with a player setting. In Unity, **Window > Package Manager > + > Install package from git URL...**:

```
https://github.com/AntreasKouloumis/JuicePack.git?path=/Packages/com.ludograde.juicepack
```

Requires Unity 6.0 or newer. Gamepad rumble needs the Input System package; XR haptics use Unity XR.

## Use

Ask your agent why an action feels flat, or run `/juicepack` in Claude Code on one action, a folder or the whole project. You get an action-by-layer table, findings in the [LudoGrade findings format](https://github.com/AntreasKouloumis/LudoGrade/blob/main/FINDINGS.md), and fixes in your project's own library.

## Sources

- [Martin Jonasson and Petri Purho: Juice It or Lose It (2012)](https://www.youtube.com/watch?v=Fy0aCDmgnxg)
- [Jan Willem Nijman: The Art of Screenshake (2013)](https://www.youtube.com/watch?v=AJdEqssNZ-U)
- [Squirrel Eiserloh: Juicing Your Cameras With Math (GDC 2016)](https://www.youtube.com/watch?v=tu-Qe66AvtY)
- [Masahiro Sakurai: Eight Hit Stop Techniques](https://www.youtube.com/watch?v=tycbMSjDDLg)
- [Steve Swink: Game Feel (2008)](https://shop.elsevier.com/books/game-feel/swink/9780123743282)
- [Xbox Accessibility Guideline 117: visual distractions and motion settings](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117)

## Status

In development. Skill, references and package are in place; the Flat Breakout sample is in place for the audit; the juiced version and the eval come next.

## License

MIT. See [LICENSE](LICENSE).
