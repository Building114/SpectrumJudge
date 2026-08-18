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
        private static bool _ruleDirty;
        private static string _ruleBaselineSignature = string.Empty;
        private static string _pendingDeleteRuleId = string.Empty;
        private static float _pendingDeleteExpiresAt;
        private static void SaveCurrentRule()
        {
            if (TryCommitRuleDraft(I18n.T("rules.manual_save")))
                _status = I18n.T("rules.rule_saved");
        }

        private static void DiscardCurrentRuleDraft()
        {
            UpdateRuleDirtyState();
            if (!_ruleDirty)
            {
                _status = I18n.T("rules.there_no_changes_discard");
                return;
            }

            RefreshRuleFields();
            CancelPendingDeleteConfirmation();
            _status = I18n.T("rules.rule_changes_discarded");
        }

        private static bool TryCommitRuleDraft(string reason)
        {
            UpdateRuleDirtyState();
            if (!_ruleDirty)
                return true;

            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0 || _selectedRuleIndex < 0 || _selectedRuleIndex >= profile.Rules.Count)
            {
                return true;
            }

            int priority;
            int roundingDigits;
            double minimum;
            double maximum;
            if (!int.TryParse(_rulePriorityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out priority) ||
                !int.TryParse(_ruleRoundingDigitsText, NumberStyles.Integer, CultureInfo.InvariantCulture, out roundingDigits) ||
                !double.TryParse(_ruleMinimumText, NumberStyles.Float, CultureInfo.InvariantCulture, out minimum) ||
                !double.TryParse(_ruleMaximumText, NumberStyles.Float, CultureInfo.InvariantCulture, out maximum))
            {
                _status = I18n.T("rules.range_priority_decimal_digits_invalid_use_ascii");
                return false;
            }

            if (roundingDigits < 0 || roundingDigits > 15)
            {
                _status = I18n.T("rules.decimal_digits_must_between_0_15_input");
                return false;
            }

            if (minimum > maximum)
            {
                _status = I18n.T("rules.range_start_cannot_greater_than_range_end");
                return false;
            }

            if (_ruleColorSet)
            {
                ParsedColorSpec parsedColor;
                if (!ColorSpecParser.TryParse(_ruleColor, out parsedColor))
                {
                    _status = _ruleColorMode == 0 ? I18n.T("rules.invalid_color")
                        : _ruleColorMode == 4 ? I18n.T("rules.invalid_advanced_color_expression_check_syntax_comparison")
                            : I18n.T("rules.there_problem_color_settings_check_range_numbers");
                    return false;
                }
            }

            ProfileRule source = profile.Rules[_selectedRuleIndex];
            var updated = new ProfileRule
            {
                Id = source.Id, Name = (_ruleNameText ?? string.Empty).Trim(), Enabled = _ruleEnabled, Priority = priority,
                Unit = IsMillisecondUnit(_ruleUnit) ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken, Minimum = minimum,
                Maximum = maximum, IncludeMinimum = _ruleIncludeMinimum, IncludeMaximum = _ruleIncludeMaximum, MatchRoundingEnabled = _ruleRoundingEnabled,
                MatchRoundingDigits = roundingDigits, MatchRoundingMode = _ruleRoundingMode,
                MatchFailMiss = _ruleMatchFailMiss, MatchFailOverload = _ruleMatchFailOverload,
                TextSet = _ruleTextSet, Text = _ruleTextSet ? _ruleText ?? string.Empty : null,
                ColorSet = _ruleColorSet, Color = _ruleColorSet ? _ruleColor ?? string.Empty : null
            };

            try
            {
                ProfileRuntimeService.UpdateRule(_selectedRuleIndex, updated);
                _ruleDirty = false;
                RefreshRuleFields();
                _status = reason + I18n.T("rules.rule_auto_saved");
                return true;
            }
            catch (Exception ex)
            {
                _status = I18n.T("rules.save_failed_input_still_here") + I18n.Error(ex.Message);
                return false;
            }
        }

        private static void UpdateRuleDirtyState()
        {
            if (_selectedRuleIndex < 0)
                return;
            _ruleDirty = !string.Equals(BuildRuleDraftSignature(), _ruleBaselineSignature, StringComparison.Ordinal);
        }

        private static string BuildRuleDraftSignature()
        {
            return string.Join("\u001f", new[]
            {
                _ruleEnabled ? "1" : "0", _ruleNameText ?? string.Empty, _rulePriorityText ?? string.Empty, _ruleUnit ?? string.Empty,
                _ruleMinimumText ?? string.Empty, _ruleMaximumText ?? string.Empty, _ruleIncludeMinimum ? "1" : "0", _ruleIncludeMaximum ? "1" : "0",
                _ruleRoundingEnabled ? "1" : "0", _ruleRoundingDigitsText ?? string.Empty, _ruleRoundingMode ?? string.Empty,
                _ruleMatchFailMiss ? "1" : "0", _ruleMatchFailOverload ? "1" : "0", _ruleTextSet ? "1" : "0",
                _ruleText ?? string.Empty, _ruleColorSet ? "1" : "0", _ruleColor ?? string.Empty
            });
        }

        private static void DuplicateCurrentRule()
        {
            if (!TryCommitRuleDraft(I18n.T("rules.save_before_copying")))
                return;

            try
            {
                _selectedRuleIndex = ProfileRuntimeService.DuplicateRule(_selectedRuleIndex);
                RefreshEditorFields();
                _status = I18n.T("rules.rule_copied_new_rule_has_new_stable");
            }
            catch (Exception ex)
            {
                _status = I18n.T("rules.failed_copy_rule") + I18n.Error(ex.Message);
            }
        }

        private static void DeleteCurrentRule()
        {
            if (!TryCommitRuleDraft(I18n.T("rules.save_before_deleting")))
                return;

            try
            {
                SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
                string currentId = profile != null && profile.Rules != null && _selectedRuleIndex >= 0 && _selectedRuleIndex < profile.Rules.Count
                    ? profile.Rules[_selectedRuleIndex].Id ?? string.Empty : string.Empty;

                bool confirmationActive = string.Equals(_pendingDeleteRuleId, currentId, StringComparison.Ordinal) &&
                    Time.realtimeSinceStartup <= _pendingDeleteExpiresAt;
                if (ProfileRuntimeService.RuleHasReferences(_selectedRuleIndex) && !confirmationActive)
                {
                    _pendingDeleteRuleId = currentId;
                    _pendingDeleteExpiresAt = Time.realtimeSinceStartup + 8f;
                    _status = I18n.T("rules.rule_used_by_counter_judgement_restriction_click");
                    return;
                }

                CancelPendingDeleteConfirmation();
                _selectedRuleIndex = ProfileRuntimeService.DeleteRule(_selectedRuleIndex);
                RefreshEditorFields();
                _status = I18n.T("rules.rule_related_references_were_deleted_pre_delete");
            }
            catch (Exception ex)
            {
                _status = I18n.T("rules.failed_delete_rule") + I18n.Error(ex.Message);
            }
        }

        private static void SelectRule(int index)
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0)
                return;

            int target = Math.Max(0, Math.Min(profile.Rules.Count - 1, index));
            if (target == _selectedRuleIndex)
                return;

            if (!TryCommitRuleDraft(I18n.T("rules.switch_rule")))
                return;

            _selectedRuleIndex = target;
            RefreshRuleFields();
        }

        private static void FindNextRuleByName()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0)
            {
                _status = I18n.T("rules.there_no_rules_search");
                return;
            }

            string query = (_ruleSearchText ?? string.Empty).Trim();
            if (query.Length == 0)
            {
                _status = I18n.T("rules.enter_rule_name_search_first");
                return;
            }
            if (!TryCommitRuleDraft(I18n.T("rules.save_before_searching_rules")))
                return;

            profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0)
            {
                _status = I18n.T("rules.profile_became_unavailable_after_saving_go_back");
                return;
            }

            int count = profile.Rules.Count;
            for (int offset = 1; offset <= count; offset++)
            {
                int index = (_selectedRuleIndex + offset + count) % count;
                ProfileRule rule = profile.Rules[index];
                string name = rule != null ? rule.Name ?? string.Empty : string.Empty;
                if (name.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                SelectRule(index);
                _status = I18n.T("rules.found_rule") + (index + 1).ToString(CultureInfo.InvariantCulture) +
                    I18n.T("rules.count_suffix") + (string.IsNullOrWhiteSpace(name) ? I18n.T("rules.unnamed") : name) +
                    I18n.T("rules.click_again_find_next_one");
                return;
            }

            _status = I18n.T("rules.no_rule_name_contains") + query + I18n.T("rules.name_suffix");
        }

        private static void JumpToRule()
        {
            int value;
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            int count = profile != null && profile.Rules != null ? profile.Rules.Count : 0;
            if (!int.TryParse(_ruleJumpText, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) || value < 1 || value > count)
            {
                _status = count > 0 ? I18n.T("rules.enter_rule_number_1") + count.ToString(CultureInfo.InvariantCulture) + I18n.T("rules.number_suffix")
                    : I18n.T("rules.there_no_rules_jump");
                return;
            }
            SelectRule(value - 1);
        }

        private static void RefreshRuleFields()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0)
            {
                _selectedRuleIndex = -1;
                return;
            }

            _selectedRuleIndex = Math.Max(0, Math.Min(profile.Rules.Count - 1, _selectedRuleIndex));
            ProfileRule rule = profile.Rules[_selectedRuleIndex] ?? new ProfileRule();
            _ruleJumpText = (_selectedRuleIndex + 1).ToString(CultureInfo.InvariantCulture);
            _ruleEnabled = rule.Enabled;
            _ruleNameText = rule.Name ?? string.Empty;
            _rulePriorityText = rule.Priority.ToString(CultureInfo.InvariantCulture);
            _ruleUnit = rule.Unit ?? TimingUnitCodec.AngleToken;
            _ruleMinimumText = rule.Minimum.ToString("0.########", CultureInfo.InvariantCulture);
            _ruleMaximumText = rule.Maximum.ToString("0.########", CultureInfo.InvariantCulture);
            _ruleIncludeMinimum = rule.IncludeMinimum;
            _ruleIncludeMaximum = rule.IncludeMaximum;
            _ruleRoundingEnabled = rule.MatchRoundingEnabled;
            _ruleRoundingDigitsText = rule.MatchRoundingDigits.ToString(CultureInfo.InvariantCulture);
            _ruleRoundingMode = string.IsNullOrWhiteSpace(rule.MatchRoundingMode) ? "AwayFromZero" : rule.MatchRoundingMode;
            _ruleMatchFailMiss = rule.MatchFailMiss;
            _ruleMatchFailOverload = rule.MatchFailOverload;
            _ruleTextSet = rule.TextSet;
            _ruleText = rule.Text ?? string.Empty;
            _ruleColorSet = rule.ColorSet;
            _ruleColor = rule.Color ?? string.Empty;
            RefreshFriendlyColorEditor();
            _ruleBaselineSignature = BuildRuleDraftSignature();
            _ruleDirty = false;
            CancelPendingDeleteConfirmation();
        }

        private static void CancelPendingDeleteConfirmation()
        {
            _pendingDeleteRuleId = string.Empty;
            _pendingDeleteExpiresAt = 0f;
        }
    }
}
