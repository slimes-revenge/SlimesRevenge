# Difficulty

A campaign run has a difficulty: Easy, Normal or Hard (`Difficulty`). It is separate from the death mode (`GameMode`): Hard is not Iron Man.

## Entry points

- Main menu → Campaign → a difficulty screen with Easy / Normal / Hard. The choice starts the run (`RunConfig.SetCampaign(difficulty)`).
- `RunConfig.Difficulty` carries it into the Game scene. The editor's domain reload keeps it (it is part of the exported `RunConfig` payload). A duel always runs at Normal.
- `DifficultyRules` holds what a difficulty changes; `WorldView` applies it to every enemy it places on a campaign level (`DifficultyRules.ApplyTo`).

## What it changes

- Enemy vision: `DifficultyRules.EnemyVision` — 2 / 3 / 4 cells (balance's working values, `docs/design/level-generator.md#size`).

The rest of the difficulty levers in the design (start volume and capacity, enemy HP and bite, room size, enemies per room, mimic chance, hunters) arrive with the features that own them; their issues are listed in `docs/design/implementation-status.md`.
