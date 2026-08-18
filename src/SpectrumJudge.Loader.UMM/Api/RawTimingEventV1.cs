using System;

namespace SpectrumJudge.Api
{
    public sealed class RawTimingEventV1
    {
        public long SequenceId { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }
        public DateTime TimestampUtc { get; }

        public double RawAngleError { get; }
        public double RawMillisecondsError { get; }
        public string VanillaHitMargin { get; }

        public double BpmTimesSpeed { get; }
        public double ConductorPitch { get; }
        public float MarginScale { get; }
        public bool IsClockwise { get; }

        internal RawTimingEventV1(
            long sequenceId,
            int playerId,
            int tileIndex,
            DateTime timestampUtc,
            double rawAngleError,
            double rawMillisecondsError,
            string vanillaHitMargin,
            double bpmTimesSpeed,
            double conductorPitch,
            float marginScale,
            bool isClockwise)
        {
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            TimestampUtc = timestampUtc;
            RawAngleError = rawAngleError;
            RawMillisecondsError = rawMillisecondsError;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
            BpmTimesSpeed = bpmTimesSpeed;
            ConductorPitch = conductorPitch;
            MarginScale = marginScale;
            IsClockwise = isClockwise;
        }
    }
}
