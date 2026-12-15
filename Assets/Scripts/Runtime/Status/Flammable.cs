namespace SlimesRevenge
{
    /// <summary>
    /// Oil residue: each copy adds <see cref="BonusPercent"/> % to lava strike and
    /// <see cref="Burning"/> pulse harm; copies add up (one ×2, two ×3). Timed from
    /// puddles/attacks; Forever from oil dominance via <see cref="Oil.FindDominanceStatus{T}"/>.
    /// </summary>
    public sealed class Flammable : OverTime
    {
        public const int BonusPercent = 100;

        public Flammable(int duration = DefaultDuration)
            : base(duration) { }

        public override string Label => I18n.Get(TextKey.StatusFlammable);

        public override string Description => I18n.Get(TextKey.StatusFlammableDesc);

        public override int IncomingHarmBonusPercent => BonusPercent;
    }
}
