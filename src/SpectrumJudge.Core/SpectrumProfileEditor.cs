using System;
using System.Collections.Generic;
using System.Globalization;

namespace SpectrumJudge.Core
{
    public sealed class ProfileRuleEditResult
    {
        public SpectrumProfile Profile { get; }
        public int SelectedIndex { get; }

        public ProfileRuleEditResult(
            SpectrumProfile profile,
            int selectedIndex)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            SelectedIndex = selectedIndex;
        }
    }

    public static class SpectrumProfileEditor
    {
        public static SpectrumProfile Clone(SpectrumProfile source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            return ProfileCodec.Deserialize(ProfileCodec.Serialize(source));
        }

        public static SpectrumProfile UpdateRule(
            SpectrumProfile source,
            int index,
            ProfileRule rule)
        {
            if (rule == null)
                throw new ArgumentNullException(nameof(rule));

            SpectrumProfile updated = Clone(source);
            ValidateRuleIndex(updated, index, nameof(index));
            updated.Rules[index] = CopyRule(rule);
            ProfileCodec.ValidateProfile(updated);
            return updated;
        }

        public static SpectrumProfile SetRulesEnabled(
            SpectrumProfile source,
            IReadOnlyList<int> indexes,
            bool enabled)
        {
            SpectrumProfile updated = Clone(source);
            ValidateSelection(indexes);

            for (int i = 0; i < indexes.Count; i++)
            {
                int index = indexes[i];
                ValidateRuleIndex(updated, index, nameof(indexes));
                if (updated.Rules[index] != null)
                    updated.Rules[index].Enabled = enabled;
            }

            ProfileCodec.ValidateProfile(updated);
            return updated;
        }

        public static SpectrumProfile CopyRuleDisplayPatch(
            SpectrumProfile source,
            int sourceIndex,
            IReadOnlyList<int> indexes,
            bool copyText,
            bool copyColor)
        {
            SpectrumProfile updated = Clone(source);
            ValidateRuleIndex(updated, sourceIndex, nameof(sourceIndex));
            ValidateSelection(indexes);
            if (!copyText && !copyColor)
                throw new ArgumentException("No display field selected.");

            ProfileRule sourceRule = updated.Rules[sourceIndex] ?? new ProfileRule();
            for (int i = 0; i < indexes.Count; i++)
            {
                int index = indexes[i];
                ValidateRuleIndex(updated, index, nameof(indexes));

                ProfileRule target = updated.Rules[index];
                if (target == null)
                    continue;

                if (copyText)
                {
                    target.TextSet = sourceRule.TextSet;
                    target.Text = sourceRule.Text;
                }

                if (copyColor)
                {
                    target.ColorSet = sourceRule.ColorSet;
                    target.Color = sourceRule.Color;
                }
            }

            ProfileCodec.ValidateProfile(updated);
            return updated;
        }

        public static ProfileRuleEditResult DuplicateRule(
            SpectrumProfile source,
            int index)
        {
            SpectrumProfile updated = Clone(source);
            ValidateRuleIndex(updated, index, nameof(index));

            ProfileRule copy = CopyRule(updated.Rules[index]);
            copy.Id = BuildUniqueRuleId(updated, copy.Id);
            copy.Name = string.IsNullOrWhiteSpace(copy.Name)
                ? copy.Id
                : copy.Name + " 副本";

            int target = index + 1;
            updated.Rules.Insert(target, copy);
            ProfileCodec.ValidateProfile(updated);
            return new ProfileRuleEditResult(updated, target);
        }

        public static ProfileRuleEditResult DeleteRule(
            SpectrumProfile source,
            int index)
        {
            SpectrumProfile updated = Clone(source);
            ValidateRuleIndex(updated, index, nameof(index));

            string removedId = updated.Rules[index] != null
                ? updated.Rules[index].Id ?? string.Empty
                : string.Empty;
            updated.Rules.RemoveAt(index);
            RemoveRuleReferences(updated, removedId);

            ProfileCodec.ValidateProfile(updated);
            int selected = updated.Rules.Count == 0
                ? -1
                : Math.Min(index, updated.Rules.Count - 1);
            return new ProfileRuleEditResult(updated, selected);
        }

        public static SpectrumProfile UpdateRestriction(
            SpectrumProfile source,
            ProfileRestriction restriction)
        {
            if (restriction == null)
                throw new ArgumentNullException(nameof(restriction));

            SpectrumProfile updated = Clone(source);
            updated.Restriction = CopyRestriction(restriction);
            ProfileCodec.ValidateProfile(updated);
            return updated;
        }

        public static SpectrumProfile UpdateResultsTemplate(
            SpectrumProfile source,
            string template)
        {
            ResultTemplateEngine.ValidateTemplate(template ?? string.Empty);
            SpectrumProfile updated = Clone(source);
            updated.ResultsTemplate = template ?? string.Empty;
            ProfileCodec.ValidateProfile(updated);
            return updated;
        }

        public static bool RuleHasReferences(
            SpectrumProfile profile,
            int index)
        {
            if (profile == null ||
                profile.Rules == null ||
                index < 0 ||
                index >= profile.Rules.Count)
            {
                return false;
            }

            string id = profile.Rules[index] != null
                ? profile.Rules[index].Id
                : string.Empty;
            if (string.IsNullOrEmpty(id))
                return false;

            if (profile.Counters != null)
            {
                for (int i = 0; i < profile.Counters.Count; i++)
                {
                    ProfileCounter counter = profile.Counters[i];
                    if (counter != null &&
                        counter.RuleIds != null &&
                        counter.RuleIds.Contains(id))
                    {
                        return true;
                    }
                }
            }

            return profile.Restriction != null &&
                profile.Restriction.RuleIds != null &&
                profile.Restriction.RuleIds.Contains(id);
        }

        public static ProfileRule CopyRule(ProfileRule source)
        {
            source = source ?? new ProfileRule();
            return new ProfileRule
            {
                Id = source.Id ?? string.Empty,
                Name = source.Name ?? string.Empty,
                Enabled = source.Enabled,
                Priority = source.Priority,
                Unit = source.Unit ?? TimingUnitCodec.AngleToken,
                Minimum = source.Minimum,
                Maximum = source.Maximum,
                IncludeMinimum = source.IncludeMinimum,
                IncludeMaximum = source.IncludeMaximum,
                MatchRoundingEnabled = source.MatchRoundingEnabled,
                MatchRoundingDigits = source.MatchRoundingDigits,
                MatchRoundingMode = source.MatchRoundingMode ?? "AwayFromZero",
                TextSet = source.TextSet,
                Text = source.Text,
                ColorSet = source.ColorSet,
                Color = source.Color,
                MatchFailMiss = source.MatchFailMiss,
                MatchFailOverload = source.MatchFailOverload
            };
        }

        private static ProfileRestriction CopyRestriction(ProfileRestriction source)
        {
            var copy = new ProfileRestriction
            {
                Enabled = source.Enabled,
                Mode = source.Mode ?? "range",
                Unit = source.Unit ?? TimingUnitCodec.AngleToken,
                Minimum = source.Minimum,
                Maximum = source.Maximum,
                IncludeMinimum = source.IncludeMinimum,
                IncludeMaximum = source.IncludeMaximum,
                MatchRoundingEnabled = source.MatchRoundingEnabled,
                MatchRoundingDigits = source.MatchRoundingDigits,
                MatchRoundingMode = source.MatchRoundingMode ?? "AwayFromZero",
                RuleMatch = source.RuleMatch ?? "primary",
                KillPlayer = source.KillPlayer
            };
            copy.RuleIds = source.RuleIds == null
                ? new List<string>()
                : new List<string>(source.RuleIds);
            return copy;
        }

        private static void RemoveRuleReferences(
            SpectrumProfile profile,
            string removedId)
        {
            if (string.IsNullOrEmpty(removedId))
                return;

            for (int i = 0; i < profile.Counters.Count; i++)
            {
                ProfileCounter counter = profile.Counters[i];
                if (counter == null || counter.RuleIds == null)
                    continue;

                counter.RuleIds.RemoveAll(id =>
                    string.Equals(id, removedId, StringComparison.Ordinal));
            }

            if (profile.Restriction == null ||
                profile.Restriction.RuleIds == null)
            {
                return;
            }

            profile.Restriction.RuleIds.RemoveAll(id =>
                string.Equals(id, removedId, StringComparison.Ordinal));
            if (profile.Restriction.Enabled &&
                string.Equals(
                    profile.Restriction.Mode,
                    "rules",
                    StringComparison.OrdinalIgnoreCase) &&
                profile.Restriction.RuleIds.Count == 0)
            {
                profile.Restriction.Enabled = false;
            }
        }

        private static string BuildUniqueRuleId(
            SpectrumProfile profile,
            string sourceId)
        {
            string prefix = string.IsNullOrWhiteSpace(sourceId)
                ? "rule"
                : sourceId.Trim();
            var used = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < profile.Rules.Count; i++)
            {
                ProfileRule rule = profile.Rules[i];
                if (rule != null && !string.IsNullOrWhiteSpace(rule.Id))
                    used.Add(rule.Id);
            }

            for (int suffix = 2; suffix < 100000; suffix++)
            {
                string candidate = prefix + "-copy-" +
                    suffix.ToString(CultureInfo.InvariantCulture);
                if (!used.Contains(candidate))
                    return candidate;
            }

            return prefix + "-copy-" + Guid.NewGuid().ToString("N");
        }

        private static void ValidateSelection(IReadOnlyList<int> indexes)
        {
            if (indexes == null || indexes.Count == 0)
                throw new ArgumentException("Rule selection is empty.", nameof(indexes));
        }

        private static void ValidateRuleIndex(
            SpectrumProfile profile,
            int index,
            string parameterName)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));
            if (profile.Rules == null ||
                index < 0 ||
                index >= profile.Rules.Count)
            {
                throw new ArgumentOutOfRangeException(parameterName);
            }
        }
    }
}
