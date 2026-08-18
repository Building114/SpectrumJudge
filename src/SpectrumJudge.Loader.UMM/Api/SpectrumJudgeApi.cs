using System;
using System.Collections.Generic;

namespace SpectrumJudge.Api
{
    public static class SpectrumJudgeApi
    {
        public const int ApiVersion = 2;
        public const string ApiSemanticVersion = "2.0";

        public static event Action<RawTimingEventV1> RawTimingCaptured;
        public static event Action<ResolvedJudgementEventV1> JudgementResolved;

        public static StatisticsSnapshotV1 GetStatistics(
            StatisticsScopeV1 scope,
            int playerId = -1)
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetStatistics(
                scope,
                playerId);
        }

        public static ProfileInfoV1 GetCurrentProfileInfo()
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetCurrentProfileInfo();
        }

        public static string RenderResultsTemplate(
            StatisticsScopeV1 scope = StatisticsScopeV1.Run,
            int playerId = -1)
        {
            return global::SpectrumJudge.ApiRuntimeBridge.RenderResultsTemplate(
                scope,
                playerId);
        }

        public static long GetCounter(
            string counterIdOrName,
            StatisticsScopeV1 scope = StatisticsScopeV1.Run,
            int playerId = -1)
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetCounter(
                counterIdOrName,
                scope,
                playerId);
        }

        public static ReviewInfoV1 GetReviewInfo()
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetReviewInfo();
        }


        public static CompatibilityInfoV1 GetCompatibilityInfo()
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetCompatibilityInfo();
        }

        public static PlayerJudgementStateV1 GetPlayerState(int playerId)
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetPlayerState(playerId);
        }

        public static IReadOnlyList<PlayerJudgementStateV1> GetPlayerStates()
        {
            return global::SpectrumJudge.ApiRuntimeBridge.GetPlayerStates();
        }

        public static bool TryEvaluateColor(
            string colorSpec,
            double angleDegrees,
            double milliseconds,
            out ColorValueV1 color)
        {
            return global::SpectrumJudge.ApiRuntimeBridge.TryEvaluateColor(
                colorSpec,
                angleDegrees,
                milliseconds,
                out color);
        }

        internal static void PublishRaw(RawTimingEventV1 value)
        {
            PublishSafely(RawTimingCaptured, value);
        }

        internal static void PublishResolved(ResolvedJudgementEventV1 value)
        {
            PublishSafely(JudgementResolved, value);
        }

        private static void PublishSafely<T>(
            Action<T> handlers,
            T value)
        {
            if (handlers == null)
                return;

            Delegate[] invocationList = handlers.GetInvocationList();

            for (int i = 0; i < invocationList.Length; i++)
            {
                try
                {
                    ((Action<T>)invocationList[i])(value);
                }
                catch
                {
                }
            }
        }
    }
}
