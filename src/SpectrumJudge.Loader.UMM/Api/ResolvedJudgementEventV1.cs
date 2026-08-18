using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Api
{
    public sealed class ResolvedJudgementEventV1
    {
        private readonly ReadOnlyCollection<string> _matchedRuleIds;

        public long SequenceId { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }
        public DateTime TimestampUtc { get; }
        public double RawAngleError { get; }
        public double RawMillisecondsError { get; }
        public string VanillaHitMargin { get; }
        public string PrimaryRuleId { get; }
        public string PrimaryRuleName { get; }
        public IReadOnlyList<string> MatchedRuleIds => _matchedRuleIds;
        public bool HasText { get; }
        public string Text { get; }
        public bool HasColor { get; }
        public string ColorSpec { get; }

        internal ResolvedJudgementEventV1(
            long sequenceId,
            int playerId,
            int tileIndex,
            DateTime timestampUtc,
            double rawAngleError,
            double rawMillisecondsError,
            string vanillaHitMargin,
            string primaryRuleId,
            string primaryRuleName,
            IEnumerable<string> matchedRuleIds,
            bool hasText,
            string text,
            bool hasColor,
            string colorSpec)
        {
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            TimestampUtc = timestampUtc;
            RawAngleError = rawAngleError;
            RawMillisecondsError = rawMillisecondsError;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
            PrimaryRuleId = primaryRuleId;
            PrimaryRuleName = primaryRuleName ?? string.Empty;
            HasText = hasText;
            Text = text;
            HasColor = hasColor;
            ColorSpec = colorSpec;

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
