using System;

namespace SlimesRevenge
{
    public sealed class SystemRng : IRng
    {
        private readonly Random random;

        public SystemRng()
        {
            random = new Random();
        }

        /// <summary>Repeatable sequence: the same seed builds the same level.</summary>
        public SystemRng(int seed)
        {
            random = new Random(seed);
        }

        public int Pick(int count)
        {
            if (count <= 1)
            {
                return 0;
            }

            return random.Next(count);
        }

        public bool WanderRatherThanIdle()
        {
            return random.Next(2) == 0;
        }
    }
}
