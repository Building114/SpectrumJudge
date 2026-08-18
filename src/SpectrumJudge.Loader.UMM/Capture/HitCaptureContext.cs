using System;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal sealed class HitCaptureContext
    {
        private const double DoubleTolerance = 1e-7;
        private const float FloatTolerance = 1e-6f;

        internal long SequenceId { get; }
        internal int PlayerId { get; }
        internal int TileIndex { get; }
        internal bool Automated { get; private set; }

        internal bool HasTimingFacts { get; private set; }
        internal bool HasConflictingTimingFacts { get; private set; }
        internal bool HasInvalidTimingFacts { get; private set; }
        internal bool TrackerCommitted { get; private set; }
        internal bool Completed { get; set; }

        internal double RawAngleError { get; private set; }
        internal double RawMillisecondsError { get; private set; }
        internal HitMargin VanillaHitMargin { get; private set; }
        internal double BpmTimesSpeed { get; private set; }
        internal double ConductorPitch { get; private set; }
        internal float MarginScale { get; private set; }
        internal bool IsClockwise { get; private set; }

        internal HitCaptureContext(
            long sequenceId,
            int playerId,
            int tileIndex,
            bool automated)
        {
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            Automated = automated;
        }

        internal void MarkAutomated()
        {
            Automated = true;
            if (!AutoPlayRuntimeService.ProtectionAndCorrectionEnabled)
                return;

            HasConflictingTimingFacts = false;
            RawAngleError = 0.0;
            RawMillisecondsError = 0.0;

            if (!HasTimingFacts)
            {
                HasTimingFacts = true;
                VanillaHitMargin = HitMargin.Auto;
                BpmTimesSpeed = 0.0;
                ConductorPitch = 0.0;
                MarginScale = 1f;
                IsClockwise = false;
            }
        }

        internal void Capture(
            HitMargin vanillaHitMargin,
            float hitAngle,
            float referenceAngle,
            bool isClockwise,
            float bpmTimesSpeed,
            float conductorPitch,
            float marginScale)
        {
            bool correctAutomatedTiming =
                AutoPlayRuntimeService.ShouldCorrectTiming(Automated);
            double angle = correctAutomatedTiming
                ? 0.0
                : TimingMath.AlignAngleWithVanillaJudgement(
                    TimingMath.SignedAngleDegrees(
                        hitAngle,
                        referenceAngle,
                        isClockwise),
                    vanillaHitMargin.ToString());

            double milliseconds = correctAutomatedTiming
                ? 0.0
                : TimingMath.SignedMilliseconds(
                    angle,
                    bpmTimesSpeed,
                    conductorPitch);

            if (!HasTimingFacts)
            {
                HasTimingFacts = true;
                RawAngleError = angle;
                RawMillisecondsError = milliseconds;
                VanillaHitMargin = vanillaHitMargin;
                BpmTimesSpeed = bpmTimesSpeed;
                ConductorPitch = conductorPitch;
                MarginScale = marginScale;
                IsClockwise = isClockwise;
                return;
            }

            if (correctAutomatedTiming)
            {
                RawAngleError = 0.0;
                RawMillisecondsError = 0.0;
                VanillaHitMargin = vanillaHitMargin;
                BpmTimesSpeed = bpmTimesSpeed;
                ConductorPitch = conductorPitch;
                MarginScale = marginScale;
                IsClockwise = isClockwise;
                HasConflictingTimingFacts = false;
                return;
            }

            bool same =
                VanillaHitMargin.Equals(vanillaHitMargin) &&
                IsClockwise == isClockwise &&
                Math.Abs(RawAngleError - angle) <= DoubleTolerance &&
                Math.Abs(RawMillisecondsError - milliseconds) <= DoubleTolerance &&
                Math.Abs(BpmTimesSpeed - bpmTimesSpeed) <= DoubleTolerance &&
                Math.Abs(ConductorPitch - conductorPitch) <= DoubleTolerance &&
                Math.Abs(MarginScale - marginScale) <= FloatTolerance;

            if (!same)
                HasConflictingTimingFacts = true;
        }

        internal void MarkTrackerCommitted()
        {
            TrackerCommitted = true;
        }

        internal void InvalidateTimingFacts()
        {
            HasInvalidTimingFacts = true;
        }

        internal bool TryGetJudgementFacts(out JudgementFacts facts)
        {
            facts = null;
            if (!HasTimingFacts || HasConflictingTimingFacts || HasInvalidTimingFacts)
                return false;

            facts = new JudgementFacts(
                RawAngleError,
                RawMillisecondsError,
                VanillaHitMargin.ToString());
            return true;
        }

        internal RawJudgementEvent ToCommittedEvent(
            HitMargin committedMargin,
            int committedPlayerId = -1)
        {
            if (!HasTimingFacts)
                throw new InvalidOperationException("No timing facts were captured.");

            if (Automated || committedMargin == HitMargin.Auto)
                MarkAutomated();

            int playerId = committedPlayerId >= 0
                ? committedPlayerId
                : PlayerId;

            return new RawJudgementEvent(
                SequenceId,
                playerId,
                TileIndex,
                RawAngleError,
                RawMillisecondsError,
                committedMargin,
                BpmTimesSpeed,
                ConductorPitch,
                MarginScale,
                IsClockwise,
                DateTime.UtcNow,
                VanillaHitMarginSemantics.ClassifyCommittedMargin(committedMargin.ToString()));
        }
    }
}
