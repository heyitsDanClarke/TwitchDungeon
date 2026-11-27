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
  layout drift to show up there. The code-review fixes below are likewise only
  compile-checked, not play-tested.
- **Code review:** a first pass over `Assets/Scripts` is done; see
  [Code review](#code-review).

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
4. **Work through the open review findings** listed under
   [Code review](#code-review).

## Code review

A read-through of all 23 scripts in `Assets/Scripts`, done after the upgrade.

### Fixed

- **Freeze/burn never stopped properly** (`MonsterAI`, `EyeBat`, `Cerberus`).
  `StopCoroutine(Burn())` built a new enumerator and stopped nothing, so
  overlapping freezes ratcheted an enemy's speed down permanently. Effects are
  now tracked by handle and reset from a stored base speed on every hit.
- **EyeBat freeze typo.** It slowed `seekSpeed` twice, never slowed `swoopSpeed`,
  then restored `seekSpeed` to the swoop speed, so a frozen bat came back
  permanently faster.
- **Pausing broke status effects.** `EyeBat` and `Cerberus` called
  `StopAllCoroutines()` while the pause menu was open, killing a freeze mid-way
  and leaving the enemy slowed and tinted forever. They now cancel only their
  swoop/attack routine.
- **Double kills.** A weapon hit and a burn tick could both run `DestroyEnemy`,
  dropping loot (or the boss exit and 1000 points) twice. Guarded.
- **Possible freeze on enemy death.** The shard-drop search was an unbounded
  `while (true)` duplicated in two files. It is now one capped helper,
  `Dungeon.FindShardDropPosition`.
- **Exceptions thrown every frame.** `HealthOnMonster` and the boss bar in
  `PlayerUI` used caught `NullReferenceException`s as control flow on every
  frame. Replaced with cached lookups and null checks.
- **Pause/resume velocities were locale-dependent** (`DungeonUI`). Velocities are
  stored as an `"x,y"` string, which broke on systems using a comma decimal
  separator. Now formatted and parsed with the invariant culture. Also replaced
  the deprecated `FindObjectsOfType`.
- **Leaked UI object per chat vote** (`Poll`). Each shout bubble created a
  template GameObject, cloned it, and never destroyed the template.
- **`Poll` crashed without a Twitch client** and its duplicate guard destroyed
  the existing instance instead of the new one.
- **`MonsterAI` pathing** started two path requests at once and recursed through
  coroutines; it is now a single loop that tolerates a missing player.
- **`SoundController.PlaySingle`** inherited whatever random pitch the previous
  effect left behind.

### Open (not changed)

- **`Poll.ResetVoteWeapon`** recomputes the displayed weapon from the old vote
  counts before zeroing them, so the "next weapon" shown after a reset is last
  round's winner. Unclear whether that is intended.
- **Debug cheat keys** `1`-`4` in `Player.FixedUpdate` switch weapons, and
  `GetKeyDown` inside `FixedUpdate` misses presses.
- **Hard-coded default channel** `uldrendan` in `GameMaster.Awake`.
- **UI text used as state.** Weapon timer, health bars and saved velocities live
  in `Text` components and are re-parsed every frame.
- **Pause checks** are a repeated `DungeonUI.Instance.transform.Find("Pause Menu")`
  in a try/catch across about ten scripts. Timers use `WaitForSeconds`, so burn
  and freeze keep ticking while paused.
- **`Dungeon.cs` generation** (1,800 lines) was only skimmed. Spawn loops such as
  `SpawnLargeMonster` have no exit if no tile qualifies, and `FloodFill` uses a
  caught `IndexOutOfRangeException` that skips the remaining neighbours.
- **Cerberus spawns two eye bats every 4 seconds with no cap.**
- **Singletons** (`Player`, `Dungeon`, `PlayerUI`, `DungeonUI`) are set in a mix
  of `Awake` and `Start`, and scripts reach into each other's public fields
  freely.

## Running a headless compile check

```bash
"/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity" -batchmode -quit -projectPath . -logFile upgrade.log
```

Exit code 0 and no `error CS` lines in the log means the scripts compile.

## Conventions

- Commit messages are a single short imperative line: no body, no trailers, no
  co-author lines.
- Pull requests are title only unless asked otherwise.
