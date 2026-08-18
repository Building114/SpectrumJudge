using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Core
{
    public sealed class StatisticsSnapshot
    {
        private readonly ReadOnlyDictionary<string, long> _primaryRuleCounts;
        private readonly ReadOnlyDictionary<string, long> _matchedRuleCounts;
        private readonly ReadOnlyDictionary<string, long> _vanillaHitMarginCounts;

        public long JudgementCount { get; }
        public double SumMilliseconds { get; }
        public double SumAbsoluteMilliseconds { get; }
        public double? MaxEarlyMilliseconds { get; }
        public double? MaxLateMilliseconds { get; }

        public bool HasJudgements => JudgementCount > 0;

        public double MeanMilliseconds =>
            JudgementCount == 0 ? 0.0 : SumMilliseconds / JudgementCount;

        public double MeanAbsoluteMilliseconds =>
            JudgementCount == 0 ? 0.0 : SumAbsoluteMilliseconds / JudgementCount;

        public IReadOnlyDictionary<string, long> PrimaryRuleCounts => _primaryRuleCounts;
        public IReadOnlyDictionary<string, long> MatchedRuleCounts => _matchedRuleCounts;
        public IReadOnlyDictionary<string, long> VanillaHitMarginCounts => _vanillaHitMarginCounts;

        internal StatisticsSnapshot(
            long judgementCount,
            double sumMilliseconds,
            double sumAbsoluteMilliseconds,
            double? maxEarlyMilliseconds,
            double? maxLateMilliseconds,
            IDictionary<string, long> primaryRuleCounts,
            IDictionary<string, long> matchedRuleCounts,
            IDictionary<string, long> vanillaHitMarginCounts)
        {
            JudgementCount = judgementCount;
            SumMilliseconds = sumMilliseconds;
            SumAbsoluteMilliseconds = sumAbsoluteMilliseconds;
            MaxEarlyMilliseconds = maxEarlyMilliseconds;
            MaxLateMilliseconds = maxLateMilliseconds;

            _primaryRuleCounts = new ReadOnlyDictionary<string, long>(
                new Dictionary<string, long>(primaryRuleCounts ?? new Dictionary<string, long>(), StringComparer.Ordinal));

            _matchedRuleCounts = new ReadOnlyDictionary<string, long>(
                new Dictionary<string, long>(matchedRuleCounts ?? new Dictionary<string, long>(), StringComparer.Ordinal));

            _vanillaHitMarginCounts = new ReadOnlyDictionary<string, long>(
                new Dictionary<string, long>(vanillaHitMarginCounts ?? new Dictionary<string, long>(), StringComparer.OrdinalIgnoreCase));
        }

        public long GetPrimaryRuleCount(string ruleId)
        {
            if (string.IsNullOrWhiteSpace(ruleId))
                return 0;

            long value;
            return _primaryRuleCounts.TryGetValue(ruleId, out value) ? value : 0;
        }

        public long GetMatchedRuleCount(string ruleId)
        {
            if (string.IsNullOrWhiteSpace(ruleId))
                return 0;

            long value;
            return _matchedRuleCounts.TryGetValue(ruleId, out value) ? value : 0;
        }

        public long GetMatchedRuleCount(IEnumerable<string> ruleIds)
        {
            if (ruleIds == null)
                return 0;

            long total = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (string ruleId in ruleIds)
            {
                if (string.IsNullOrWhiteSpace(ruleId) || !seen.Add(ruleId))
                    continue;

                total += GetMatchedRuleCount(ruleId);
            }

            return total;
        }

        public long GetVanillaHitMarginCount(string hitMargin)
        {
            if (string.IsNullOrWhiteSpace(hitMargin))
                return 0;

            long value;
            return _vanillaHitMarginCounts.TryGetValue(hitMargin, out value) ? value : 0;
        }

        public static StatisticsSnapshot Empty =>
            new StatisticsSnapshot(
                0,
                0.0,
                0.0,
                null,
                null,
                new Dictionary<string, long>(),
                new Dictionary<string, long>(),
                new Dictionary<string, long>());
    }
}
