namespace SlimesRevenge
{
    /// <summary>
    /// What a defeat does (docs/design/vision.md). Softcore is the main mode: the slime revives.
    /// Iron Man is chosen at a new game and kept for the run: a defeat ends the run. It is not a
    /// difficulty: Hard is not Iron Man.
    /// </summary>
    public enum GameMode
    {
        Softcore,
        IronMan,
    }

    public static class GameSettings
    {
        /// <summary>The current run's mode; set from <see cref="RunConfig"/> when a run starts.</summary>
        public static GameMode Mode { get; set; } = GameMode.Softcore;
    }
}
