using System;
using System.Globalization;
using System.Threading;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class RestrictionRuntimeService
    {
        private sealed class PendingDecision
        {
            public long SequenceId;
            public int PlayerId;
            public HitMargin Margin;
            public bool Allowed;
            public bool KillPlayer;
            public string Reason;
        }

        private sealed class PendingFailure
        {
            public long SequenceId;
            public int PlayerId;
            public bool KillPlayer;
            public string Reason;
        }

        private static readonly object Gate = new object();
        private static readonly JudgementResolver Resolver = new JudgementResolver();

        [ThreadStatic] private static PendingDecision _pendingDecision;
        [ThreadStatic] private static PendingFailure _pendingFailure;

        private static RestrictionDefinition _definition = RestrictionDefinition.Disabled;
        private static Action<string> _log;

        internal static bool Enabled
        {
            get
            {
                lock (Gate)
                    return _definition != null && _definition.Enabled;
            }
        }

        internal static void Initialize(Action<string> log)
        {
            _log = log;
        }

        internal static void ApplyProfile(SpectrumProfile profile)
        {
            RestrictionDefinition definition = ProfileCodec.ToRestrictionDefinition(profile);
            lock (Gate)
                _definition = definition ?? RestrictionDefinition.Disabled;

            ResetTransient();
        }

        internal static void ObserveCapturedTiming()
        {
            if (!RuntimeState.Enabled || AutoPlayRuntimeService.IsActive ||
                !TimingCaptureService.HasActiveContext)
            {
                _pendingDecision = null;
                return;
            }

            RestrictionDefinition definition;
            lock (Gate)
                definition = _definition;

            if (definition == null || !definition.Enabled)
            {
                _pendingDecision = null;
                return;
            }

            long sequenceId;
            int playerId;
            HitMargin margin;
            JudgementFacts facts;
            if (!TimingCaptureService.TryGetCurrentTimingFacts(
                out sequenceId,
                out playerId,
                out margin,
                out facts))
            {
                _pendingDecision = null;
                return;
            }

            try
            {
                ResolvedJudgement resolved = Resolver.Resolve(
                    RuntimeRuleStore.GetSnapshot(),
                    facts);
                RestrictionDecision decision = RestrictionEvaluator.Evaluate(
                    definition,
                    facts,
                    resolved);

                _pendingDecision = new PendingDecision
                {
                    SequenceId = sequenceId,
                    PlayerId = playerId,
                    Margin = margin,
                    Allowed = decision.Allowed,
                    KillPlayer = definition.KillPlayer,
                    Reason = decision.Reason
                };
            }
            catch (Exception ex)
            {
                _pendingDecision = null;
                Log("[SpectrumJudge][Restriction] evaluate failed: " + ex);
            }
        }

        internal static void FilterValidity(ref bool result, HitMargin margin)
        {
            PendingDecision pending = _pendingDecision;
            if (pending == null)
                return;

            _pendingDecision = null;

            if (!pending.Margin.Equals(margin))
            {
                return;
            }

            if (!result)
            {
                return;
            }

            if (pending.Allowed)
                return;

            // Safety invariant: Restriction is only allowed to tighten gameplay.
            // This service can change true -> false, never false -> true.
            result = false;
            _pendingFailure = new PendingFailure
            {
                SequenceId = pending.SequenceId,
                PlayerId = pending.PlayerId,
                KillPlayer = pending.KillPlayer,
                Reason = pending.Reason
            };
        }

        internal static bool ConsumeFailure(
            HitCaptureContext context,
            out string reason,
            out bool killPlayer)
        {
            reason = string.Empty;
            killPlayer = false;
            PendingFailure pending = _pendingFailure;
            if (pending == null || context == null)
                return false;

            _pendingFailure = null;
            if (pending.SequenceId != context.SequenceId ||
                pending.PlayerId != context.PlayerId)
            {
                return false;
            }

            reason = pending.Reason ?? string.Empty;
            killPlayer = pending.KillPlayer;
            return true;
        }

        internal static void LogKillFailure(string message)
        {
            Log("[SpectrumJudge][Restriction] forced fail failed: " + message);
        }

        internal static void EndContext(HitCaptureContext context)
        {
            if (context == null)
                return;

            if (_pendingDecision != null &&
                _pendingDecision.SequenceId == context.SequenceId)
            {
                _pendingDecision = null;
            }

            if (_pendingFailure != null &&
                _pendingFailure.SequenceId == context.SequenceId)
            {
                _pendingFailure = null;
            }
        }

        internal static void ResetTransient()
        {
            _pendingDecision = null;
            _pendingFailure = null;
        }

        private static void Log(string message)
        {
            Action<string> log = _log;
            if (log != null)
                log(message);
        }
    }
}
