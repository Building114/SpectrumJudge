using System;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal sealed class RawJudgementEvent
    {
        public long SequenceId { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }

        public double RawAngleError { get; }
        public double RawMillisecondsError { get; }

        public HitMargin VanillaHitMargin { get; }
        public VanillaFailureKind VanillaFailure { get; }

        public double BpmTimesSpeed { get; }
        public double ConductorPitch { get; }
        public float MarginScale { get; }
        public bool IsClockwise { get; }

        public DateTime TimestampUtc { get; }

        public RawJudgementEvent(
            long sequenceId,
            int playerId,
            int tileIndex,
            double rawAngleError,
            double rawMillisecondsError,
            HitMargin vanillaHitMargin,
            double bpmTimesSpeed,
            double conductorPitch,
            float marginScale,
            bool isClockwise,
            DateTime timestampUtc,
            VanillaFailureKind vanillaFailure = VanillaFailureKind.None)
        {
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            RawAngleError = rawAngleError;
            RawMillisecondsError = rawMillisecondsError;
            VanillaHitMargin = vanillaHitMargin;
            VanillaFailure = vanillaFailure;
            BpmTimesSpeed = bpmTimesSpeed;
            ConductorPitch = conductorPitch;
            MarginScale = marginScale;
            IsClockwise = isClockwise;
            TimestampUtc = timestampUtc;
        }
    }
}
