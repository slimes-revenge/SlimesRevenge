namespace SlimesRevenge
{
    /// <summary>
    /// Difficulty of a campaign run (docs/design/vision.md). Separate from the death mode:
    /// Hard is not Iron Man.
    /// </summary>
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
    }

    /// <summary>
    /// What a difficulty changes. Numbers are balance's working values
    /// (docs/design/level-generator.md#size).
    /// </summary>
    public static class DifficultyRules
    {
        /// <summary>Enemy vision in cells: 2 / 3 / 4.</summary>
        public static int EnemyVision(Difficulty difficulty) =>
            difficulty switch
            {
                Difficulty.Easy => 2,
                Difficulty.Hard => 4,
                _ => 3,
            };

        /// <summary>Chance that a chest is a mimic, percent: 25 / 50 / 75 (Agreed).</summary>
        public static int MimicChance(Difficulty difficulty) =>
            difficulty switch
            {
                Difficulty.Easy => 25,
                Difficulty.Hard => 75,
                _ => 50,
            };

        /// <summary>Applies the difficulty to an enemy placed on a campaign level.</summary>
        public static void ApplyTo(Creature enemy, Difficulty difficulty)
        {
            enemy.SetVisionRange(EnemyVision(difficulty));
        }
    }
}
