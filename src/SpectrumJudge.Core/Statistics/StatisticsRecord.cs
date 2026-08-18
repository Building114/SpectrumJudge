using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Core
{
    public sealed class StatisticsRecord
    {
        private readonly ReadOnlyCollection<string> _matchedRuleIds;

        public long SequenceId { get; }
        public int PlayerId { get; }
        public DateTime TimestampUtc { get; }
        public double AngleDegrees { get; }
        public double Milliseconds { get; }
        public string VanillaHitMargin { get; }
        public string PrimaryRuleId { get; }
        public IReadOnlyList<string> MatchedRuleIds => _matchedRuleIds;

        public StatisticsRecord(
            long sequenceId,
            int playerId,
            DateTime timestampUtc,
            double angleDegrees,
            double milliseconds,
            string vanillaHitMargin,
            string primaryRuleId,
            IEnumerable<string> matchedRuleIds)
        {
            SequenceId = sequenceId;
            PlayerId = playerId;
            TimestampUtc = timestampUtc;
            AngleDegrees = angleDegrees;
            Milliseconds = milliseconds;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
            PrimaryRuleId = primaryRuleId;

            var ids = new List<string>();
            if (matchedRuleIds != null)
            {
                foreach (string id in matchedRuleIds)
                {
                    if (!string.IsNullOrWhiteSpace(id))
                        ids.Add(id);
                }
            }

            _matchedRuleIds = new ReadOnlyCollection<string>(ids);
        }
    }
}
