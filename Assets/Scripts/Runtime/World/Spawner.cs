using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlimesRevenge
{
    /// <summary>
    /// A level's spawner (docs/design/level-generator.md#enemies, balance's working values):
    /// from level <see cref="FirstLevel"/> it releases one roaming enemy every
    /// <see cref="RoundsPerRelease"/> slime rounds, with at most <see cref="MaxAlive"/> of its
    /// enemies alive at once on top of the placed ones.
    /// </summary>
    public sealed class Spawner
    {
        public const int FirstLevel = 3;
        public const int RoundsPerRelease = 15;
        public const int MaxAlive = 2;

        private readonly List<Creature> released = new List<Creature>();
        private int rounds;

        public Spawner(Vector2Int cell)
        {
            Cell = cell;
        }

        public Vector2Int Cell { get; }

        public int AliveCount => released.FindAll(c => c != null && c.IsAlive).Count;

        /// <summary>
        /// Counts one slime round. Every <see cref="RoundsPerRelease"/>th round, if fewer than
        /// <see cref="MaxAlive"/> of its enemies live and <paramref name="cellFree"/>, it asks
        /// <paramref name="spawn"/> for an enemy on <see cref="Cell"/>. A missed release waits for
        /// the next one.
        /// </summary>
        public Creature OnSlimeRound(bool cellFree, Func<Vector2Int, Creature> spawn)
        {
            rounds++;
            if (rounds % RoundsPerRelease != 0 || AliveCount >= MaxAlive || !cellFree)
            {
                return null;
            }

            var enemy = spawn(Cell);
            if (enemy != null)
            {
                released.Add(enemy);
            }

            return enemy;
        }
    }
}
