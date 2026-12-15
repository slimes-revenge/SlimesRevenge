# Player expectations

**Status:** Working (2026-12-15) — the ranking for this game below is derived from the pillars in [vision.md](vision.md); it waits for the user's agreement.

What players say they love in games, used to decide where the work goes. Source: a talk by World-First Method (Instagram reel, 2026-12-08): Steam comments and Metacritic reviews of every game were parsed by genre, the phrases that say what a game has or lacks were grouped by topic, and the same eight topics came out for every genre. The genre changes only their order.

## The eight components

| Component | What players mean | In Slime's Revenge |
| --- | --- | --- |
| **Challenge** | The game tests you; winning is earned | Difficulty levels by required mechanics, Hard, Iron Man, enemies, balance |
| **Guns and destruction** | Weapons that feel strong; the world breaks | Strikes and spits; fire and reactions that wreck a room |
| **Superpowers** | Abilities beyond the ordinary | Affinity and dominance perks, liquid reactions as powers |
| **Brain work** | Planning, puzzles, clever combinations | Chemistry, traps, thrift, turning enemies on each other, one decision per turn |
| **Loot** | Finding things worth having | Curios, chests, fountains, rare liquids, corpses to drink |
| **Character progression** | The hero grows and changes | The body grows; what you drink changes what you are |
| **Believable world** | A place that holds together | The river route, biomes, enemies that live by their nature |
| **Story** | A narrative worth following | The premise and the climb to the alchemist |

## The six genres from the source

Order of importance per genre: 1–3 must have, 4–5 should have, 6–8 only for a big-budget (AAA) game.

| # | First-person shooter | Team arena shooter | Third-person action | Fantasy quest | Stealth RPG | City builder |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Challenge | Challenge | Challenge | Believable world | Brain work | Believable world |
| 2 | Guns and destruction | Brain work | Guns and destruction | Story | Challenge | Brain work |
| 3 | Superpowers | Guns and destruction | Brain work | Character progression | Loot | Story |
| 4 | Brain work | Superpowers | Loot | Brain work | Story | Character progression |
| 5 | Loot | Character progression | Character progression | Superpowers | Character progression | Challenge |
| 6 | Character progression | Loot | Story | Loot | Superpowers | Loot |
| 7 | Believable world | Story | Believable world | Challenge | Believable world | Superpowers |
| 8 | Story | Believable world | Superpowers | Guns and destruction | Guns and destruction | Guns and destruction |

## Ranking for Slime's Revenge

The game is a turn-based tactics roguelike, which is not one of the six. The closest is the stealth RPG (brain work and challenge on top); the order below comes from the pillars instead of a borrowed column.

| Rank | Tier | Component | Why, from [vision.md](vision.md) |
| --- | --- | --- | --- |
| 1 | Must | Brain work | Pillars 2, 4, 5, 6: chemistry over arithmetic, make the room fight for you, thrift is skill, a turn is a decision |
| 2 | Must | Challenge | Difficulty changes what the player has to do; Hard and Iron Man; the mechanic ladder |
| 3 | Must | Character progression | Pillars 1 and 3 and the core loop: leave every fight bigger or different |
| 4 | Should | Superpowers | Affinity and dominance perks are what a build becomes |
| 5 | Should | Loot | Curios, chests and fountains feed the core loop |
| 6 | Later | Believable world | Biomes and the route matter, but small rooms carry the game |
| 7 | Later | Guns and destruction | Strikes are a cost, not a power fantasy; no destructible scenery planned |
| 8 | Later | Story | "Not a story-heavy game: the story frames the run" |

## Where the design work goes today

Each design section tagged with its main component (one tag each; vision, tools and the design guard are framework, not content):

| Component | Tier | Sections | Count |
| --- | --- | --- | --- |
| Brain work | Must | turn-structure, substances, actions, statuses | 4 |
| Challenge | Must | combat, enemies, levels, level-generator, progression (mechanic ladder), balance | 6 |
| Character progression | Must | volume, growth | 2 |
| Superpowers | Should | affinity | 1 |
| Loot | Should | curios | 1 |
| Believable world | Later | route, art-brief | 2 |
| Guns and destruction | Later | — | 0 |
| Story | Later | — | 0 |

12 of 16 content sections serve the three must-have components, so the design effort matches the ranking. Things to watch: the optional places in the level generator (arenas, secret rooms, chests) are loot and world work and should not grow past the core; character progression has only two sections for a must-have component.

## How to use it

The agent rule [`player-expectations`](../../.claude/rules/player-expectations.md) turns this into labels and priorities on GitHub Issues.
