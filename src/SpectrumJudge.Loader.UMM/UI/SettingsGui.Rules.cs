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
        private static readonly string[] RuleUnits = { "rules.angle", "rules.milliseconds" };
        private static readonly string[] RoundingModes = { "rules.round_half_up", "rules.banker_s_rounding", "rules.truncate" };
        private static bool _showRuleAdvanced;
        private static bool _showRuleBatch;
        private static int _selectedRuleIndex;
        private static string _ruleJumpText = "1";
        private static string _ruleSearchText = string.Empty;
        private static string _ruleBatchSelection = string.Empty;
        private static bool _ruleEnabled;
        private static string _ruleNameText = string.Empty;
        private static string _rulePriorityText = "0";
        private static string _ruleUnit = TimingUnitCodec.AngleToken;
        private static string _ruleMinimumText = "-1";
        private static string _ruleMaximumText = "1";
        private static bool _ruleIncludeMinimum = true;
        private static bool _ruleIncludeMaximum = true;
        private static bool _ruleRoundingEnabled;
        private static string _ruleRoundingDigitsText = "0";
        private static string _ruleRoundingMode = "AwayFromZero";
        private static bool _ruleMatchFailMiss;
        private static bool _ruleMatchFailOverload;
        private static bool _ruleTextSet;
        private static string _ruleText = string.Empty;
        private static bool _ruleColorSet;
        private static string _ruleColor = string.Empty;
        private static void DrawRulesPage()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null)
            {
                GUILayout.Label(I18n.T("common.there_no_editable_profile_right_now_go"));
                return;
            }
            if (profile.Rules == null || profile.Rules.Count == 0)
            {
                GUILayout.Label(I18n.T("rules.empty_profile_help"));
                return;
            }

            _selectedRuleIndex = Math.Max(0, Math.Min(profile.Rules.Count - 1, _selectedRuleIndex));
            ProfileRule selected = profile.Rules[_selectedRuleIndex] ?? new ProfileRule();

            if (profile.Rules.Count > 1)
                GUILayout.Label(I18n.T("rules.multiple_rules_match_higher_priority_wins_priorities"));

            Section(I18n.T("rules.current_rule"));
            int navigationDelta = 0;
            bool jumpRequested = false;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("rules.previous"), GUILayout.Width(80f)))
                navigationDelta = -1;
            GUILayout.Label((_selectedRuleIndex + 1).ToString(CultureInfo.InvariantCulture) +
                " / " + profile.Rules.Count.ToString(CultureInfo.InvariantCulture), GUILayout.Width(84f));
            if (GUILayout.Button(I18n.T("rules.next"), GUILayout.Width(80f)))
                navigationDelta = 1;
            GUILayout.EndHorizontal();
            if (profile.Rules.Count > 12)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("rules.jump"), GUILayout.Width(72f));
                _ruleJumpText = GUILayout.TextField(_ruleJumpText ?? string.Empty, GUILayout.Width(76f));
                if (GUILayout.Button(I18n.T("rules.go"), GUILayout.Width(64f)))
                    jumpRequested = true;
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("rules.find_name"), GUILayout.Width(72f));
                _ruleSearchText = GUILayout.TextField(_ruleSearchText ?? string.Empty, GUILayout.MinWidth(140f));
                if (GUILayout.Button(I18n.T("rules.find_next"), GUILayout.Width(90f)))
                    DeferUiAction(FindNextRuleByName);
                GUILayout.EndHorizontal();
            }

            if (navigationDelta != 0)
            {
                int target = _selectedRuleIndex + navigationDelta;
                DeferUiAction(() => SelectRule(target));
            }

            if (jumpRequested)
                DeferUiAction(JumpToRule);

            if (profile.Rules.Count <= 1)
            {
                _showRuleBatch = false;
            }
            else
            {
                if (GUILayout.Button(_showRuleBatch ? I18n.T("rules.hide_batch_actions") : I18n.T("rules.batch_actions"), GUILayout.Width(110f)))
                    _showRuleBatch = !_showRuleBatch;
                if (_showRuleBatch)
                {
                    GUILayout.Label(I18n.T("rules.select_by_current_rule_numbers_supports_1"));
                    DrawTextFieldRow(I18n.T("common.rule_numbers"), ref _ruleBatchSelection, 110f);
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button(I18n.T("rules.enable_selected")))
                        DeferUiAction(() => ApplyBatchEnabled(true));
                    if (GUILayout.Button(I18n.T("rules.disable_selected")))
                        DeferUiAction(() => ApplyBatchEnabled(false));
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button(I18n.T("rules.copy_current_text_selected")))
                        DeferUiAction(() => ApplyBatchDisplayPatch(true, false));
                    if (GUILayout.Button(I18n.T("rules.copy_current_color_selected")))
                        DeferUiAction(() => ApplyBatchDisplayPatch(false, true));
                    GUILayout.EndHorizontal();
                    GUILayout.Label(I18n.T("rules.custom_enabled_state_copied_too_current_rule"));
                }
            }

            Section(I18n.T("rules.rule"));
            _ruleEnabled = GUILayout.Toggle(_ruleEnabled, I18n.T("rules.enable_rule"));
            DrawTextFieldRow(I18n.T("rules.name"), ref _ruleNameText, 110f);

            int unit = GUILayout.Toolbar(IsMillisecondUnit(_ruleUnit) ? 1 : 0, I18n.Labels(RuleUnits), GUILayout.Width(220f));
            _ruleUnit = unit == 1 ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;

            GUILayout.BeginHorizontal();
            GUILayout.Label(I18n.T("rules.range"), GUILayout.Width(72f));
            if (GUILayout.Button(_ruleIncludeMinimum ? "[" : "(", GUILayout.Width(28f)))
                _ruleIncludeMinimum = !_ruleIncludeMinimum;
            _ruleMinimumText = GUILayout.TextField(_ruleMinimumText ?? string.Empty, GUILayout.Width(100f));
            GUILayout.Label("~", GUILayout.Width(18f));
            _ruleMaximumText = GUILayout.TextField(_ruleMaximumText ?? string.Empty, GUILayout.Width(100f));
            if (GUILayout.Button(_ruleIncludeMaximum ? "]" : ")", GUILayout.Width(28f)))
                _ruleIncludeMaximum = !_ruleIncludeMaximum;
            GUILayout.Label(IsMillisecondUnit(_ruleUnit) ? "ms" : "°", GUILayout.Width(28f));
            GUILayout.EndHorizontal();
            GUILayout.Label(I18n.T("rules.negative_early_positive_late"));

            _ruleTextSet = GUILayout.Toggle(_ruleTextSet, I18n.T("common.custom_judgement_text"));
            if (_ruleTextSet)
            {
                GUILayout.Label(I18n.T("rules.text_template"));
                _ruleText = GUILayout.TextArea(_ruleText ?? string.Empty, GUILayout.MinHeight(48f));

                GUILayout.BeginHorizontal();
                if (GUILayout.Button(I18n.T("rules.vanilla")))
                    _ruleText = "{vanilla}";
                if (GUILayout.Button(I18n.T("rules.vanilla_ms")))
                    _ruleText = "{vanilla} {ms:+0.00}ms";
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(I18n.T("rules.rule_name_ms")))
                    _ruleText = "{judge} {ms:+0.00}ms";
                if (GUILayout.Button(I18n.T("rules.hide_text")))
                    _ruleText = string.Empty;
                GUILayout.EndHorizontal();
                GUILayout.Label(I18n.T("rules.available_value_value_value_value_value_value"));
            }

            bool colorWasSet = _ruleColorSet;
            _ruleColorSet = GUILayout.Toggle(_ruleColorSet, I18n.T("rules.custom_judgement_color"));
            if (_ruleColorSet && !colorWasSet)
                PrepareColorEditorAfterEnable();
            if (_ruleColorSet)
                DrawRuleColorEditor();

            if (GUILayout.Button(_showRuleAdvanced ? I18n.T("common.hide_advanced_settings") : I18n.T("common.advanced_settings"), GUILayout.Width(160f)))
                _showRuleAdvanced = !_showRuleAdvanced;

            if (_showRuleAdvanced)
            {
                DrawReadOnlyRow(I18n.T("rules.stable_rule_id"), selected.Id ?? string.Empty, 110f);
                DrawTextFieldRow(I18n.T("rules.priority"), ref _rulePriorityText, 110f);

                _ruleRoundingEnabled = GUILayout.Toggle(_ruleRoundingEnabled, I18n.T("rules.round_before_matching"));
                if (_ruleRoundingEnabled)
                {
                    int digits;
                    if (!int.TryParse(_ruleRoundingDigitsText, NumberStyles.Integer, CultureInfo.InvariantCulture, out digits))
                        digits = 0;
                    digits = DrawIntSliderValue(I18n.T("rules.decimal_digits"), Math.Max(0, Math.Min(15, digits)), 0, 15, value => value.ToString(CultureInfo.InvariantCulture));
                    _ruleRoundingDigitsText = digits.ToString(CultureInfo.InvariantCulture);
                    int rounding = RoundingModeIndex(_ruleRoundingMode);
                    rounding = DrawChoiceGrid(rounding, RoundingModes, 3);
                    _ruleRoundingMode = RoundingModeValue(rounding);
                }

                GUILayout.Label(I18n.T("rules.special_fail_help"));
                _ruleMatchFailMiss = GUILayout.Toggle(_ruleMatchFailMiss, I18n.T("rules.match_fail_miss"));
                _ruleMatchFailOverload = GUILayout.Toggle(_ruleMatchFailOverload, I18n.T("rules.match_fail_overload"));
            }

            UpdateRuleDirtyState();
            if (_ruleDirty)
            {
                Section(I18n.T("rules.rule_has_changes"));
                GUILayout.Label(I18n.T("rules.changes_auto_saved_switching_rules_pages_number"));
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(I18n.T("rules.save_rule")))
                    DeferUiAction(SaveCurrentRule);
                if (GUILayout.Button(I18n.T("common.discard_changes")))
                    DeferUiAction(DiscardCurrentRuleDraft);
                GUILayout.EndHorizontal();
            }
            Section(I18n.T("rules.more_actions"));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("rules.duplicate")))
                DeferUiAction(DuplicateCurrentRule);
            if (GUILayout.Button(I18n.T("rules.delete_rule")))
                DeferUiAction(DeleteCurrentRule);
            GUILayout.EndHorizontal();
        }
    }
}
