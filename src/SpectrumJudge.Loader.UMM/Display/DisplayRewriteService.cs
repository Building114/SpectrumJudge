using System;
using System.Globalization;
using System.Reflection;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal enum DisplayWriteStrategy
    {
        Standard = 0,
        SlightlyLate = 1,
        Delayed = 2,
        Persistent = 3
    }

    internal static partial class DisplayRewriteService
    {
        private const int PairLifetimeFrames = 12;

        private static readonly DisplayTransactionStore Transactions =
            new DisplayTransactionStore();
        private static readonly DisplayWriteScheduler Scheduler =
            new DisplayWriteScheduler();

        private static Action<string> _log;
        private static HitTextVisualWriter _writer;
        private static bool _initialized;
        private static MemberInfo _hitMarginMember;
        private static Type _hitMarginMemberType;
        private static long _presentationEpoch;

        internal static bool Enabled { get; set; } = true;
        internal static bool WriteText { get; set; } = true;
        internal static bool WriteColor { get; set; } = true;
        internal static DisplayWriteStrategy Strategy { get; set; } =
            DisplayWriteStrategy.Standard;
        internal static int ReadDelayFrames { get; set; } = 0;

        internal static void Initialize(Action<string> log)
        {
            _log = log;
            if (_writer == null)
                _writer = new HitTextVisualWriter(log);

            if (_initialized)
                return;

            RuleResolutionService.JudgementResolved += OnResolved;
            _initialized = true;
        }

        internal static void Shutdown()
        {
            if (_initialized)
                RuleResolutionService.JudgementResolved -= OnResolved;

            CancelPendingWrites();
            RestoreOriginalVisuals();
            if (_writer != null)
                _writer.ClearObservedState();
            _initialized = false;
        }

        internal static void ObserveShow(
            object instance,
            object[] args)
        {
            if (!RuntimeState.Enabled || instance == null)
                return;

            if (!VanillaMeterLifecycleService.IsPresentationReady)
            {
                Scheduler.CancelForInstance(instance);
                return;
            }

            string vanillaHitMargin = ExtractHitMargin(instance, args);
            long sequenceId;
            int playerId;
            bool hasTimingContext = TimingCaptureService.TryGetCurrentContextIdentity(
                out sequenceId,
                out playerId);

            Transactions.Trim(Time.frameCount, PairLifetimeFrames);

            if (!hasTimingContext)
            {
                if (string.IsNullOrEmpty(vanillaHitMargin))
                    return;

                sequenceId = 0;
                playerId = GameAccess.GetPlayerId(instance);
                if (!Transactions.HasFallbackCandidate(
                    playerId,
                    vanillaHitMargin,
                    Time.frameCount))
                {
                    return;
                }
            }

            // A new game Show retargets this display surface immediately.
            // Old pending pairings and delayed writes must never leak into the next judgement.
            Transactions.RetargetInstance(instance);
            Scheduler.CancelForInstance(instance);

            EnsureWriter();
            _writer.ObserveOriginal(
                instance,
                sequenceId,
                playerId,
                vanillaHitMargin,
                ReadDelayFrames,
                ReviewRuntimeService.IsVanillaVisualActive);

            if (!CanOwnCustomVisual())
                return;

            DisplayPair pair = Transactions.AddShow(
                instance,
                vanillaHitMargin,
                Time.frameCount,
                sequenceId,
                playerId);
            Schedule(pair);
        }

        internal static void Tick()
        {
            EnsureWriter();

            if (ReviewRuntimeService.IsVanillaVisualActive)
            {
                CancelPendingWrites();
                RestoreOriginalVisualsForReview();
                return;
            }

            if (!RuntimeState.Enabled ||
                !VanillaMeterLifecycleService.IsPresentationReady)
            {
                CancelPendingWrites();
                return;
            }

            _writer.ConfirmPending();
            Transactions.Trim(Time.frameCount, PairLifetimeFrames);

            if (!Enabled || (!WriteText && !WriteColor))
            {
                Scheduler.Clear();
                return;
            }

            Scheduler.Tick(Time.frameCount, ApplyScheduledWrite);
        }

        internal static void CancelPendingWrites()
        {
            Transactions.Clear();
            Scheduler.Clear();
        }

        internal static void SuspendForGameOwnedVisual()
        {
            CancelPendingWrites();
            EnsureWriter();
            _writer.Restore(false);
            _writer.ClearObservedState();
        }

        internal static void ResumeCustomVisuals()
        {
            if (!RuntimeState.Enabled || ReviewRuntimeService.IsVanillaVisualActive)
                return;

            EnsureWriter();
            CancelPendingWrites();
            _writer.ClearObservedState();
        }

        internal static void RestoreOriginalVisuals()
        {
            EnsureWriter();
            _writer.Restore(false);
        }

        internal static void RestoreOriginalVisualsForReview()
        {
            EnsureWriter();
            _writer.Restore(true);
        }

        internal static void RestoreOriginalText()
        {
            EnsureWriter();
            _writer.RestoreTextOnly();
        }

        internal static void RestoreOriginalColor()
        {
            EnsureWriter();
            _writer.RestoreColorOnly();
        }

        internal static void OnRunStarted()
        {
            CancelPendingWrites();
            EnsureWriter();
            _writer.ClearObservedState();
        }

        internal static void OnCheckpointRestored()
        {
            CancelPendingWrites();
            EnsureWriter();
            _writer.Restore(false);
            _writer.ClearObservedState();
        }

        internal static string GetLatestVanillaText(int playerId)
        {
            EnsureWriter();
            return _writer.GetLatestVanillaText(playerId);
        }

        private static void OnResolved(
            RawJudgementEvent raw,
            ResolvedJudgement resolved)
        {
            if (!CanOwnCustomVisual() || raw == null || resolved == null)
                return;

            Transactions.Trim(Time.frameCount, PairLifetimeFrames);
            DisplayPair pair = Transactions.AddResolved(
                raw,
                resolved,
                Time.frameCount);
            Schedule(pair);
        }

        private static void Schedule(DisplayPair pair)
        {
            if (pair == null)
                return;

            Scheduler.Schedule(
                pair,
                Time.frameCount,
                ReadDelayFrames,
                Strategy);
        }

        private static void ApplyScheduledWrite(DisplayWriteJob job)
        {
            if (!CanOwnCustomVisual())
            {
                return;
            }

            _writer.Apply(job, WriteText, WriteColor);
        }

        private static bool CanOwnCustomVisual()
        {
            return Enabled &&
                RuntimeState.Enabled &&
                VanillaMeterLifecycleService.IsPresentationReady &&
                !ReviewRuntimeService.IsVanillaVisualActive &&
                (WriteText || WriteColor);
        }

        private static void EnsureWriter()
        {
            if (_writer == null)
                _writer = new HitTextVisualWriter(_log);
        }

        private static string ExtractHitMargin(
            object instance,
            object[] args)
        {
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    object arg = args[i];
                    if (arg == null)
                        continue;

                    Type type = arg.GetType();
                    if (type.IsEnum &&
                        string.Equals(type.Name, "HitMargin", StringComparison.Ordinal))
                    {
                        return arg.ToString();
                    }
                }
            }

            if (instance == null)
                return null;

            try
            {
                Type type = instance.GetType();
                if (_hitMarginMemberType != type)
                {
                    const BindingFlags flags =
                        BindingFlags.Instance |
                        BindingFlags.Public |
                        BindingFlags.NonPublic;

                    _hitMarginMember =
                        (MemberInfo)type.GetField("hitMargin", flags) ??
                        type.GetProperty("hitMargin", flags);
                    _hitMarginMemberType = type;
                }

                FieldInfo field = _hitMarginMember as FieldInfo;
                object value = field != null
                    ? field.GetValue(instance)
                    : null;

                PropertyInfo property = _hitMarginMember as PropertyInfo;
                if (property != null && property.GetIndexParameters().Length == 0)
                    value = property.GetValue(instance, null);

                return value == null ? null : value.ToString();
            }
            catch
            {
                return null;
            }
        }
    }
}
