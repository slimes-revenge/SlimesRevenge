# Docs

Knowledge notes about the game and the code.

## Design

- [design/README.md](design/README.md) — the game design document: idea, mechanics, enemies, levels, balance, art brief. Written before the code.

## Game

- [creatures.md](creatures.md) — the cast: hit points, armor, substances, devouring corpses.
- [behavior.md](behavior.md) — mob AI: personality toward the slime, fear/hate between mobs.
- [status-effects.md](status-effects.md) — status catalog: strike, puddle, dominance, innate.
- [slime-dominance.md](slime-dominance.md) — dominant substance (≥ 60% of the current volume) and its statuses.
- [strike-vs-puddle.md](strike-vs-puddle.md) — what a strike applies versus a floor puddle.
- [slime-appearance.md](slime-appearance.md) — the slime's look from its volume, sheets and walk frames.
- [puddles.md](puddles.md) — floor puddles.
- [localization.md](localization.md) — strings through `I18n` / Unity Localization; English only for now, how to add a language.
- [armor.md](armor.md) — armor, corrosion, damage reduction.
- [cell-menu.md](cell-menu.md) — the cell action menu.
- [softcore-revive.md](softcore-revive.md) — defeat in Softcore vs Iron Man, how the mode is chosen, what a revive restores.
- [difficulty.md](difficulty.md) — Easy / Normal / Hard for a campaign run and what each changes.
- [level-generator.md](level-generator.md) — how a campaign level is built: a chain of rooms and corridors, sized by level and difficulty.

## Architecture

- [architecture/dependency-inversion.md](architecture/dependency-inversion.md) — statuses apply via hooks; the board does not need a controlled player.
- [architecture/action-log.md](architecture/action-log.md) — the action log.
- [architecture/popup-cards.md](architecture/popup-cards.md) — popup cards.

## Project

- [unity-mcp.md](unity-mcp.md) — MCP for Unity: an Editor bridge for MCP clients, how its server is started (HTTP `127.0.0.1:8080/mcp` or stdio), what reaches builds.
- [ci.md](ci.md) — GitHub Actions (temporarily off on pull requests): EditMode tests, the CSharpier format check, mobile builds on PRs to `main`.
