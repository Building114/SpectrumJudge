using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SpectrumJudge.Api;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class ApiRuntimeBridge
    {
        private static bool _initialized;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            TimingCaptureService.RawTimingCaptured += OnRawTimingCaptured;
            RuleResolutionService.JudgementResolved += OnJudgementResolved;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            TimingCaptureService.RawTimingCaptured -= OnRawTimingCaptured;
            RuleResolutionService.JudgementResolved -= OnJudgementResolved;
            _initialized = false;
        }

        private static void OnRawTimingCaptured(RawJudgementEvent raw)
        {
            if (raw == null)
                return;

            var dto = new RawTimingEventV1(
                raw.SequenceId,
                raw.PlayerId,
                raw.TileIndex,
                raw.TimestampUtc,
                raw.RawAngleError,
                raw.RawMillisecondsError,
                raw.VanillaHitMargin.ToString(),
                raw.BpmTimesSpeed,
                raw.ConductorPitch,
                raw.MarginScale,
                raw.IsClockwise);

            SpectrumJudgeApi.PublishRaw(dto);
        }

        private static void OnJudgementResolved(
            RawJudgementEvent raw,
            ResolvedJudgement resolved)
        {
            if (raw == null || resolved == null)
                return;

            var dto = new ResolvedJudgementEventV1(
                raw.SequenceId,
                raw.PlayerId,
                raw.TileIndex,
                raw.TimestampUtc,
                raw.RawAngleError,
                raw.RawMillisecondsError,
                raw.VanillaHitMargin.ToString(),
                resolved.PrimaryRuleId,
                resolved.PrimaryRuleName,
                resolved.MatchedRuleIds,
                resolved.Text.IsSet,
                resolved.Text.Value,
                resolved.ColorSpec.IsSet,
                resolved.ColorSpec.Value);

            SpectrumJudgeApi.PublishResolved(dto);
        }

        internal static StatisticsSnapshotV1 GetStatistics(
            StatisticsScopeV1 scope,
            int playerId)
        {
            StatisticsSnapshot snapshot =
                StatisticsRuntimeService.GetSnapshot(
                    ToCoreScope(scope),
                    playerId < 0 ? (int?)null : playerId);

            return new StatisticsSnapshotV1(
                snapshot.JudgementCount,
                snapshot.MeanMilliseconds,
                snapshot.MeanAbsoluteMilliseconds,
                snapshot.MaxEarlyMilliseconds,
                snapshot.MaxLateMilliseconds,
                CopyCounts(snapshot.PrimaryRuleCounts),
                CopyCounts(snapshot.MatchedRuleCounts),
                CopyCounts(snapshot.VanillaHitMarginCounts));
        }

        internal static ProfileInfoV1 GetCurrentProfileInfo()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            return new ProfileInfoV1(
                profile != null ? profile.SchemaVersion : 0,
                profile != null ? profile.ProfileId : string.Empty,
                profile != null ? profile.Name : string.Empty,
                ProfileRuntimeService.Fingerprint,
                RestrictionRuntimeService.Enabled,
                ReviewRuntimeService.IsVanillaVisualActive);
        }

        internal static string RenderResultsTemplate(
            StatisticsScopeV1 scope,
            int playerId)
        {
            return StatisticsRuntimeService.RenderResultsTemplate(
                ToCoreScope(scope),
                playerId < 0 ? (int?)null : playerId);
        }

        internal static long GetCounter(
            string counterIdOrName,
            StatisticsScopeV1 scope,
            int playerId)
        {
            if (string.IsNullOrWhiteSpace(counterIdOrName))
                return 0;

            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null)
                return 0;

            IReadOnlyList<CounterDefinition> counters =
                ProfileCodec.ToCounterDefinitions(profile);
            CounterDefinition chosen = null;

            for (int i = 0; i < counters.Count; i++)
            {
                CounterDefinition counter = counters[i];
                if (string.Equals(counter.Id, counterIdOrName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(counter.Name, counterIdOrName, StringComparison.OrdinalIgnoreCase))
                {
                    chosen = counter;
                    break;
                }
            }

            if (chosen == null)
                return 0;

            return StatisticsRuntimeService.EvaluateCounter(
                chosen,
                ToCoreScope(scope),
                playerId < 0 ? (int?)null : playerId);
        }

        internal static ReviewInfoV1 GetReviewInfo()
        {
            ReviewSnapshot snapshot = ReviewRuntimeService.GetSnapshot();
            return new ReviewInfoV1(
                snapshot.HoldActive,
                snapshot.ModeEnabled,
                snapshot.VanillaVisualActive,
                snapshot.HasLastTiming,
                snapshot.SequenceId,
                snapshot.PlayerId,
                snapshot.TileIndex,
                snapshot.AngleDegrees,
                snapshot.Milliseconds,
                snapshot.VanillaHitMargin);
        }


        internal static CompatibilityInfoV1 GetCompatibilityInfo()
        {
            return new CompatibilityInfoV1(
                new ReadOnlyCollection<string>(new List<string>()),
                false,
                "Disabled",
                DisplayRewriteService.WriteText ? "SpectrumJudge" : "Disabled",
                DisplayRewriteService.Strategy.ToString());
        }

        internal static PlayerJudgementStateV1 GetPlayerState(int playerId)
        {
            PlayerJudgementSnapshot state =
                PlayerStateRuntimeService.GetPlayerState(playerId);

            return state == null ? null : ToPlayerDto(state);
        }

        internal static IReadOnlyList<PlayerJudgementStateV1> GetPlayerStates()
        {
            IReadOnlyList<PlayerJudgementSnapshot> states =
                PlayerStateRuntimeService.GetAllPlayerStates();
            var values = new List<PlayerJudgementStateV1>(states.Count);

            for (int i = 0; i < states.Count; i++)
                values.Add(ToPlayerDto(states[i]));

            return new ReadOnlyCollection<PlayerJudgementStateV1>(values);
        }

        internal static bool TryEvaluateColor(
            string colorSpec,
            double angleDegrees,
            double milliseconds,
            out ColorValueV1 color)
        {
            UnityEngine.Color unityColor;
            if (!VisualColorRuntime.TryEvaluateNow(
                colorSpec,
                angleDegrees,
                milliseconds,
                out unityColor))
            {
                color = null;
                return false;
            }

            color = new ColorValueV1(
                unityColor.r,
                unityColor.g,
                unityColor.b,
                unityColor.a);
            return true;
        }

        private static PlayerJudgementStateV1 ToPlayerDto(
            PlayerJudgementSnapshot state)
        {
            return new PlayerJudgementStateV1(
                state.SequenceId,
                state.PlayerId,
                state.TileIndex,
                state.TimestampUtc,
                state.RawAngleError,
                state.RawMillisecondsError,
                state.VanillaHitMargin,
                state.PrimaryRuleId,
                state.PrimaryRuleName,
                state.CustomText,
                state.ColorSpec,
                state.MatchedRuleIds);
        }

        private static StatisticsScope ToCoreScope(StatisticsScopeV1 scope)
        {
            switch (scope)
            {
                case StatisticsScopeV1.Run: return StatisticsScope.Run;
                case StatisticsScopeV1.Attempt: return StatisticsScope.Attempt;
                case StatisticsScopeV1.Reverted: return StatisticsScope.Reverted;
                case StatisticsScopeV1.Lifetime: return StatisticsScope.Lifetime;
                default: throw new ArgumentOutOfRangeException(nameof(scope));
            }
        }

        private static Dictionary<string, long> CopyCounts(
            IReadOnlyDictionary<string, long> source)
        {
            var result = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

            if (source == null)
                return result;

            foreach (KeyValuePair<string, long> pair in source)
                result[pair.Key] = pair.Value;

            return result;
        }

    }
}
