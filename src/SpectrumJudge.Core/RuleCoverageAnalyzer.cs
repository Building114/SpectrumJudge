using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public static class RuleCoverageAnalyzer
    {
        private sealed class Interval
        {
            public double Minimum;
            public double Maximum;
            public bool IncludeMinimum;
            public bool IncludeMaximum;
        }

        public static bool CoversAngleRange(
            IList<ProfileRule> rules,
            double minimum,
            double maximum,
            bool includeMinimum = true,
            bool includeMaximum = true)
        {
            if (rules == null || rules.Count == 0)
                return false;
            if (double.IsNaN(minimum) || double.IsNaN(maximum) || minimum > maximum)
                return false;

            var intervals = new List<Interval>();
            for (int i = 0; i < rules.Count; i++)
            {
                ProfileRule rule = rules[i];
                if (!IsEligibleAngleRule(rule))
                    continue;

                double start = Math.Max(minimum, rule.Minimum);
                double end = Math.Min(maximum, rule.Maximum);
                if (start > end)
                    continue;

                bool startIncluded = start > rule.Minimum
                    ? true
                    : rule.IncludeMinimum;
                bool endIncluded = end < rule.Maximum
                    ? true
                    : rule.IncludeMaximum;

                if (start == minimum)
                    startIncluded = startIncluded && includeMinimum;
                if (end == maximum)
                    endIncluded = endIncluded && includeMaximum;

                if (start == end && !(startIncluded && endIncluded))
                    continue;

                intervals.Add(new Interval
                {
                    Minimum = start,
                    Maximum = end,
                    IncludeMinimum = startIncluded,
                    IncludeMaximum = endIncluded
                });
            }

            if (intervals.Count == 0)
                return false;

            intervals.Sort(CompareIntervals);

            double coveredEnd = minimum;
            bool coveredEndIncluded = !includeMinimum;
            bool started = false;

            for (int i = 0; i < intervals.Count; i++)
            {
                Interval interval = intervals[i];

                if (!started)
                {
                    if (interval.Minimum > minimum)
                        return false;
                    if (interval.Minimum == minimum && includeMinimum && !interval.IncludeMinimum)
                        return false;

                    coveredEnd = interval.Maximum;
                    coveredEndIncluded = interval.IncludeMaximum;
                    started = true;
                }
                else
                {
                    if (interval.Minimum > coveredEnd)
                        return false;

                    if (interval.Minimum == coveredEnd &&
                        !coveredEndIncluded &&
                        !interval.IncludeMinimum)
                    {
                        return false;
                    }

                    if (interval.Maximum > coveredEnd)
                    {
                        coveredEnd = interval.Maximum;
                        coveredEndIncluded = interval.IncludeMaximum;
                    }
                    else if (interval.Maximum == coveredEnd)
                    {
                        coveredEndIncluded = coveredEndIncluded || interval.IncludeMaximum;
                    }
                }

                if (coveredEnd > maximum)
                    return true;
                if (coveredEnd == maximum &&
                    (!includeMaximum || coveredEndIncluded))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsEligibleAngleRule(ProfileRule rule)
        {
            if (rule == null || !rule.Enabled)
                return false;
            TimingUnit unit;
            if (!TimingUnitCodec.TryParse(rule.Unit, out unit) ||
                unit != TimingUnit.AngleDegrees)
                return false;
            if (rule.MatchRoundingEnabled)
                return false;
            if (double.IsNaN(rule.Minimum) || double.IsNaN(rule.Maximum))
                return false;
            return rule.Minimum <= rule.Maximum;
        }

        private static int CompareIntervals(Interval left, Interval right)
        {
            int minimum = left.Minimum.CompareTo(right.Minimum);
            if (minimum != 0)
                return minimum;

            if (left.IncludeMinimum != right.IncludeMinimum)
                return left.IncludeMinimum ? -1 : 1;

            int maximum = right.Maximum.CompareTo(left.Maximum);
            if (maximum != 0)
                return maximum;

            if (left.IncludeMaximum != right.IncludeMaximum)
                return left.IncludeMaximum ? -1 : 1;

            return 0;
        }
    }
}
