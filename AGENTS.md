# AGENTS.md

Guidance for AI agents working in **Slime's Revenge** (Unity mobile game).

## Repository layout

```
Assets/
  Scripts/
    Runtime/              # Gameplay (one asmdef: SlimesRevenge.Runtime)
      App/                # Menu, action log, popups, cards, run config
      Behavior/           # Unity Behavior graphs + Decide / Hunt / Moves
      Creatures/          # Slime, Bat, pack enemies, catalogs (retired: Rat/Cat/Dog/Scorpion)
      Localization/       # I18n + TextKey
      Status/             # StatusEffect hierarchy (innate / body / timed)
      Turns/              # GameSession, TurnManager, Combat, cell menu
      Volume/             # Substances, Volume, dominance, floor puddles
      World/              # Grid, terrain, GridPath (A* Pathfinding Project), Floor
    Editor/               # Build / play helpers (MobileBuilder, RunConfigPlayModeBridge)
  Tests/Editor/           # EditMode tests, mirrored by feature
  AstarPathfindingProject/# Aron Granberg A* Pathfinding Project (Free)
  Scenes/                 # Splash (bootstrap) → Main (menu) → Game
  Localization/Resources/ # Unity Localization string tables (English only)
  Resources/              # Runtime-loaded sprites (animals, status icons)
docs/                     # Feature / architecture notes, index in docs/README.md
scripts/                  # play.sh, stop.sh, build.sh, format.sh
.github/workflows/        # GameCI EditMode tests + mobile builds
.claude/rules/            # Agent rules (see below)
.claude/skills/           # Agent procedures (see below)
```

Domain docs (read before changing the matching feature):

| Topic | Doc |
| --- | --- |
| Dependency inversion (statuses + world↛player) | [docs/architecture/dependency-inversion.md](docs/architecture/dependency-inversion.md) |
| Mob AI (personality vs fear/hate) | [docs/behavior.md](docs/behavior.md) |
| Status effects | [docs/status-effects.md](docs/status-effects.md) |
| Strike vs puddle | [docs/strike-vs-puddle.md](docs/strike-vs-puddle.md) |
| Slime volume dominance | [docs/slime-dominance.md](docs/slime-dominance.md) |
| Action log | [docs/architecture/action-log.md](docs/architecture/action-log.md) |
| Popup cards | [docs/architecture/popup-cards.md](docs/architecture/popup-cards.md) |

## Agent rules and skills

Rules live in [`.claude/rules/`](.claude/rules/). Rules without `paths` always apply; the others attach when a matching file is read or edited.

| Rule | Intent |
| --- | --- |
| [`workflow`](.claude/rules/workflow.md) | Task flow, Definition of Done, reporting, git (base branch `dev`). |
| [`kiss-dry-yagni`](.claude/rules/kiss-dry-yagni.md) | Smallest change; simplification pass over the diff. |
| [`documentation`](.claude/rules/documentation.md) | `docs/`, feature notes after every turn, ADRs, `AGENTS.md`; open work, findings and questions to the user as GitHub Issues (no local plan files). |
| [`versions`](.claude/rules/versions.md) | Packages through Renovate; the Unity version changed by hand everywhere; vendored libraries. |
| [`repository-boundaries`](.claude/rules/repository-boundaries.md) | The repository is self-contained. |
| [`player-expectations`](.claude/rules/player-expectations.md) | The eight components players love, their ranking for this game, `p1`/`p2`/`p3` component labels on issues, backlog audit. |
| [`play-mode-unity`](.claude/rules/play-mode-unity.md) | Play Mode: `open -na`, never a child of the agent shell. |
| [`testing`](.claude/rules/testing.md) | What an EditMode test must prove; cleanup; no weakened checks. |
| [`unity`](.claude/rules/unity.md) | `.meta` files and GUIDs, scenes and prefabs, assemblies, CSharpier, sprite import. |
| [`behavior-astar-architecture`](.claude/rules/behavior-astar-architecture.md) | Mob turn AI: **Unity Behavior** chooses *what*, **A* Pathfinding Project** chooses *where*. No DIY chase heuristics. |
| [`dependency-inversion`](.claude/rules/dependency-inversion.md) | Statuses apply via hooks; board/occupied does not require a controlled player. |

Repository-only rules live in [`.agents/rules/`](.agents/rules/). They belong to the game and are read by every session that designs or balances it (lore, balance, the simulator, the game).

| Rule | Intent |
| --- | --- |
| [`design-and-balance`](.agents/rules/design-and-balance.md) | Reading simulator results (intervals, same-seed flips, bot changes) and designing (pillars, attention budget, teach before test, one owner per number). |

Skills live in [`.claude/skills/`](.claude/skills/):

| Skill | Use |
| --- | --- |
| [`editmode-tests`](.claude/skills/editmode-tests/SKILL.md) | Run the EditMode suite or a filter in batchmode and read the results XML. |
| [`fdr-enemy-sheet`](.claude/skills/fdr-enemy-sheet/SKILL.md) | Generate a creature sprite sheet in the FDR enemy layout and downscale it into `Assets/Art`. |

## Board vs controlled

- **Board** = `World` + unified `GameSession.occupied` (every living body).
- **Controlled** = optional input (`TurnManager.Controlled` / `ControlledCell`). Hunt sims use board-only + `TakeTurn(..., player: null)`.
- Details: [docs/architecture/dependency-inversion.md](docs/architecture/dependency-inversion.md) (World ↛ player).

## Engineering discipline

- Prefer the smallest change that matches existing patterns in `Assets/Scripts/Runtime`.
- Do not invent parallel AI brains, custom A* grids, or combat `if (status is Poisonous)` switches when hooks already exist.
- Keep personality → slime only; fear/hate → mob↔mob only. There is **no** `FearsSlimes` status.
- Do not pad maps or hide a fake slime to “disable” Aggressive during mob↔mob hunts — omit the player instead.
- Address the user as **Oleg** when chatting in this project (user preference).

## Unity version

**Unity 6000.5.10f1**. Bundle id: `com.trejgun.slimesrevenge`.

Default local editor path on this machine:

```text
/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity
```

Override with `UNITY_EDITOR` for builds (`scripts/build.sh`).

## Play in Editor (agents)

**Always** use these scripts. Do **not** invoke Unity `-executeMethod` by hand or scrape `Logs/play-*.log` to decide if Play Mode is up — `play.sh` already waits for readiness and returns an exit code.

The **agent shell is not a place to own the editor**. Starting `Unity &` there dies with the turn (SIGHUP) while stdout still said `READY`. `play.sh` therefore launches via **`open -na` Unity.app** (LaunchServices), outside that shell. Rule: [`.claude/rules/play-mode-unity.md`](.claude/rules/play-mode-unity.md). If the user says Unity is not open, believe them and run `play.sh` again.

```bash
./scripts/play.sh              # Splash → Main menu
./scripts/play.sh --duel       # Game duel (Bat, default water loadout)
./scripts/play.sh --campaign   # Game campaign (generated level 1, Normal)
./scripts/stop.sh              # quit this project's Unity Editor (finds by -projectPath; no PID file)
```

| Exit code | Meaning |
| --- | --- |
| `0` | Ready — stdout contains `READY: … ([PlayReady] …)`. Unity stays running in the background. |
| non-zero | Fail / timeout / wrong mode — see the `FAIL:` line; details in `Logs/play-*.log`. |

`stop.sh` exit codes:

| Exit code | Meaning |
| --- | --- |
| `0` | Stopped (or already not running) — stdout `STOPPED: …` |
| non-zero | Still running after TERM/KILL — stdout/stderr `FAIL: …` |

- Ready markers (written by the game/editor, consumed only by `play.sh`): `[PlayReady] Splash`, `[PlayReady] Duel 15x5`, `[PlayReady] Campaign <width>x<height>` (the generated level's size).
- `play.sh` stops any prior editor for this project, clears `Temp/__Backupscenes` + `Assets/_Recovery`, then launches.
- Optional: `PLAY_READY_MAX_SEC` (default `300`), `UNITY_EDITOR`.
- `RunConfig` for `--duel` / `--campaign` survives play-mode domain reload via Editor `SessionState` (`RunConfigPlayModeBridge`) — **no disk files**.
- The Play request itself also lives in `SessionState` (`MobileBuilder.PlayScene`) and is resumed from `[InitializeOnLoadMethod]` once the editor is idle; the `[Play]` / `[PlayReady] Splash` lines come from a `playModeStateChanged` handler subscribed the same way. Any subscription made before a script reload is lost, so never rely on `delayCall` or a one-off subscription here.
- The scripts resolve the project with `pwd -P`, so they find the editor even when called through the old symlinked checkout path.

Agent rules:
- After `./scripts/play.sh …`, trust exit `0` + the `READY:` line. Do **not** poll Unity logs yourself.
- After `./scripts/stop.sh`, trust exit `0` + `STOPPED:`. Do **not** `pgrep` / scrape logs to double-check.
- If the **user** says Play Mode / the editor is not open, that overrides `READY` from an earlier turn. Run `play.sh` again. Do not argue from `pgrep`.

## Setup

1. Open the project in Unity Hub with editor **6000.5.10f1**.
2. Wait for script compile (packages: Unity Behavior, A* Pathfinding Project under `Assets/`).
3. Activate a Unity license for batchmode / CI.
4. (Optional) C# formatting — needs a local **dotnet** SDK **8+** (CSharpier 1.x):

```bash
export PATH="$HOME/.dotnet:$PATH"   # if dotnet is only under ~/.dotnet
dotnet tool restore
./scripts/format.sh          # format Assets/Scripts + Assets/Tests
./scripts/format.sh check    # CI-style check, no writes
```

Enable the pre-commit hook once per clone:

```bash
git config core.hooksPath .githooks
```

Config: [`.csharpierrc.json`](.csharpierrc.json), ignore: [`.csharpierignore`](.csharpierignore). Vendor tree `Assets/AstarPathfindingProject/` is excluded.

## Testing (EditMode)

Tests are NUnit EditMode under `Assets/Tests/Editor`. CI runs them via GameCI (`.github/workflows/test.yml`), but CI on pull requests is temporarily off ([docs/ci.md](docs/ci.md)): run them and `./scripts/format.sh check` locally before a PR.

Agents: the [`editmode-tests`](.claude/skills/editmode-tests/SKILL.md) skill runs them and reads the results XML.

### Full EditMode suite (local batchmode)

```bash
UNITY="/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity"
"$UNITY" -batchmode -nographics \
  -projectPath "$(pwd)" \
  -runTests -testPlatform EditMode \
  -testResults "$(pwd)/Logs/editmode-results.xml" \
  -logFile "$(pwd)/Logs/editmode.log"
```

### Focused filter

```bash
UNITY="/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity"
"$UNITY" -batchmode -nographics \
  -projectPath "$(pwd)" \
  -runTests -testPlatform EditMode \
  -testFilter "SlimesRevenge.Tests.BehaviorRulesTests" \
  -testResults "$(pwd)/Logs/focused-results.xml" \
  -logFile "$(pwd)/Logs/focused.log"
```

### Test output (agents)

- Prefer writing Unity logs under `Logs/` with `-logFile` / `-testResults`.
- Do **not** use `head` / `tail` to truncate the only evidence of a run; use `tee` if you need a copy, then summarize from the XML/log file.
- Never claim green without the results XML (or full log) for that run.

Useful focused suites while touching AI / pathfinding:

| Filter prefix | Covers |
| --- | --- |
| `SlimesRevenge.Tests.BehaviorRulesTests` | Duel approach / personality contract |
| `SlimesRevenge.Tests.BehaviorGraphBindOwnerProofTests` | Behavior bind / Actor |
| `SlimesRevenge.Tests.EnemyHuntSimulationTests` | Corridor / maze / DoT doors |
| `SlimesRevenge.Tests.GridPathTests` | A* grid paths |
| `SlimesRevenge.Tests.PathfindingPursuitTests` | Pursuit memory, puddle penalties |

## Builds

```bash
./scripts/build.sh Android   # -> Build/Android/SlimesRevenge.apk
./scripts/build.sh iOS       # -> Build/iOS (Xcode project for a device)
./scripts/build.sh iOSSimulator  # -> Build/iOS-Simulator
```

See [README.md](README.md) for CI secrets and GameCI workflows.

## Review checklist (AI / combat / status)

Before finishing a change in Behavior, World pathfinding, Combat, or Status:

1. Does Decide still go through Unity Behavior graphs (`CreaturePolicyGraphs` / `CreatureBrain`)?
2. Does movement still go through `GridPath` → A* Pathfinding Project (no ring-scan “best toward” chase)?
3. Did Combat / CreatureMoves gain a new `if (status is X)`? If yes, move the behavior onto `StatusEffect` hooks instead.
4. Are fear/hate still status-driven (`IsPrey` / `IsPredator`) rather than hardcoded in Combat?
5. Did you run the focused EditMode filter for the area you touched?
