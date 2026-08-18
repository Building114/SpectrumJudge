using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Api
{
    public sealed class PlayerJudgementStateV1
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
        public string CustomText { get; }
        public string ColorSpec { get; }
        public IReadOnlyList<string> MatchedRuleIds => _matchedRuleIds;

        internal PlayerJudgementStateV1(
            long sequenceId,
            int playerId,
            int tileIndex,
            DateTime timestampUtc,
            double rawAngleError,
            double rawMillisecondsError,
            string vanillaHitMargin,
            string primaryRuleId,
            string primaryRuleName,
            string customText,
            string colorSpec,
            IEnumerable<string> matchedRuleIds)
        {
            SequenceId = sequenceId;
            PlayerId = playerId;
            TileIndex = tileIndex;
            TimestampUtc = timestampUtc;
            RawAngleError = rawAngleError;
            RawMillisecondsError = rawMillisecondsError;
            VanillaHitMargin = vanillaHitMargin ?? string.Empty;
            PrimaryRuleId = primaryRuleId ?? string.Empty;
            PrimaryRuleName = primaryRuleName ?? string.Empty;
            CustomText = customText ?? string.Empty;
            ColorSpec = colorSpec ?? string.Empty;

            var list = new List<string>();
            if (matchedRuleIds != null)
            {
                foreach (string id in matchedRuleIds)
                {
                    if (!string.IsNullOrWhiteSpace(id))
                        list.Add(id);
                }
            }
            _matchedRuleIds = new ReadOnlyCollection<string>(list);
        }
    }
}
