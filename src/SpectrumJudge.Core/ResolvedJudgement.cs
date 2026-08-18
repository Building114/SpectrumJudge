using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Core
{
    public sealed class ResolvedValue<T>
    {
        public bool IsSet { get; }
        public T Value { get; }
        public string SourceRuleId { get; }
        public bool IsDefault => IsSet && SourceRuleId == null;

        public ResolvedValue(bool isSet, T value, string sourceRuleId)
        {
            IsSet = isSet;
            Value = value;
            SourceRuleId = sourceRuleId;
        }

        public static ResolvedValue<T> Unset =>
            new ResolvedValue<T>(false, default(T), null);
    }

    public sealed class ResolvedJudgement
    {
        private readonly ReadOnlyCollection<string> _matchedRuleIds;

        public JudgementFacts Facts { get; }
        public string PrimaryRuleId { get; }
        public string PrimaryRuleName { get; }
        public IReadOnlyList<string> MatchedRuleIds => _matchedRuleIds;

        public ResolvedValue<string> Text { get; }
        public ResolvedValue<string> ColorSpec { get; }

        public bool HasAnyRuleMatch => _matchedRuleIds.Count > 0;

        internal ResolvedJudgement(
            JudgementFacts facts,
            string primaryRuleId,
            string primaryRuleName,
            IList<string> matchedRuleIds,
            ResolvedValue<string> text,
            ResolvedValue<string> colorSpec)
        {
            Facts = facts;
            PrimaryRuleId = primaryRuleId;
            PrimaryRuleName = primaryRuleName;
            _matchedRuleIds = new ReadOnlyCollection<string>(
                new List<string>(matchedRuleIds));
            Text = text;
            ColorSpec = colorSpec;
        }
    }
}
