# JuicePack

Game feel audit for Unity, from hitstop to haptics.

**Pack a punch.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Checks how your game answers player input: hitstop, screenshake, squash and stretch, particles, sound and haptics.
- Points out actions that land with no feedback, and feedback that drowns out the action.
- Reports each finding with a severity, the evidence, its source and a fix.

Built on published game feel work by Martin Jonasson and Petri Purho, Jan Willem Nijman and Steve Swink.

## How it works

An agent skill in the open [Agent Skills](https://agentskills.io) format, plus a Unity package. The skill runs in any agent that reads SKILL.md files, including Claude Code, Codex, Cursor and GitHub Copilot. The package works in the Unity Editor without an agent.

## Status

In development.
