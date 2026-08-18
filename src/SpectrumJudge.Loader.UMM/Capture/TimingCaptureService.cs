using System;
using System.Collections.Generic;
using System.Threading;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static class TimingCaptureService
    {
        private sealed class StandaloneTimingSample
        {
            internal double Angle;
            internal double Milliseconds;
            internal HitMargin Margin;
            internal double BpmTimesSpeed;
            internal double ConductorPitch;
            internal float MarginScale;
            internal bool IsClockwise;
            internal bool Automated;
            internal int PlayerId;
            internal int TileIndex;
            internal int Frame;
        }

        private sealed class CompletedContextSample
        {
            internal HitCaptureContext Context;
            internal int Frame;
        }

        [ThreadStatic]
        private static Stack<HitCaptureContext> _contexts;

        [ThreadStatic]
        private static StandaloneTimingSample _pendingStandalone;

        [ThreadStatic]
        private static CompletedContextSample _pendingCompleted;

        [ThreadStatic]
        private static int _lastPlayerId;

        [ThreadStatic]
        private static int _lastTileIndex;

        [ThreadStatic]
        private static bool _hasLastIdentity;

        private static long _sequence;

        internal static event Action<RawJudgementEvent> RawTimingCaptured;

        private static Stack<HitCaptureContext> Contexts =>
            _contexts ?? (_contexts = new Stack<HitCaptureContext>());

        internal static bool HasActiveContext =>
            _contexts != null && _contexts.Count > 0;

        internal static bool CurrentJudgementIsAutomated
        {
            get
            {
                HitCaptureContext context = CurrentContext();
                return context != null && context.Automated;
            }
        }

        internal static bool TryGetCurrentContextIdentity(
            out long sequenceId,
            out int playerId)
        {
            sequenceId = 0;
            playerId = -1;

            HitCaptureContext context = CurrentContext();
            if (context == null)
                return false;

            sequenceId = context.SequenceId;
            playerId = context.PlayerId;
            return true;
        }

        internal static bool TryGetCurrentTimingFacts(
            out long sequenceId,
            out int playerId,
            out HitMargin margin,
            out JudgementFacts facts)
        {
            sequenceId = 0;
            playerId = -1;
            margin = default(HitMargin);
            facts = null;

            HitCaptureContext context = CurrentContext();
            if (context == null || !context.TryGetJudgementFacts(out facts))
                return false;

            sequenceId = context.SequenceId;
            playerId = context.PlayerId;
            margin = context.VanillaHitMargin;
            return true;
        }

        internal static void AbandonActiveContexts()
        {
            if (_contexts != null)
                _contexts.Clear();
            _pendingStandalone = null;
            _pendingCompleted = null;
        }

        internal static HitCaptureContext Begin(object planet)
        {
            _pendingStandalone = null;
            _pendingCompleted = null;

            int playerId = GameAccess.GetPlayerId(planet);
            int tileIndex = GameAccess.GetTileIndex(planet);
            _lastPlayerId = playerId;
            _lastTileIndex = tileIndex;
            _hasLastIdentity = true;

            var context = new HitCaptureContext(
                Interlocked.Increment(ref _sequence),
                playerId,
                tileIndex,
                AutoPlayRuntimeService.IsAutomatedSource(planet));

            Contexts.Push(context);
            return context;
        }

        internal static void CaptureTiming(
            HitMargin result,
            float hitAngle,
            float referenceAngle,
            bool isClockwise,
            float bpmTimesSpeed,
            float conductorPitch,
            float marginScale)
        {
            HitCaptureContext context = CurrentContext();
            if (context != null)
            {
                try
                {
                    if (AutoPlayRuntimeService.IsGlobalActive || result == HitMargin.Auto)
                        context.MarkAutomated();

                    context.Capture(
                        result,
                        hitAngle,
                        referenceAngle,
                        isClockwise,
                        bpmTimesSpeed,
                        conductorPitch,
                        marginScale);
                }
                catch
                {
                    context.InvalidateTimingFacts();
                }
                return;
            }

            try
            {
                object controller = scrController.instance;
                bool automated =
                    AutoPlayRuntimeService.IsGlobalActive ||
                    result == HitMargin.Auto ||
                    GameAccess.IsAutoTile(controller);

                bool correctAutomatedTiming =
                    AutoPlayRuntimeService.ShouldCorrectTiming(automated);
                double angle = correctAutomatedTiming
                    ? 0.0
                    : TimingMath.AlignAngleWithVanillaJudgement(
                        TimingMath.SignedAngleDegrees(hitAngle, referenceAngle, isClockwise),
                        result.ToString());

                int playerId = GameAccess.GetPlayerId(controller);
                int tileIndex = GameAccess.GetTileIndex(controller);

                _pendingStandalone = new StandaloneTimingSample
                {
                    Margin = result,
                    Angle = angle,
                    Milliseconds = correctAutomatedTiming
                        ? 0.0
                        : TimingMath.SignedMilliseconds(angle, bpmTimesSpeed, conductorPitch),
                    BpmTimesSpeed = bpmTimesSpeed,
                    ConductorPitch = conductorPitch,
                    MarginScale = marginScale,
                    IsClockwise = isClockwise,
                    Automated = automated,
                    PlayerId = playerId >= 0 ? playerId : (_hasLastIdentity ? _lastPlayerId : -1),
                    TileIndex = tileIndex >= 0 ? tileIndex : (_hasLastIdentity ? _lastTileIndex : -1),
                    Frame = Time.frameCount
                };
            }
            catch
            {
                _pendingStandalone = null;
            }
        }

        internal static bool CommitTrackerHit(
            HitMargin committedMargin,
            object tracker,
            int maximumAgeFrames = 4)
        {
            object controller = scrController.instance;
            int committedPlayerId = GameAccess.GetMarginTrackerPlayerId(tracker);
            if (committedPlayerId >= 0)
            {
                _lastPlayerId = committedPlayerId;
                _hasLastIdentity = true;
            }

            bool committedAuto =
                AutoPlayRuntimeService.IsGlobalActive ||
                committedMargin == HitMargin.Auto ||
                GameAccess.IsAutoTile(tracker) ||
                GameAccess.IsAutoTile(controller);

            HitCaptureContext active = CurrentContext();
            if (active != null && !active.TrackerCommitted)
            {
                if (committedAuto || active.Automated)
                    active.MarkAutomated();

                if (IsUsable(active))
                {
                    active.MarkTrackerCommitted();
                    PublishRaw(active.ToCommittedEvent(committedMargin, committedPlayerId));
                    return true;
                }
            }

            int commitAge = VanillaHitMarginSemantics.IsSpecialFailure(committedMargin.ToString())
                ? Math.Min(1, maximumAgeFrames)
                : maximumAgeFrames;

            CompletedContextSample completed = _pendingCompleted;
            if (completed != null &&
                !completed.Context.TrackerCommitted &&
                IsFresh(completed.Frame, commitAge))
            {
                if (committedAuto || completed.Context.Automated)
                    completed.Context.MarkAutomated();

                if (IsUsable(completed.Context))
                {
                    _pendingCompleted = null;
                    completed.Context.MarkTrackerCommitted();
                    PublishRaw(completed.Context.ToCommittedEvent(committedMargin, committedPlayerId));
                    return true;
                }
            }

            StandaloneTimingSample standalone = _pendingStandalone;
            bool standaloneAuto = committedAuto || (standalone != null && standalone.Automated);
            if (standalone == null)
            {
                if (!committedAuto ||
                    !AutoPlayRuntimeService.ProtectionAndCorrectionEnabled)
                {
                    return false;
                }

                int autoPlayerId = committedPlayerId;
                int autoTileIndex = GameAccess.GetTileIndex(tracker);
                if (autoPlayerId < 0)
                    autoPlayerId = GameAccess.GetPlayerId(controller);
                if (autoTileIndex < 0)
                    autoTileIndex = GameAccess.GetTileIndex(controller);
                if (autoPlayerId < 0 && _hasLastIdentity)
                    autoPlayerId = _lastPlayerId;
                if (autoTileIndex < 0 && _hasLastIdentity)
                    autoTileIndex = _lastTileIndex;

                PublishRaw(new RawJudgementEvent(
                    Interlocked.Increment(ref _sequence),
                    autoPlayerId,
                    autoTileIndex,
                    0.0,
                    0.0,
                    committedMargin,
                    0.0,
                    0.0,
                    1f,
                    false,
                    DateTime.UtcNow,
                    VanillaHitMarginSemantics.ClassifyCommittedMargin(committedMargin.ToString())));
                return true;
            }

            if (!IsFresh(standalone.Frame, commitAge) ||
                !IsCompatibleStandaloneMargin(standalone.Margin, committedMargin, standaloneAuto))
            {
                return false;
            }

            _pendingStandalone = null;

            int playerId = committedPlayerId;
            int tileIndex = GameAccess.GetTileIndex(tracker);
            if (playerId < 0)
                playerId = GameAccess.GetPlayerId(controller);
            if (tileIndex < 0)
                tileIndex = GameAccess.GetTileIndex(controller);
            if (playerId < 0)
                playerId = standalone.PlayerId;
            if (tileIndex < 0)
                tileIndex = standalone.TileIndex;

            PublishRaw(new RawJudgementEvent(
                Interlocked.Increment(ref _sequence),
                playerId,
                tileIndex,
                AutoPlayRuntimeService.ShouldCorrectTiming(standaloneAuto) ? 0.0 : standalone.Angle,
                AutoPlayRuntimeService.ShouldCorrectTiming(standaloneAuto) ? 0.0 : standalone.Milliseconds,
                committedMargin,
                standalone.BpmTimesSpeed,
                standalone.ConductorPitch,
                standalone.MarginScale,
                standalone.IsClockwise,
                DateTime.UtcNow,
                VanillaHitMarginSemantics.ClassifyCommittedMargin(committedMargin.ToString())));
            return true;
        }

        internal static void Complete(
            HitCaptureContext context,
            bool successful)
        {
            if (context == null || context.Completed)
                return;

            context.Completed = true;

            if (_contexts == null || _contexts.Count == 0)
                return;

            if (!ReferenceEquals(_contexts.Peek(), context))
            {
                _contexts.Clear();
                _pendingCompleted = null;
                return;
            }

            _contexts.Pop();

            if (!successful || context.TrackerCommitted)
                return;

            if (context.Automated && !context.HasTimingFacts)
                context.MarkAutomated();

            _pendingCompleted = new CompletedContextSample
            {
                Context = context,
                Frame = Time.frameCount
            };
        }

        internal static void DiscardPendingUncommitted()
        {
            _pendingStandalone = null;
            _pendingCompleted = null;
        }

        private static HitCaptureContext CurrentContext()
        {
            if (_contexts == null || _contexts.Count == 0)
                return null;

            HitCaptureContext context = _contexts.Peek();
            return context == null || context.Completed ? null : context;
        }

        private static bool IsUsable(HitCaptureContext context)
        {
            return context != null &&
                context.HasTimingFacts &&
                !context.HasInvalidTimingFacts &&
                !context.HasConflictingTimingFacts;
        }

        private static bool IsFresh(int frame, int maximumAgeFrames)
        {
            int age = Time.frameCount - frame;
            return age >= 0 && age <= Math.Max(0, maximumAgeFrames);
        }

        private static bool IsCompatibleStandaloneMargin(
            HitMargin capturedMargin,
            HitMargin committedMargin,
            bool automated)
        {
            return automated ||
                capturedMargin.Equals(committedMargin) ||
                VanillaHitMarginSemantics.IsSpecialFailure(committedMargin.ToString());
        }

        private static void PublishRaw(RawJudgementEvent raw)
        {
            Action<RawJudgementEvent> handler = RawTimingCaptured;
            if (raw == null || handler == null)
                return;

            Delegate[] subscribers = handler.GetInvocationList();
            for (int i = 0; i < subscribers.Length; i++)
            {
                try
                {
                    ((Action<RawJudgementEvent>)subscribers[i])(raw);
                }
                catch
                {
                }
            }
        }
    }
}
