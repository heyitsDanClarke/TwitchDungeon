# TwitchDungeon

A 2D top-down dungeon crawler where Twitch chat votes shape the run. Viewers type
`#ice` / `#fire` to pick the dungeon element and `#hammer` / `#dagger` / `#spear`
to pick the player's weapon; the boss room (Cerberus) also changes with votes.

Originally built in 2017 on Unity 5.5.1f1 as `Twitch_LevelBuilder`. This repo is a
copy with the full history, being brought up to a modern Unity. The original repo
is left untouched and nothing here should be pushed to it.

## Current state

- **Unity version:** 6000.3.29f1 (Unity 6.3 LTS), Built-in Render Pipeline.
- **Branch:** the upgrade lives on `unity-6-upgrade`; `master` is still the
  untouched 5.5.1f1 project.
- **Compiles:** yes, with zero errors in a headless batch-mode import.
- **Not yet verified:** nobody has opened the scenes or pressed Play in the new
  editor. Expect missing references, physics/sprite import differences, and UI
  layout drift to show up there.
- **Not yet done:** the code review of the game scripts (the last planned step).

## What the upgrade changed

- Added `Packages/manifest.json` with the built-in modules plus `com.unity.ugui`
  and `com.unity.2d.sprite` (5.5 had no package manager; the UI package is why
  the first import failed).
- Unity's API updater rewrote the game scripts (e.g. `transform.FindChild` →
  `transform.Find`).
- Hand-patched two A* Pathfinding editor files for the removed
  `Handles.DrawCapFunction` / `SphereCap` / `CylinderCap` APIs.
- Sprite `.meta` files and project settings were reserialised by the new editor.

## Layout

| Path | What it is |
| --- | --- |
| `Assets/Scripts` | The game code (23 scripts). `Dungeon.cs` generates the level, `Poll.cs` reads chat votes, `Player.cs`, `MonsterAI.cs`, `Cerberus.cs`, `EyeBat.cs` are the actors. |
| `Assets/Scenes` | `Main.unity` (menu) and `Dungeon.unity` (game) are in the build; `Particle testing.unity` is a scratch scene. |
| `Assets/Plugins/AstarPathfindingProject`, `Assets/AstarPathfindingEditor` | A* Pathfinding Project 3.8.8 (free, 2017). Third-party. |
| `Assets/TwitchChatter` | TwitchChatter 1.1.2, a third-party Twitch IRC client shipped as a precompiled DLL. |
| `Assets/EffectExamples` | Third-party particle effects pack. |

## Known risks and next steps

1. **Open `Main.unity` and `Dungeon.unity` in the editor and play through.** This
   is the real test of the upgrade.
2. **TwitchChatter 1.1.2** is a 2017 DLL. It loads, but whether it can still
   connect to Twitch chat is untested. The game only uses
   `TwitchChatClient.singleton.JoinChannel`, `AddChatListener` and
   `RemoveChatListener`, so a small replacement IRC client is a realistic
   fallback. The OAuth token is set in `TwitchChatClient.cs` and is a
   placeholder; never commit a real one.
3. **A\* Pathfinding 3.8.8** compiles with deprecation warnings. Used by
   `Dungeon.cs`, `Box.cs`, `MonsterAI.cs` and `Player.cs`. Replacing it with the
   current free 4.x release is the clean fix if it misbehaves at runtime.
4. **Code review** of `Assets/Scripts` once the game runs.

## Running a headless compile check

```bash
"/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity" -batchmode -quit -projectPath . -logFile upgrade.log
```

Exit code 0 and no `error CS` lines in the log means the scripts compile.

## Conventions

- Commit messages are a single short imperative line: no body, no trailers, no
  co-author lines.
- Pull requests are title only unless asked otherwise.
