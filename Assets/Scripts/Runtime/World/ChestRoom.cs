using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlimesRevenge
{
    public enum ChestOutcome
    {
        Mimic,
        Loot,
    }

    /// <summary>
    /// A level's chest room (docs/design/level-generator.md#secret-rooms-and-chests): the chest
    /// opens when the slime stands on it; with the difficulty's mimic chance an enemy appears in
    /// the room and the door stays walled while it lives (no running out, no kiting); otherwise
    /// the chest gives a placeholder loot liquid.
    /// </summary>
    public sealed class ChestRoom
    {
        private Creature mimic;
        private bool hasMimic;

        public ChestRoom(RectInt room, Vector2Int chest, Vector2Int door)
        {
            Room = room;
            Chest = chest;
            Door = door;
        }

        public RectInt Room { get; }

        public Vector2Int Chest { get; }

        /// <summary>The corridor cell next to the room; wall while the mimic lives.</summary>
        public Vector2Int Door { get; }

        public bool IsOpened { get; private set; }

        /// <summary>
        /// Opens the chest. A mimic is spawned by <paramref name="spawnMimic"/> on a free cell
        /// of the room; with no free cell the chest gives loot instead.
        /// </summary>
        public ChestOutcome Open(
            IRng rng,
            Difficulty difficulty,
            Func<Vector2Int, bool> occupied,
            Func<Vector2Int, Creature> spawnMimic,
            out Substance loot
        )
        {
            IsOpened = true;
            loot = null;
            if (rng.Pick(100) < DifficultyRules.MimicChance(difficulty))
            {
                var free = new List<Vector2Int>();
                foreach (var cell in Room.allPositionsWithin)
                {
                    if (cell != Chest && !occupied(cell))
                    {
                        free.Add(cell);
                    }
                }

                if (free.Count > 0)
                {
                    mimic = spawnMimic(free[rng.Pick(free.Count)]);
                    hasMimic = mimic != null;
                    if (hasMimic)
                    {
                        return ChestOutcome.Mimic;
                    }
                }
            }

            var kinds = LootKinds();
            loot = SubstanceCatalog.Create(kinds[rng.Pick(kinds.Count)]);
            return ChestOutcome.Loot;
        }

        /// <summary>
        /// Keeps the door in step with the mimic, once per slime round: walled while the mimic
        /// lives and the cell is free, open once it is dead or gone. Returns true when the door
        /// changed.
        /// </summary>
        public bool UpdateDoor(World world, Func<Vector2Int, bool> occupied)
        {
            if (!hasMimic)
            {
                return false;
            }

            // A destroyed Unity object compares equal to null: treat it as dead.
            var alive = mimic != null && mimic.IsAlive;
            if (!alive)
            {
                hasMimic = false;
                mimic = null;
                if (world.IsWall(Door))
                {
                    world.SetTerrain(Door, TerrainType.Grass);
                    return true;
                }

                return false;
            }

            if (!world.IsWall(Door) && !occupied(Door))
            {
                world.SetTerrain(Door, TerrainType.Wall);
                return true;
            }

            return false;
        }

        /// <summary>Placeholder loot: any sample liquid but Water and Blood.</summary>
        private static List<Substance> LootKinds()
        {
            var kinds = new List<Substance>();
            foreach (var sample in SubstanceCatalog.Samples)
            {
                if (!(sample is Water) && !(sample is Blood))
                {
                    kinds.Add(sample);
                }
            }

            return kinds;
        }
    }
}
