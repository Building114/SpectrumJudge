using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Core
{
    public sealed class RuleSetSnapshot
    {
        private readonly ReadOnlyCollection<JudgementRule> _rules;

        public IReadOnlyList<JudgementRule> Rules => _rules;
        public JudgementDefaults Defaults { get; }

        public RuleSetSnapshot(
            IEnumerable<JudgementRule> rules,
            JudgementDefaults defaults = null)
        {
            if (rules == null)
                throw new ArgumentNullException(nameof(rules));

            var list = new List<JudgementRule>();
            var ids = new HashSet<string>(StringComparer.Ordinal);

            foreach (JudgementRule rule in rules)
            {
                if (rule == null)
                    throw new ArgumentException("Rule list cannot contain null.", nameof(rules));

                if (!ids.Add(rule.Id))
                    throw new ArgumentException(
                        "Duplicate rule id: " + rule.Id,
                        nameof(rules));

                list.Add(rule);
            }

            _rules = new ReadOnlyCollection<JudgementRule>(list);
            Defaults = defaults ?? new JudgementDefaults();
        }

        public static RuleSetSnapshot Empty =>
            new RuleSetSnapshot(Array.Empty<JudgementRule>());
    }
}
