using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Api
{
    public sealed class StatisticsSnapshotV1
    {
        private readonly ReadOnlyDictionary<string, long> _primaryRuleCounts;
        private readonly ReadOnlyDictionary<string, long> _matchedRuleCounts;
        private readonly ReadOnlyDictionary<string, long> _vanillaHitMarginCounts;

        public long JudgementCount { get; }
        public double MeanMilliseconds { get; }
        public double MeanAbsoluteMilliseconds { get; }
        public double? MaxEarlyMilliseconds { get; }
        public double? MaxLateMilliseconds { get; }

        public IReadOnlyDictionary<string, long> PrimaryRuleCounts => _primaryRuleCounts;
        public IReadOnlyDictionary<string, long> MatchedRuleCounts => _matchedRuleCounts;
        public IReadOnlyDictionary<string, long> VanillaHitMarginCounts => _vanillaHitMarginCounts;

        internal StatisticsSnapshotV1(
            long judgementCount,
            double meanMilliseconds,
            double meanAbsoluteMilliseconds,
            double? maxEarlyMilliseconds,
            double? maxLateMilliseconds,
            IDictionary<string, long> primaryRuleCounts,
            IDictionary<string, long> matchedRuleCounts,
            IDictionary<string, long> vanillaHitMarginCounts)
        {
            JudgementCount = judgementCount;
            MeanMilliseconds = meanMilliseconds;
            MeanAbsoluteMilliseconds = meanAbsoluteMilliseconds;
            MaxEarlyMilliseconds = maxEarlyMilliseconds;
            MaxLateMilliseconds = maxLateMilliseconds;

            _primaryRuleCounts = new ReadOnlyDictionary<string, long>(
                new Dictionary<string, long>(
                    primaryRuleCounts ?? new Dictionary<string, long>(),
                    StringComparer.Ordinal));

            _matchedRuleCounts = new ReadOnlyDictionary<string, long>(
                new Dictionary<string, long>(
                    matchedRuleCounts ?? new Dictionary<string, long>(),
                    StringComparer.Ordinal));

            _vanillaHitMarginCounts = new ReadOnlyDictionary<string, long>(
                new Dictionary<string, long>(
                    vanillaHitMarginCounts ?? new Dictionary<string, long>(),
                    StringComparer.OrdinalIgnoreCase));
        }
    }
}
