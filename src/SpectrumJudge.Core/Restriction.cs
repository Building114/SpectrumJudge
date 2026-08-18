using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Core
{
    public enum RestrictionMode
    {
        Disabled = 0,
        TimingRange = 1,
        RuleIds = 2
    }

    public enum RestrictionRuleMatch
    {
        Primary = 0,
        AnyMatched = 1
    }

    public sealed class RestrictionDefinition
    {
        private readonly ReadOnlyCollection<string> _ruleIds;
        private readonly HashSet<string> _ruleIdSet;

        public RestrictionMode Mode { get; }
        public TimingUnit Unit { get; }
        public NumericInterval Interval { get; }
        public RoundingSpec MatchRounding { get; }
        public IReadOnlyList<string> RuleIds => _ruleIds;
        public RestrictionRuleMatch RuleMatch { get; }
        public bool KillPlayer { get; }

        public bool Enabled => Mode != RestrictionMode.Disabled;

        public RestrictionDefinition(
            RestrictionMode mode,
            TimingUnit unit,
            NumericInterval interval,
            RoundingSpec matchRounding,
            IEnumerable<string> ruleIds,
            RestrictionRuleMatch ruleMatch,
            bool killPlayer = false)
        {
            Mode = mode;
            Unit = unit;
            Interval = interval;
            MatchRounding = matchRounding ?? RoundingSpec.Disabled;
            RuleMatch = ruleMatch;
            KillPlayer = killPlayer;

            var ids = new List<string>();
            _ruleIdSet = new HashSet<string>(StringComparer.Ordinal);
            if (ruleIds != null)
            {
                foreach (string ruleId in ruleIds)
                {
                    if (string.IsNullOrWhiteSpace(ruleId) || !_ruleIdSet.Add(ruleId))
                        continue;
                    ids.Add(ruleId);
                }
            }
            _ruleIds = new ReadOnlyCollection<string>(ids);

            if (Mode == RestrictionMode.TimingRange && Interval == null)
                throw new ArgumentException("TimingRange restriction requires an interval.", nameof(interval));
            if (Mode == RestrictionMode.RuleIds && _ruleIds.Count == 0)
                throw new ArgumentException("RuleIds restriction requires at least one rule id.", nameof(ruleIds));
        }

        public static RestrictionDefinition Disabled =>
            new RestrictionDefinition(
                RestrictionMode.Disabled,
                TimingUnit.AngleDegrees,
                new NumericInterval(0, 0, true, true),
                RoundingSpec.Disabled,
                Array.Empty<string>(),
                RestrictionRuleMatch.Primary,
                false);

        internal bool ContainsRuleId(string ruleId)
        {
            return !string.IsNullOrWhiteSpace(ruleId) && _ruleIdSet.Contains(ruleId);
        }
    }

    public sealed class RestrictionDecision
    {
        public bool Allowed { get; }
        public string Reason { get; }
        public double? ComparedValue { get; }

        public RestrictionDecision(bool allowed, string reason, double? comparedValue = null)
        {
            Allowed = allowed;
            Reason = reason ?? string.Empty;
            ComparedValue = comparedValue;
        }
    }

    public static class RestrictionEvaluator
    {
        public static RestrictionDecision Evaluate(
            RestrictionDefinition definition,
            JudgementFacts facts,
            ResolvedJudgement resolved)
        {
            if (definition == null || !definition.Enabled)
                return new RestrictionDecision(true, "disabled");
            if (facts == null)
                throw new ArgumentNullException(nameof(facts));

            if (definition.Mode == RestrictionMode.TimingRange)
            {
                double value = definition.Unit == TimingUnit.Milliseconds
                    ? facts.Milliseconds
                    : facts.AngleDegrees;

                value = definition.MatchRounding.Apply(value);
                bool allowed = definition.Interval.Contains(value);
                return new RestrictionDecision(
                    allowed,
                    allowed ? "timing range matched" : "outside timing range",
                    value);
            }

            if (definition.Mode == RestrictionMode.RuleIds)
            {
                if (resolved == null)
                    return new RestrictionDecision(false, "no resolved judgement");

                if (definition.RuleMatch == RestrictionRuleMatch.Primary)
                {
                    bool primaryAllowed = definition.ContainsRuleId(resolved.PrimaryRuleId);
                    return new RestrictionDecision(
                        primaryAllowed,
                        primaryAllowed ? "primary rule allowed" : "primary rule not allowed");
                }

                for (int i = 0; i < resolved.MatchedRuleIds.Count; i++)
                {
                    if (definition.ContainsRuleId(resolved.MatchedRuleIds[i]))
                        return new RestrictionDecision(true, "matched rule allowed");
                }

                return new RestrictionDecision(false, "no allowed rule matched");
            }

            return new RestrictionDecision(true, "unknown mode treated as disabled");
        }
    }
}
