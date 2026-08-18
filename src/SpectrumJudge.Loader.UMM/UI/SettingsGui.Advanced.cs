using System;
using System.Globalization;
using SpectrumJudge.Api;
using SpectrumJudge.Core;
using UnityEngine;
using UnityModManagerNet;

namespace SpectrumJudge
{
    internal static partial class SettingsGui
    {
        private static bool _showSyntaxReference;
        private static string _resultsTemplateText = string.Empty;
        private static string _resultsTemplateBaseline = string.Empty;
        private static string _reviewHoldKeyText = LocalPreferencesPolicy.DefaultReviewHoldKey.ToString();
        private static string _reviewToggleKeyText = LocalPreferencesPolicy.DefaultReviewToggleKey.ToString();
        private static void DrawAdvancedPage(ref bool preferencesChanged)
        {
            Section(I18n.T("advanced.profile_files_json"));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("advanced.copy_profile_json")))
                RunUiAction(() => GUIUtility.systemCopyBuffer = ProfileRuntimeService.ExportCurrentJson(), I18n.T("advanced.profile_json_copied"), I18n.T("advanced.failed_copy_json"), false);
            if (GUILayout.Button(I18n.T("advanced.import_json_clipboard")))
                RunUiAction(() => ProfileRuntimeService.ImportJson(GUIUtility.systemCopyBuffer), I18n.T("advanced.profile_json_imported"), I18n.T("advanced.failed_import_json"), true);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("advanced.reload_disk")))
                RunUiAction(() => ProfileRuntimeService.ReloadFromDisk(),
                    () => ProfileRuntimeService.LastStatus + I18n.T("common.something_looks_wrong_use_recovery_point_created"),
                    I18n.T("advanced.reload_failed"), true);
            if (GUILayout.Button(I18n.T("advanced.save_disk_now")))
                RunUiAction(() => ProfileRuntimeService.SaveCurrent(), I18n.T("advanced.current_profile_saved_disk"), I18n.T("advanced.failed_save_disk"),
                    true);
            GUILayout.EndHorizontal();
            GUILayout.Label(I18n.T("advanced.persistence_help"));

            Section(I18n.T("advanced.results_template"));
            _resultsTemplateText = GUILayout.TextArea(_resultsTemplateText ?? string.Empty, GUILayout.Height(58f));
            bool templateDirty = !string.Equals(_resultsTemplateText ?? string.Empty, _resultsTemplateBaseline ?? string.Empty, StringComparison.Ordinal);
            if (templateDirty)
                GUILayout.Label(I18n.T("advanced.template_has_unsaved_changes_preview_uses_current"));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("advanced.save_template")))
            {
                string template = _resultsTemplateText;
                RunUiAction(() => ProfileRuntimeService.UpdateResultsTemplate(template), I18n.T("advanced.results_template_saved"), I18n.T("advanced.failed_save_results_template"), true);
            }
            if (templateDirty && GUILayout.Button(I18n.T("common.discard_changes")))
            {
                _resultsTemplateText = _resultsTemplateBaseline ?? string.Empty;
                _status = I18n.T("advanced.template_changes_discarded");
            }
            if (GUILayout.Button(I18n.T("advanced.copy_preview")))
            {
                try
                {
                    ResultTemplateEngine.ValidateTemplate(_resultsTemplateText ?? string.Empty);
                    GUIUtility.systemCopyBuffer = StatisticsRuntimeService.RenderResultsTemplate();
                    _status = I18n.T("advanced.preview_copied");
                }
                catch (Exception ex)
                {
                    _status = I18n.T("advanced.template_error") + I18n.Error(ex.Message);
                }
            }
            GUILayout.EndHorizontal();

            Section(I18n.T("advanced.vanilla_comparison"));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.ReviewModeEnabled, I18n.T("advanced.keep_vanilla_judgement_visible"), RuntimeSettingsController.SetReviewModeEnabled);
            GUILayout.BeginHorizontal();
            GUILayout.Label(I18n.T("advanced.hold_key"), GUILayout.Width(72f));
            _reviewHoldKeyText = GUILayout.TextField(_reviewHoldKeyText ?? string.Empty, GUILayout.Width(100f));
            if (GUILayout.Button(I18n.T("advanced.save_hold_key"), GUILayout.Width(82f)))
                ApplyReviewKey(true);
            GUILayout.Label(I18n.T("advanced.toggle_key"), GUILayout.Width(86f));
            _reviewToggleKeyText = GUILayout.TextField(_reviewToggleKeyText ?? string.Empty, GUILayout.Width(100f));
            if (GUILayout.Button(I18n.T("advanced.save_toggle_key"), GUILayout.Width(82f)))
                ApplyReviewKey(false);
            GUILayout.EndHorizontal();
            bool reviewKeysDirty = !string.Equals(_reviewHoldKeyText ?? string.Empty, LocalPreferencesService.ReviewHoldKeyName, StringComparison.Ordinal) ||
                !string.Equals(_reviewToggleKeyText ?? string.Empty, LocalPreferencesService.ReviewToggleKeyName, StringComparison.Ordinal);
            if (reviewKeysDirty)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("advanced.key_bindings_have_unsaved_changes"));
                if (GUILayout.Button(I18n.T("common.discard_changes"), GUILayout.Width(110f)))
                {
                    _reviewHoldKeyText = LocalPreferencesService.ReviewHoldKeyName;
                    _reviewToggleKeyText = LocalPreferencesService.ReviewToggleKeyName;
                    _status = I18n.T("advanced.key_binding_changes_discarded");
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.Label(I18n.T("advanced.use_unity_keycode_names_such_f8_f9") + LocalPreferencesPolicy.DefaultReviewHoldKey + I18n.T("advanced.hold") +
                LocalPreferencesPolicy.DefaultReviewToggleKey + I18n.T("advanced.toggle"));

            Section(I18n.T("advanced.auto_play"));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.AutoProtectionAndCorrectionEnabled,
                I18n.T("advanced.auto_protection_and_correction"),
                RuntimeSettingsController.SetAutoProtectionAndCorrectionEnabled);
            GUILayout.Label(I18n.T("advanced.auto_protection_and_correction_help"));

            if (RuntimeSettingsController.MeterEnabled)
            {
                Section(I18n.T("advanced.timing_meter_center_marker"));
                float markerWidth = DrawFloatSliderValue(I18n.T("advanced.width"), RuntimeSettingsController.CenterMarkerWidth, LocalPreferencesPolicy.CenterMarkerWidthMinimum, LocalPreferencesPolicy.CenterMarkerWidthMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture));
                SetMeterFloat(ref preferencesChanged, RuntimeSettingsController.CenterMarkerWidth, markerWidth, RuntimeSettingsController.SetCenterMarkerWidth);
                float markerLength = DrawFloatSliderValue(I18n.T("advanced.length"), RuntimeSettingsController.CenterMarkerLength, LocalPreferencesPolicy.CenterMarkerLengthMinimum, LocalPreferencesPolicy.CenterMarkerLengthMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture));
                SetMeterFloat(ref preferencesChanged, RuntimeSettingsController.CenterMarkerLength, markerLength, RuntimeSettingsController.SetCenterMarkerLength);
                float markerRadius = DrawFloatSliderValue(I18n.T("advanced.corner_radius"), RuntimeSettingsController.CenterMarkerRadius, LocalPreferencesPolicy.CenterMarkerRadiusMinimum, LocalPreferencesPolicy.CenterMarkerRadiusMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture));
                SetMeterFloat(ref preferencesChanged, RuntimeSettingsController.CenterMarkerRadius, markerRadius, RuntimeSettingsController.SetCenterMarkerRadius);
                float markerAlpha = DrawFloatSliderValue(I18n.T("common.opacity"), RuntimeSettingsController.CenterMarkerAlpha, 0.10f, 1f, value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                SetMeterFloat(ref preferencesChanged, RuntimeSettingsController.CenterMarkerAlpha, markerAlpha, RuntimeSettingsController.SetCenterMarkerAlpha);
            }

            Section(I18n.T("advanced.internal_ids_advanced_syntax"));
            if (GUILayout.Button(_showSyntaxReference ? I18n.T("advanced.hide_help") : I18n.T("advanced.show_help"), GUILayout.Width(100f)))
                _showSyntaxReference = !_showSyntaxReference;
            if (_showSyntaxReference)
            {
                GUILayout.Label(I18n.T("advanced.names_people_profile_id_rule_id_provide"));
                GUILayout.Label(I18n.T("advanced.built_profile_ids_builtin_121_zh_v3"));
                GUILayout.Label(I18n.T("advanced.color_types_solid_single_color_gradient_gradient"));
                GUILayout.Label(I18n.T("advanced.colorspec_rrggbb_aa_gradient_unit_min_max"));
            }
        }

        private static void ApplyReviewKey(bool hold)
        {
            try
            {
                if (hold)
                {
                    LocalPreferencesService.SetReviewHoldKey(_reviewHoldKeyText);
                }
                else
                {
                    LocalPreferencesService.SetReviewToggleKey(_reviewToggleKeyText);
                }

                _reviewHoldKeyText = LocalPreferencesService.ReviewHoldKeyName;
                _reviewToggleKeyText = LocalPreferencesService.ReviewToggleKeyName;
                _status = I18n.T("advanced.vanilla_comparison_keys_saved_hold") + _reviewHoldKeyText + I18n.T("advanced.toggle_2") + _reviewToggleKeyText + "。";
            }
            catch (ArgumentException ex)
            {
                _status = I18n.T("common.unknown_key_name") + I18n.Error(ex.Message);
            }
            catch (Exception ex)
            {
                if (hold)
                    _reviewHoldKeyText = LocalPreferencesService.ReviewHoldKeyName;
                else
                    _reviewToggleKeyText = LocalPreferencesService.ReviewToggleKeyName;
                _status = I18n.T("advanced.could_not_save_key_binding_existing_settings") + I18n.Error(ex.Message);
            }
        }
    }
}
