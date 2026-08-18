using System;

namespace SpectrumJudge.Core
{
    public sealed class JudgementRule
    {
        public string Id { get; }
        public string Name { get; }
        public bool Enabled { get; }
        public int Priority { get; }
        public TimingUnit Unit { get; }
        public NumericInterval Interval { get; }
        public RoundingSpec MatchRounding { get; }
        public bool MatchFailMiss { get; }
        public bool MatchFailOverload { get; }
        public RulePatch Patch { get; }

        public JudgementRule(
            string id,
            string name,
            TimingUnit unit,
            NumericInterval interval,
            RulePatch patch,
            int priority = 0,
            bool enabled = true,
            RoundingSpec matchRounding = null,
            bool matchFailMiss = false,
            bool matchFailOverload = false)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Rule id is required.", nameof(id));
            if (interval == null)
                throw new ArgumentNullException(nameof(interval));

            Id = id;
            Name = name ?? string.Empty;
            Enabled = enabled;
            Priority = priority;
            Unit = unit;
            Interval = interval;
            MatchRounding = matchRounding ?? RoundingSpec.Disabled;
            MatchFailMiss = matchFailMiss;
            MatchFailOverload = matchFailOverload;
            Patch = patch ?? RulePatch.Empty;
        }

        public double SelectRawValue(JudgementFacts facts)
        {
            if (facts == null)
                throw new ArgumentNullException(nameof(facts));

            return Unit == TimingUnit.AngleDegrees
                ? facts.AngleDegrees
                : facts.Milliseconds;
        }

        public double SelectMatchValue(JudgementFacts facts)
        {
            return MatchRounding.Apply(SelectRawValue(facts));
        }

        public bool AllowsVanillaHitMargin(JudgementFacts facts)
        {
            if (facts == null)
                throw new ArgumentNullException(nameof(facts));

            switch (facts.VanillaFailure)
            {
                case VanillaFailureKind.Miss:
                    return MatchFailMiss;
                case VanillaFailureKind.Overload:
                    return MatchFailOverload;
                case VanillaFailureKind.Invalid:
                    return false;
            }

            if (VanillaHitMarginSemantics.IsFailMiss(facts.VanillaHitMargin))
                return MatchFailMiss;
            if (VanillaHitMarginSemantics.IsFailOverload(facts.VanillaHitMargin))
                return MatchFailOverload;
            return true;
        }

        public bool Matches(JudgementFacts facts)
        {
            return Enabled && AllowsVanillaHitMargin(facts) && Interval.Contains(SelectMatchValue(facts));
        }
    }
}
