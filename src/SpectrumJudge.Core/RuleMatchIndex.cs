using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    internal sealed class RuleMatchIndex
    {
        internal sealed class Entry
        {
            public JudgementRule Rule { get; }
            public int DefinitionIndex { get; }

            public Entry(JudgementRule rule, int definitionIndex)
            {
                Rule = rule;
                DefinitionIndex = definitionIndex;
            }
        }

        private sealed class Node
        {
            public double Center;
            public Entry[] ByMinimum;
            public Entry[] ByMaximum;
            public Node Left;
            public Node Right;
        }

        private readonly Node _angleRoot;
        private readonly Node _millisecondsRoot;
        private readonly Entry[] _rounded;

        public int IndexedRuleCount { get; }
        public int RoundedRuleCount => _rounded.Length;

        public RuleMatchIndex(RuleSetSnapshot ruleSet)
        {
            if (ruleSet == null)
                throw new ArgumentNullException(nameof(ruleSet));

            var angle = new List<Entry>();
            var milliseconds = new List<Entry>();
            var rounded = new List<Entry>();

            for (int i = 0; i < ruleSet.Rules.Count; i++)
            {
                JudgementRule rule = ruleSet.Rules[i];
                if (!rule.Enabled)
                    continue;

                var entry = new Entry(rule, i);
                if (rule.MatchRounding.Enabled)
                {
                    rounded.Add(entry);
                    continue;
                }

                if (rule.Unit == TimingUnit.AngleDegrees)
                    angle.Add(entry);
                else
                    milliseconds.Add(entry);
            }

            _angleRoot = Build(angle);
            _millisecondsRoot = Build(milliseconds);
            _rounded = rounded.ToArray();
            IndexedRuleCount = angle.Count + milliseconds.Count;
        }

        public List<Entry> FindMatches(JudgementFacts facts)
        {
            if (facts == null)
                throw new ArgumentNullException(nameof(facts));

            var result = new List<Entry>();
            Query(_angleRoot, facts.AngleDegrees, result);
            Query(_millisecondsRoot, facts.Milliseconds, result);

            for (int i = 0; i < _rounded.Length; i++)
            {
                Entry entry = _rounded[i];
                if (entry.Rule.Matches(facts))
                    result.Add(entry);
            }

            return result;
        }

        private static Node Build(List<Entry> entries)
        {
            if (entries == null || entries.Count == 0)
                return null;

            var pivots = new double[entries.Count];
            for (int i = 0; i < entries.Count; i++)
                pivots[i] = Pivot(entries[i].Rule.Interval);
            Array.Sort(pivots);
            double center = pivots[pivots.Length / 2];

            var left = new List<Entry>();
            var right = new List<Entry>();
            var crossing = new List<Entry>();

            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                NumericInterval interval = entry.Rule.Interval;
                if (interval.Maximum < center)
                    left.Add(entry);
                else if (interval.Minimum > center)
                    right.Add(entry);
                else
                    crossing.Add(entry);
            }

            crossing.Sort((a, b) =>
            {
                int minimum = a.Rule.Interval.Minimum.CompareTo(b.Rule.Interval.Minimum);
                return minimum != 0
                    ? minimum
                    : a.DefinitionIndex.CompareTo(b.DefinitionIndex);
            });
            Entry[] byMinimum = crossing.ToArray();

            crossing.Sort((a, b) =>
            {
                int maximum = b.Rule.Interval.Maximum.CompareTo(a.Rule.Interval.Maximum);
                return maximum != 0
                    ? maximum
                    : a.DefinitionIndex.CompareTo(b.DefinitionIndex);
            });
            Entry[] byMaximum = crossing.ToArray();

            return new Node
            {
                Center = center,
                ByMinimum = byMinimum,
                ByMaximum = byMaximum,
                Left = Build(left),
                Right = Build(right)
            };
        }

        private static void Query(Node node, double value, List<Entry> result)
        {
            if (node == null || double.IsNaN(value))
                return;

            if (value < node.Center)
            {
                for (int i = 0; i < node.ByMinimum.Length; i++)
                {
                    Entry entry = node.ByMinimum[i];
                    if (entry.Rule.Interval.Minimum > value)
                        break;
                    if (entry.Rule.Interval.Contains(value))
                        result.Add(entry);
                }

                Query(node.Left, value, result);
                return;
            }

            if (value > node.Center)
            {
                for (int i = 0; i < node.ByMaximum.Length; i++)
                {
                    Entry entry = node.ByMaximum[i];
                    if (entry.Rule.Interval.Maximum < value)
                        break;
                    if (entry.Rule.Interval.Contains(value))
                        result.Add(entry);
                }

                Query(node.Right, value, result);
                return;
            }

            for (int i = 0; i < node.ByMinimum.Length; i++)
            {
                Entry entry = node.ByMinimum[i];
                if (entry.Rule.Interval.Contains(value))
                    result.Add(entry);
            }
        }

        private static double Pivot(NumericInterval interval)
        {
            double min = interval.Minimum;
            double max = interval.Maximum;
            bool minFinite = !double.IsInfinity(min);
            bool maxFinite = !double.IsInfinity(max);

            if (minFinite && maxFinite)
                return (min / 2.0) + (max / 2.0);
            if (minFinite)
                return min;
            if (maxFinite)
                return max;
            return 0.0;
        }
    }
}
