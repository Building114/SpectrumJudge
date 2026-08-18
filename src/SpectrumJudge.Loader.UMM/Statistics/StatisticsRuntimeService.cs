using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class StatisticsRuntimeService
    {
        private static readonly object Gate = new object();
        private static readonly StatisticsSession Session = new StatisticsSession();
        private static bool _initialized;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;
            RuleResolutionService.JudgementResolved += OnJudgementResolved;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            RuleResolutionService.JudgementResolved -= OnJudgementResolved;
            _initialized = false;
        }

        private static void OnJudgementResolved(
            RawJudgementEvent raw,
            ResolvedJudgement resolved)
        {
            if (raw == null || resolved == null)
                return;
            if (raw.VanillaFailure != VanillaFailureKind.None &&
                !resolved.HasAnyRuleMatch)
                return;

            try
            {
                var record = new StatisticsRecord(
                    raw.SequenceId,
                    raw.PlayerId,
                    raw.TimestampUtc,
                    raw.RawAngleError,
                    raw.RawMillisecondsError,
                    raw.VanillaHitMargin.ToString(),
                    resolved.PrimaryRuleId,
                    resolved.MatchedRuleIds);

                lock (Gate)
                    Session.Record(record);
            }
            catch
            {
            }
        }

        internal static void BeginAttempt()
        {
            lock (Gate)
                Session.BeginAttempt();
        }

        internal static void ResetLifetime()
        {
            lock (Gate)
                Session.ResetLifetime();
        }

        internal static void MarkCheckpoint(string checkpointId = null)
        {
            lock (Gate)
                Session.MarkCheckpoint(checkpointId);
        }

        internal static bool RestoreCheckpoint(string checkpointId = null)
        {
            lock (Gate)
                return Session.RestoreCheckpoint(checkpointId);
        }

        internal static StatisticsSnapshot GetSnapshot(
            StatisticsScope scope,
            int? playerId = null)
        {
            lock (Gate)
                return Session.GetSnapshot(scope, playerId);
        }

        internal static long EvaluateCounter(
            CounterDefinition counter,
            StatisticsScope scope,
            int? playerId = null)
        {
            lock (Gate)
                return Session.EvaluateCounter(counter, scope, playerId);
        }

        internal static IReadOnlyList<int> GetPlayerIds(
            StatisticsScope scope)
        {
            lock (Gate)
                return Session.GetPlayerIds(scope);
        }

        internal static string RenderResultsTemplate(
            StatisticsScope scope = StatisticsScope.Run,
            int? playerId = null)
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || string.IsNullOrEmpty(profile.ResultsTemplate))
                return string.Empty;

            IReadOnlyList<CounterDefinition> definitions =
                ProfileCodec.ToCounterDefinitions(profile);
            var values = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            StatisticsSnapshot snapshot;

            lock (Gate)
            {
                snapshot = Session.GetSnapshot(scope, playerId);
                for (int i = 0; i < definitions.Count; i++)
                {
                    CounterDefinition counter = definitions[i];
                    long value = Session.EvaluateCounter(counter, scope, playerId);
                    values[counter.Id] = value;
                    if (!string.IsNullOrWhiteSpace(counter.Name))
                        values[counter.Name] = value;
                }
            }

            return ResultTemplateEngine.Render(
                profile.ResultsTemplate,
                new ResultTemplateContext(
                    snapshot,
                    values));
        }

    }
}
