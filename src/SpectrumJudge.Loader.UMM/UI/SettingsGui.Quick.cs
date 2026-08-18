using System;
using SpectrumJudge.Api;
using SpectrumJudge.Core;
using UnityEngine;
using UnityModManagerNet;

namespace SpectrumJudge
{
    internal static partial class SettingsGui
    {
        private static void DrawQuickPage(ref bool preferencesChanged)
        {
            DrawLanguageSelector(ref preferencesChanged);

            Section(I18n.T("quick.start_here"));
            GUILayout.Label(I18n.T("quick.rules_decide_which_bucket_timing_offset_belongs"));
            GUILayout.Label(I18n.T("quick.preset_replace_help"));

            Section(I18n.T("quick.choose_preset"));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("quick.n_121_chinese")))
                UseBuiltinPreset(Builtin121Preset.ProfileId);
            if (GUILayout.Button(I18n.T("quick.vanilla_like")))
                UseBuiltinPreset(BuiltinPresetCatalog.OriginalApproxId);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(I18n.T("quick.continuous_spectrum")))
                UseBuiltinPreset(BuiltinPresetCatalog.ContinuousSpectrumId);
            if (GUILayout.Button(I18n.T("common.animated_rainbow")))
                UseBuiltinPreset(BuiltinPresetCatalog.RainbowId);
            GUILayout.EndHorizontal();
            GUILayout.Label(I18n.T("quick.n_121_chinese_finest_grained_vanilla_like_feels"));

            Section(I18n.T("quick.common_toggles"));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.DisplayEnabled, I18n.T("quick.custom_judgement"),
                RuntimeSettingsController.SetDisplayEnabled);
            SetToggle(ref preferencesChanged, RuntimeSettingsController.MeterEnabled, I18n.T("common.timing_meter"),
                value => RuntimeSettingsController.SetMeterEnabled(value));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.StatisticsHudEnabled, "Counter Overlay", RuntimeSettingsController.SetStatisticsHudEnabled);
            SetToggle(ref preferencesChanged, RuntimeSettingsController.ResultsEnabled, I18n.T("quick.results_judgement_stats"), RuntimeSettingsController.SetResultsEnabled);

            if (ProfileRuntimeService.HasRecoverySnapshot)
            {
                Section(I18n.T("quick.recovery"));
                if (GUILayout.Button(I18n.T("quick.restore_previous_recovery_point"), GUILayout.Width(170f)))
                {
                    RunUiAction(() => ProfileRuntimeService.RestoreLatestRecovery(),
                        () => ProfileRuntimeService.LastStatus + "。", I18n.T("quick.recovery_failed"), true);
                }
            }
        }

        private static void DrawLanguageSelector(ref bool preferencesChanged)
        {
            Section(I18n.T("quick.interface_language"));
            string[] labels = { I18n.T("common.language_chinese"), I18n.T("quick.english"), I18n.T("common.language_korean") };
            int selected = (int)I18n.Language;
            int next = GUILayout.SelectionGrid(selected, labels, 3);
            if (next != selected && next >= 0 && next <= 2)
            {
                UiLanguage language = (UiLanguage)next;
                LocalPreferencesService.SetUiLanguage(language);
                preferencesChanged = true;
                NumericFieldTexts.Clear();
                _status = I18n.T("quick.interface_language_changed");
                if (I18n.IsAiTranslated)
                    _status += " " + I18n.TranslationWarning;
            }

            GUILayout.Label(I18n.TranslationWarning);
        }

        private static void UseBuiltinPreset(string presetId)
        {
            DeferUiAction(() =>
            {
                if (!TryCommitRuleDraft(I18n.T("quick.save_before_switching_preset")))
                    return;

                try
                {
                    ProfileRuntimeService.UseBuiltinPreset(presetId);
                    RefreshEditorFields();
                    _status = ProfileRuntimeService.LastStatus + I18n.T("common.something_looks_wrong_use_recovery_point_created");
                }
                catch (Exception ex)
                {
                    _status = I18n.T("quick.could_not_switch_preset") + I18n.Error(ex.Message);
                }
            });
        }
    }
}
