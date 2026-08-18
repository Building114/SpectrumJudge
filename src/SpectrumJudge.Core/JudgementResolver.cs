using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public sealed class JudgementResolver
    {
        private sealed class Match
        {
            public JudgementRule Rule { get; }
            public int DefinitionIndex { get; }

            public Match(JudgementRule rule, int definitionIndex)
            {
                Rule = rule;
                DefinitionIndex = definitionIndex;
            }
        }

        private readonly object _indexGate = new object();
        private RuleSetSnapshot _indexedRuleSet;
        private RuleMatchIndex _index;

        public ResolvedJudgement Resolve(
            RuleSetSnapshot ruleSet,
            JudgementFacts facts)
        {
            if (ruleSet == null)
                throw new ArgumentNullException(nameof(ruleSet));
            if (facts == null)
                throw new ArgumentNullException(nameof(facts));

            RuleMatchIndex index = GetIndex(ruleSet);
            List<RuleMatchIndex.Entry> indexedMatches = index.FindMatches(facts);
            var matches = new List<Match>(indexedMatches.Count);

            for (int i = 0; i < indexedMatches.Count; i++)
            {
                RuleMatchIndex.Entry entry = indexedMatches[i];
                if (!entry.Rule.AllowsVanillaHitMargin(facts))
                    continue;
                matches.Add(new Match(entry.Rule, entry.DefinitionIndex));
            }

            matches.Sort(CompareMatches);

            string primaryRuleId = null;
            string primaryRuleName = null;

            if (matches.Count > 0)
            {
                primaryRuleId = matches[0].Rule.Id;
                primaryRuleName = matches[0].Rule.Name;
            }

            var matchedIds = new List<string>();
            foreach (Match match in matches)
                matchedIds.Add(match.Rule.Id);

            ResolvedValue<string> text = ResolveField(
                matches,
                ruleSet.Defaults.Text,
                patch => patch.Text);

            ResolvedValue<string> color = ResolveField(
                matches,
                ruleSet.Defaults.ColorSpec,
                patch => patch.ColorSpec);

            return new ResolvedJudgement(
                facts,
                primaryRuleId,
                primaryRuleName,
                matchedIds,
                text,
                color);
        }

        private RuleMatchIndex GetIndex(RuleSetSnapshot ruleSet)
        {
            lock (_indexGate)
            {
                if (!ReferenceEquals(_indexedRuleSet, ruleSet) || _index == null)
                {
                    _index = new RuleMatchIndex(ruleSet);
                    _indexedRuleSet = ruleSet;
                }

                return _index;
            }
        }

        private static int CompareMatches(Match x, Match y)
        {
            int priority = y.Rule.Priority.CompareTo(x.Rule.Priority);
            if (priority != 0)
                return priority;

            // Same priority: later definition wins.
            return y.DefinitionIndex.CompareTo(x.DefinitionIndex);
        }

        private static ResolvedValue<string> ResolveField(
            IList<Match> matches,
            OptionalValue<string> defaultValue,
            Func<RulePatch, OptionalValue<string>> selector)
        {
            foreach (Match match in matches)
            {
                OptionalValue<string> candidate = selector(match.Rule.Patch);
                if (candidate.IsSet)
                {
                    return new ResolvedValue<string>(
                        true,
                        candidate.Value,
                        match.Rule.Id);
                }
            }

            if (defaultValue != null && defaultValue.IsSet)
            {
                return new ResolvedValue<string>(
                    true,
                    defaultValue.Value,
                    null);
            }

            return ResolvedValue<string>.Unset;
        }
    }
}
