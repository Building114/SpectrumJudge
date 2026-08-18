namespace SpectrumJudge.Api
{
    public sealed class ReviewInfoV1
    {
        public bool HoldActive { get; }
        public bool ModeEnabled { get; }
        public bool VanillaVisualActive { get; }
        public bool HasLastTiming { get; }
        public long SequenceId { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }
        public double RawAngleError { get; }
        public double RawMillisecondsError { get; }
        public string VanillaHitMargin { get; }

        internal ReviewInfoV1(
            bool holdActive,
            bool modeEnabled,
            bool vanillaVisualActive,
            bool hasLastTiming,
            long sequenceId,
            int playerId,
            int tileIndex,
            double rawAngleError,
            double rawMillisecondsError,
            string vanillaHitMargin)
        {
            HoldActive = holdActive;
            ModeEnabled = modeEnabled;
            VanillaVisualActive = vanillaVisualActive;
            HasLastTiming = hasLastTiming;
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            RawAngleError = rawAngleError;
            RawMillisecondsError = rawMillisecondsError;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
        }
    }
}
