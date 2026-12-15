# Доминантные статусы слайма

Когда у слайма одна субстанция занимает **≥ 60%** текущего объёма (`Volume.DominantPercent`), `Creature.RefreshVolumeStatuses` делегирует в `VolumeDominance.Refresh`: клон доминанта + `ApplyDominance(owner, queue)`.

## Коллабораторы

| Класс | Роль |
| --- | --- |
| `StatusQueue` | FIFO-список, Blocks/CancelsWith на add, Find/Count, Pulse |
| `VolumeDominance` | сэмпл доминанта, ClearOwned, ApplyDominance, пассивные Find/Blocks |

`Creature` только держит оба и проксирует API. `FindStatus` = dominance ∪ очередь (по longevity).

| API | Кто знает детали |
| --- | --- |
| `FindDominanceStatus` / `DominanceBlocks` / `ApplyDominance` | субстанция |
| `Blocks` / `CancelsWith` / `ClearedWhenDominanceChanges` | статус |
| огонь +100% (за каждый Flammable, складываются) | `Flammable.IncomingHarmBonusPercent` ↔ Oil / Burning / Lava |

Слайм по-прежнему через `is Slime`. Очередь тикает FIFO; пассивы доминанта в пульс не входят.

Полный каталог статусов (удар / лужа / доминанта / innate): [status-effects.md](status-effects.md).
