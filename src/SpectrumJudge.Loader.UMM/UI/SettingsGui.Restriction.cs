using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Api;
using SpectrumJudge.Core;
using UnityEngine;
using UnityModManagerNet;

namespace SpectrumJudge
{
    internal static partial class SettingsGui
    {
        private static readonly string[] RestrictionModes = { "restriction.by_range", "restriction.by_rules" };
        private static readonly string[] RuleMatchModes = { "restriction.primary_rule_only", "restriction.any_matched_rule" };
        private static bool _showRestrictionIds;
        private static string _restrictionMinText = "-3";
        private static string _restrictionMaxText = "3";
        private static bool _restrictionIncludeMinimum = true;
        private static bool _restrictionIncludeMaximum = true;
        private static string _restrictionRangeBaselineSignature = string.Empty;
        private static string _restrictionRuleIds = string.Empty;
        private static string _restrictionRuleSelection = string.Empty;
        private static void DrawRestrictionEditor()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null)
            {
                GUILayout.Label(I18n.T("common.there_no_editable_profile_right_now_go"));
                return;
            }

            ProfileRestriction current = profile.Restriction ?? new ProfileRestriction();
            Section(I18n.T("restriction.judgement_restrictions"));
            GUILayout.Label(I18n.T("restriction.restrictions_only_narrow_vanilla_success_range_they"));

            bool enabled = GUILayout.Toggle(current.Enabled, I18n.T("restriction.enable_judgement_restrictions"));
            if (enabled != current.Enabled)
            {
                ProfileRestriction updated = CopyRestriction(current);
                updated.Enabled = enabled;
                RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), enabled ? I18n.T("restriction.judgement_restrictions_enabled") : I18n.T("restriction.judgement_restrictions_disabled"), I18n.T("restriction.failed_save_restriction_toggle"), true);
                return;
            }

            bool killPlayer = GUILayout.Toggle(current.KillPlayer, I18n.T("restriction.kill_player_on_failure"));
            if (killPlayer != current.KillPlayer)
            {
                ProfileRestriction updated = CopyRestriction(current);
                updated.KillPlayer = killPlayer;
                RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), I18n.T("restriction.kill_player_setting_saved"), I18n.T("restriction.failed_save_kill_player_setting"), true);
                return;
            }
            GUILayout.Label(I18n.T("restriction.kill_player_help"));

            int mode = DrawChoiceGrid(IsRuleRestriction(current) ? 1 : 0, RestrictionModes, 2);
            if (mode != (IsRuleRestriction(current) ? 1 : 0))
            {
                ProfileRestriction updated = CopyRestriction(current);
                updated.Mode = mode == 1 ? "rules" : "range";
                if (mode == 1 && updated.RuleIds.Count == 0)
                    updated.Enabled = false;
                string success = mode == 1 && updated.RuleIds.Count == 0 ? I18n.T("restriction.switched_rule_based_restrictions_no_rules_selected")
                    : I18n.T("restriction.restriction_mode_changed");
                RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), success, I18n.T("restriction.failed_change_restriction_mode"), true);
                return;
            }

            if (!IsRuleRestriction(current))
            {
                int unit = GUILayout.Toolbar(IsMillisecondUnit(current.Unit) ? 1 : 0, I18n.Labels(RuleUnits), GUILayout.Width(220f));
                if (unit != (IsMillisecondUnit(current.Unit) ? 1 : 0))
                {
                    ProfileRestriction updated = CopyRestriction(current);
                    updated.Unit = unit == 1 ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;
                    RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), I18n.T("restriction.unit_changed"), I18n.T("restriction.failed_change_unit"), true);
                    return;
                }

                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("restriction.allowed_range"), GUILayout.Width(72f));
                if (GUILayout.Button(_restrictionIncludeMinimum ? "[" : "(", GUILayout.Width(28f)))
                    _restrictionIncludeMinimum = !_restrictionIncludeMinimum;
                _restrictionMinText = GUILayout.TextField(_restrictionMinText ?? string.Empty, GUILayout.Width(100f));
                GUILayout.Label("~", GUILayout.Width(18f));
                _restrictionMaxText = GUILayout.TextField(_restrictionMaxText ?? string.Empty, GUILayout.Width(100f));
                if (GUILayout.Button(_restrictionIncludeMaximum ? "]" : ")", GUILayout.Width(28f)))
                    _restrictionIncludeMaximum = !_restrictionIncludeMaximum;
                GUILayout.Label(IsMillisecondUnit(current.Unit) ? "ms" : "°", GUILayout.Width(28f));
                if (GUILayout.Button(I18n.T("restriction.save_range"), GUILayout.Width(100f)))
                    ApplyRestrictionRange(current, _restrictionIncludeMinimum, _restrictionIncludeMaximum);
                GUILayout.EndHorizontal();
                if (IsRestrictionRangeDraftDirty(current))
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(I18n.T("restriction.range_has_unsaved_changes"));
                    if (GUILayout.Button(I18n.T("common.discard_changes"), GUILayout.Width(110f)))
                        DiscardRestrictionRangeDraft(current);
                    GUILayout.EndHorizontal();
                }
                GUILayout.Label(I18n.T("restriction.includes_endpoint_excludes_negative_early_positive_late"));
            }
            else
            {
                int match = string.Equals(current.RuleMatch, "matched", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                int nextMatch = DrawChoiceGrid(match, RuleMatchModes, 2);
                if (nextMatch != match)
                {
                    ProfileRestriction updated = CopyRestriction(current);
                    updated.RuleMatch = nextMatch == 1 ? "matched" : "primary";
                    RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), I18n.T("restriction.rule_matching_mode_saved"), I18n.T("restriction.failed_save_rule_matching_mode"), true);
                    return;
                }

                GUILayout.Label(I18n.T("restriction.enter_rule_numbers_allowed_through_such_1"));
                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("common.rule_numbers"), GUILayout.Width(72f));
                _restrictionRuleSelection = GUILayout.TextField(_restrictionRuleSelection ?? string.Empty, GUILayout.MinWidth(220f));
                if (GUILayout.Button(I18n.T("restriction.save_rule_numbers"), GUILayout.Width(100f)))
                    ApplyRestrictionRuleSelection(current);
                GUILayout.EndHorizontal();
                string appliedSelection = FormatRuleSelection(profile, current.RuleIds);
                if (!string.Equals(_restrictionRuleSelection ?? string.Empty, appliedSelection, StringComparison.Ordinal))
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(I18n.T("restriction.rule_numbers_have_unsaved_changes"));
                    if (GUILayout.Button(I18n.T("common.discard_changes"), GUILayout.Width(110f)))
                    {
                        _restrictionRuleSelection = appliedSelection;
                        _status = I18n.T("restriction.rule_number_changes_discarded");
                    }
                    GUILayout.EndHorizontal();
                }

                if (GUILayout.Button(_showRestrictionIds ? I18n.T("restriction.hide_stable_ids") : I18n.T("restriction.show_stable_ids_advanced"), GUILayout.Width(190f)))
                    _showRestrictionIds = !_showRestrictionIds;
                if (_showRestrictionIds)
                {
                    GUILayout.Label(I18n.T("restriction.stable_id_help"));
                    _restrictionRuleIds = GUILayout.TextArea(_restrictionRuleIds ?? string.Empty, GUILayout.Height(60f));
                    string appliedIds = current.RuleIds == null ? string.Empty : string.Join(",", current.RuleIds.ToArray());
                    if (!string.Equals(_restrictionRuleIds ?? string.Empty, appliedIds, StringComparison.Ordinal))
                    {
                        GUILayout.Label(I18n.T("restriction.stable_ids_have_unsaved_changes"));
                    }
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button(I18n.T("restriction.save_stable_ids"), GUILayout.Width(150f)))
                        ApplyRestrictionRuleIds(current);
                    if (!string.Equals(_restrictionRuleIds ?? string.Empty, appliedIds, StringComparison.Ordinal) &&
                        GUILayout.Button(I18n.T("common.discard_changes"), GUILayout.Width(100f)))
                    {
                        _restrictionRuleIds = appliedIds;
                        _status = I18n.T("restriction.stable_id_changes_discarded");
                    }
                    GUILayout.EndHorizontal();
                }
            }
        }

        private static bool IsRestrictionRangeDraftDirty(ProfileRestriction current)
        {
            return !string.Equals(BuildRestrictionRangeDraftSignature(), _restrictionRangeBaselineSignature ?? string.Empty, StringComparison.Ordinal);
        }

        private static string BuildRestrictionRangeDraftSignature()
        {
            return string.Join("\u001f", new[]
            {
                _restrictionMinText ?? string.Empty, _restrictionMaxText ?? string.Empty,
                _restrictionIncludeMinimum ? "1" : "0", _restrictionIncludeMaximum ? "1" : "0"
            });
        }

        private static void DiscardRestrictionRangeDraft(ProfileRestriction current)
        {
            current = current ?? new ProfileRestriction();
            _restrictionMinText = current.Minimum.ToString("0.########", CultureInfo.InvariantCulture);
            _restrictionMaxText = current.Maximum.ToString("0.########", CultureInfo.InvariantCulture);
            _restrictionIncludeMinimum = current.IncludeMinimum;
            _restrictionIncludeMaximum = current.IncludeMaximum;
            _restrictionRangeBaselineSignature = BuildRestrictionRangeDraftSignature();
            _status = I18n.T("restriction.range_changes_discarded");
        }

        private static void ApplyRestrictionRange(ProfileRestriction current, bool includeMinimum, bool includeMaximum)
        {
            double minimum;
            double maximum;
            if (!double.TryParse(_restrictionMinText, NumberStyles.Float, CultureInfo.InvariantCulture, out minimum) ||
                !double.TryParse(_restrictionMaxText, NumberStyles.Float, CultureInfo.InvariantCulture, out maximum))
            {
                _status = I18n.T("restriction.invalid_range_use_ascii_digits_decimal_point");
                return;
            }

            ProfileRestriction updated = CopyRestriction(current);
            if (minimum > maximum)
            {
                _status = I18n.T("restriction.range_start_cannot_greater_than_range_end");
                return;
            }
            updated.Mode = "range";
            updated.Minimum = minimum;
            updated.Maximum = maximum;
            updated.IncludeMinimum = includeMinimum;
            updated.IncludeMaximum = includeMaximum;
            RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), I18n.T("restriction.range_saved"), I18n.T("restriction.failed_save_range"), true);
        }

        private static void ApplyRestrictionRuleSelection(ProfileRestriction current)
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0)
            {
                _status = I18n.T("restriction.there_no_rules_select");
                return;
            }

            List<int> indexes;
            string error;
            if (!TryParseRuleSelection(_restrictionRuleSelection, profile.Rules.Count, out indexes, out error))
            {
                _status = error;
                return;
            }

            var ids = new List<string>();
            for (int i = 0; i < indexes.Count; i++)
            {
                ProfileRule rule = profile.Rules[indexes[i]];
                if (rule != null && !string.IsNullOrWhiteSpace(rule.Id))
                    ids.Add(rule.Id);
            }

            if (ids.Count == 0)
            {
                _status = I18n.T("restriction.selected_rule_has_no_usable_stable_id");
                return;
            }

            ProfileRestriction updated = CopyRestriction(current);
            updated.Mode = "rules";
            updated.RuleIds = ids;
            RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), current.Enabled ? I18n.T("restriction.rule_numbers_saved_restrictions_active")
                    : I18n.T("restriction.rule_numbers_saved_judgement_restrictions_currently_off"), I18n.T("restriction.failed_save_rule_numbers"), true);
        }

        private static bool TryParseRuleSelection(string text, int count, out List<int> indexes, out string error)
        {
            indexes = new List<int>();
            error = string.Empty;
            if (count <= 0)
            {
                error = I18n.T("restriction.there_no_rules");
                return false;
            }

            string source = (text ?? string.Empty).Trim();
            if (source.Length == 0)
            {
                error = I18n.T("restriction.enter_rule_numbers_such_1_15_31");
                return false;
            }

            string[] tokens = source.Split(new[] { ',', '，', ';', '；', ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);
            var seen = new HashSet<int>();
            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i].Trim();
                int dash = token.IndexOf('-');
                if (dash < 0)
                {
                    int single;
                    if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out single) || single < 1 || single > count)
                    {
                        error = I18n.T("restriction.invalid_rule_number") + token + I18n.T("restriction.valid_range_1") + count.ToString(CultureInfo.InvariantCulture) + "。";
                        return false;
                    }
                    if (seen.Add(single - 1))
                        indexes.Add(single - 1);
                    continue;
                }

                int from;
                int to;
                if (!int.TryParse(token.Substring(0, dash), NumberStyles.Integer, CultureInfo.InvariantCulture, out from) ||
                    !int.TryParse(token.Substring(dash + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out to) ||
                    from < 1 || to < 1 || from > count || to > count)
                {
                    error = I18n.T("restriction.invalid_rule_range") + token + I18n.T("restriction.valid_range_1") + count.ToString(CultureInfo.InvariantCulture) + "。";
                    return false;
                }

                int step = from <= to ? 1 : -1;
                for (int value = from; ; value += step)
                {
                    if (seen.Add(value - 1))
                        indexes.Add(value - 1);
                    if (value == to)
                        break;
                }
            }

            return indexes.Count > 0;
        }

        private static string FormatRuleSelection(SpectrumProfile profile, IList<string> ruleIds)
        {
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0 || ruleIds == null || ruleIds.Count == 0)
            {
                return string.Empty;
            }

            var selected = new HashSet<string>(ruleIds, StringComparer.Ordinal);
            var numbers = new List<int>();
            for (int i = 0; i < profile.Rules.Count; i++)
            {
                ProfileRule rule = profile.Rules[i];
                if (rule != null && selected.Contains(rule.Id))
                    numbers.Add(i + 1);
            }
            if (numbers.Count == 0)
                return string.Empty;

            var parts = new List<string>();
            int start = numbers[0];
            int previous = start;
            for (int i = 1; i <= numbers.Count; i++)
            {
                bool contiguous = i < numbers.Count && numbers[i] == previous + 1;
                if (contiguous)
                {
                    previous = numbers[i];
                    continue;
                }

                parts.Add(start == previous ? start.ToString(CultureInfo.InvariantCulture)
                    : start.ToString(CultureInfo.InvariantCulture) + "-" + previous.ToString(CultureInfo.InvariantCulture));
                if (i < numbers.Count)
                {
                    start = numbers[i];
                    previous = start;
                }
            }
            return string.Join(",", parts.ToArray());
        }

        private static void ApplyRestrictionRuleIds(ProfileRestriction current)
        {
            var ids = new List<string>();
            string[] parts = (_restrictionRuleIds ?? string.Empty).Split(new[] { ',', ';', '\n', '\r', '\t', ' ' },
                StringSplitOptions.RemoveEmptyEntries);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < parts.Length; i++)
            {
                string value = parts[i].Trim();
                if (value.Length > 0 && seen.Add(value))
                    ids.Add(value);
            }

            if (ids.Count == 0)
            {
                _status = I18n.T("restriction.enter_least_one_stable_id");
                return;
            }

            ProfileRestriction updated = CopyRestriction(current);
            updated.Mode = "rules";
            updated.RuleIds = ids;
            RunUiAction(() => ProfileRuntimeService.UpdateRestriction(updated), I18n.T("restriction.stable_ids_saved"), I18n.T("restriction.failed_save_stable_ids"), true);
        }

        private static ProfileRestriction CopyRestriction(ProfileRestriction source)
        {
            source = source ?? new ProfileRestriction();
            return new ProfileRestriction
            {
                Enabled = source.Enabled, Mode = source.Mode, Unit = source.Unit, Minimum = source.Minimum,
                Maximum = source.Maximum, IncludeMinimum = source.IncludeMinimum,
                IncludeMaximum = source.IncludeMaximum, MatchRoundingEnabled = source.MatchRoundingEnabled,
                MatchRoundingDigits = source.MatchRoundingDigits, MatchRoundingMode = source.MatchRoundingMode,
                RuleIds = source.RuleIds != null ? new List<string>(source.RuleIds) : new List<string>(),
                RuleMatch = source.RuleMatch, KillPlayer = source.KillPlayer
            };
        }

        private static bool IsRuleRestriction(ProfileRestriction restriction)
        {
            return restriction != null && (string.Equals(restriction.Mode, "rules", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(restriction.Mode, "RuleIds", StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsMillisecondUnit(string unit)
        {
            TimingUnit parsed;
            return TimingUnitCodec.TryParse(unit, out parsed) && parsed == TimingUnit.Milliseconds;
        }
    }
}
