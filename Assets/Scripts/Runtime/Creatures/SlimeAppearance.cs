using System;

namespace SlimesRevenge
{
    public enum SlimeLook
    {
        Water,
        Oil,
        Poison,
        Acid,
        Blood,
        Lava,
        Mercury,
    }

    public static class SlimeAppearance
    {
        private const int LookCount = (int)SlimeLook.Mercury + 1;

        /// <summary>
        /// Plurality among substance looks. Ties use <see cref="Substance.AppearanceTieBreak"/>
        /// (water → poison → acid → oil → blood → lava → mercury). Empty volume → water.
        /// Called every frame by <see cref="Slime"/>, so it allocates nothing.
        /// </summary>
        public static SlimeLook FromVolume(Volume volume)
        {
            if (volume == null || volume.UnitCount == 0)
            {
                return SlimeLook.Water;
            }

            Span<int> counts = stackalloc int[LookCount];
            Span<int> ties = stackalloc int[LookCount];
            var units = volume.Units;
            for (var i = 0; i < units.Count; i++)
            {
                var substance = units[i].Substance;
                if (substance == null)
                {
                    continue;
                }

                var look = (int)substance.Look;
                counts[look]++;
                ties[look] = substance.AppearanceTieBreak;
            }

            var bestLook = SlimeLook.Water;
            var bestCount = 0;
            var bestTie = int.MaxValue;
            for (var look = 0; look < LookCount; look++)
            {
                var count = counts[look];
                if (count == 0)
                {
                    continue;
                }

                var tie = ties[look];
                if (count > bestCount || (count == bestCount && tie < bestTie))
                {
                    bestLook = (SlimeLook)look;
                    bestCount = count;
                    bestTie = tie;
                }
            }

            return bestLook;
        }
    }
}
