using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Core
{
    public sealed class CounterDefinition
    {
        private readonly ReadOnlyCollection<string> _ruleIds;

        public string Id { get; }
        public string Name { get; }
        public IReadOnlyList<string> RuleIds => _ruleIds;
        public bool CountPrimaryOnly { get; }

        public CounterDefinition(
            string id,
            string name,
            IEnumerable<string> ruleIds,
            bool countPrimaryOnly = false)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Counter id is required.", nameof(id));

            Id = id;
            Name = name ?? string.Empty;
            CountPrimaryOnly = countPrimaryOnly;

            var unique = new HashSet<string>(StringComparer.Ordinal);
            var list = new List<string>();

            if (ruleIds != null)
            {
                foreach (string ruleId in ruleIds)
                {
                    if (string.IsNullOrWhiteSpace(ruleId) || !unique.Add(ruleId))
                        continue;

                    list.Add(ruleId);
                }
            }

            _ruleIds = new ReadOnlyCollection<string>(list);
        }

        public long Evaluate(StatisticsSnapshot snapshot)
        {
            if (snapshot == null)
                return 0;

            long total = 0;

            for (int i = 0; i < _ruleIds.Count; i++)
            {
                total += CountPrimaryOnly
                    ? snapshot.GetPrimaryRuleCount(_ruleIds[i])
                    : snapshot.GetMatchedRuleCount(_ruleIds[i]);
            }

            return total;
        }
    }
}
