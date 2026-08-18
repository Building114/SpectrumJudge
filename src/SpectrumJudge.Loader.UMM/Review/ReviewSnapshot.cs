namespace SpectrumJudge
{
    internal sealed class ReviewSnapshot
    {
        public bool HoldActive { get; }
        public bool ModeEnabled { get; }
        public bool VanillaVisualActive { get; }
        public bool HasLastTiming { get; }
        public long SequenceId { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }
        public double AngleDegrees { get; }
        public double Milliseconds { get; }
        public string VanillaHitMargin { get; }

        public ReviewSnapshot(
            bool holdActive,
            bool modeEnabled,
            bool vanillaVisualActive,
            bool hasLastTiming,
            long sequenceId,
            int playerId,
            int tileIndex,
            double angleDegrees,
            double milliseconds,
            string vanillaHitMargin)
        {
            HoldActive = holdActive;
            ModeEnabled = modeEnabled;
            VanillaVisualActive = vanillaVisualActive;
            HasLastTiming = hasLastTiming;
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            AngleDegrees = angleDegrees;
            Milliseconds = milliseconds;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
        }
    }
}
