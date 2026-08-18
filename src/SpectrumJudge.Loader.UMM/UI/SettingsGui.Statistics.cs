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
        private static readonly string[] HorizontalAnchors = { "statistics.left", "statistics.center", "statistics.right" };
        private static readonly string[] NativeResultModes = { "statistics.auto", "common.keep_vanilla", "statistics.replace_vanilla_judgement_stats", "statistics.spectrumjudge_only" };
        private static bool _showStatisticsAdvanced;
        private static string _statisticsFontNameText = string.Empty;
        private static string _resultsFontNameText = string.Empty;
        private static void DrawStatisticsPage(ref bool preferencesChanged)
        {
            Section(I18n.T("statistics.checkpoint_respawn"));
            SetToggle(ref preferencesChanged,
                RuntimeSettingsController.PreserveJudgementsOnCheckpointRespawn,
                I18n.T("statistics.keep_judgements_after_checkpoint_respawn"),
                RuntimeSettingsController.SetPreserveJudgementsOnCheckpointRespawn);
            GUILayout.Label(I18n.T("statistics.keep_judgements_after_checkpoint_respawn_help"));

            Section("Counter Overlay");
            SetToggle(ref preferencesChanged, RuntimeSettingsController.StatisticsHudEnabled, I18n.T("statistics.show_counter_overlay"), RuntimeSettingsController.SetStatisticsHudEnabled);
            if (RuntimeSettingsController.StatisticsHudEnabled)
            {
                SetToggle(ref preferencesChanged, RuntimeSettingsController.StatisticsHudShowZeroCounts, I18n.T("statistics.show_zero_count_judgements"), RuntimeSettingsController.SetStatisticsHudShowZeroCounts);

                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("statistics.font"), GUILayout.Width(72f));
                _statisticsFontNameText = GUILayout.TextField(_statisticsFontNameText ?? string.Empty, GUILayout.MinWidth(180f));
                if (GUILayout.Button(I18n.T("statistics.save_font"), GUILayout.Width(92f)))
                {
                    RuntimeSettingsController.SetStatisticsHudFontName(_statisticsFontNameText);
                    _status = string.IsNullOrWhiteSpace(_statisticsFontNameText) ? I18n.T("statistics.counter_overlay_now_uses_game_font")
                        : I18n.T("statistics.font_saved_game_cannot_find_game_font");
                    preferencesChanged = true;
                }
                if (!string.IsNullOrWhiteSpace(RuntimeSettingsController.StatisticsHudFontName) &&
                    GUILayout.Button(I18n.T("statistics.use_game_font"), GUILayout.Width(72f)))
                {
                    _statisticsFontNameText = string.Empty;
                    RuntimeSettingsController.SetStatisticsHudFontName(string.Empty);
                    _status = I18n.T("statistics.counter_overlay_restored_game_font");
                    preferencesChanged = true;
                }
                GUILayout.EndHorizontal();
                GUILayout.Label(I18n.T("statistics.enter_system_font_name_cannot_found_game"));

                int fontSize = DrawIntSliderValue(I18n.T("statistics.font_size"), RuntimeSettingsController.StatisticsHudFontSize, LocalPreferencesPolicy.StatisticsHudFontSizeMinimum, LocalPreferencesPolicy.StatisticsHudFontSizeMaximum, value => value.ToString(CultureInfo.InvariantCulture));
                SetInt(ref preferencesChanged, RuntimeSettingsController.StatisticsHudFontSize, fontSize, RuntimeSettingsController.SetStatisticsHudFontSize);

                int anchor = DrawChoiceGrid((int)RuntimeSettingsController.StatisticsHudHorizontalAnchor, HorizontalAnchors, 3);
                if (anchor != (int)RuntimeSettingsController.StatisticsHudHorizontalAnchor)
                {
                    RuntimeSettingsController.SetStatisticsHudHorizontalAnchor((StatisticsHudHorizontalAnchor)anchor);
                    preferencesChanged = true;
                }

                float wrapWidthPercent = DrawFloatSliderValue(I18n.T("statistics.wrap_width"), RuntimeSettingsController.StatisticsHudMaxWidthRatio * 100f, 10f,
                    100f, 5f, 100f, value => Math.Round(value).ToString("0", CultureInfo.InvariantCulture) + I18n.T("statistics.screen_width"));
                float wrapWidth = wrapWidthPercent / 100f;
                SetFloat(ref preferencesChanged, RuntimeSettingsController.StatisticsHudMaxWidthRatio, wrapWidth,
                    RuntimeSettingsController.SetStatisticsHudMaxWidthRatio);
                int wrapPixels = Math.Max(80, (int)Math.Round(Math.Max(1, Screen.width) *
                        RuntimeSettingsController.StatisticsHudMaxWidthRatio));
                GUILayout.Label(I18n.T("statistics.about") +
                    wrapPixels.ToString(CultureInfo.InvariantCulture) + I18n.T("statistics.px_smaller_values_wrap_earlier_larger_values") +
                    (RuntimeSettingsController.StatisticsHudAutoFit ? I18n.T("statistics.auto_fit_font_size_reduced_needed_stay")
                        : I18n.T("statistics.auto_fit_off_text_wraps_here_but")));

                float itemSpacing = DrawFloatSliderValue(I18n.T("statistics.item_spacing"),
                    RuntimeSettingsController.StatisticsHudSpacing, LocalPreferencesPolicy.StatisticsHudSpacingMinimum,
                    LocalPreferencesPolicy.StatisticsHudSpacingMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture) + " px");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.StatisticsHudSpacing, itemSpacing,
                    RuntimeSettingsController.SetStatisticsHudSpacing);

                float offsetX = DrawDynamicFloatSlider(I18n.T("statistics.horizontal_offset"), RuntimeSettingsController.StatisticsHudOffsetX, -Math.Max(600f, Screen.width), Math.Max(600f, Screen.width), value => value.ToString("0", CultureInfo.InvariantCulture) + " px");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.StatisticsHudOffsetX, offsetX, RuntimeSettingsController.SetStatisticsHudOffsetX);
                float offsetY = DrawDynamicFloatSlider(I18n.T("statistics.distance_top"), RuntimeSettingsController.StatisticsHudOffsetY, 0f, Math.Max(600f, Screen.height), value => value.ToString("0", CultureInfo.InvariantCulture) + " px");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.StatisticsHudOffsetY, offsetY, RuntimeSettingsController.SetStatisticsHudOffsetY);

                if (GUILayout.Button(I18n.T("statistics.reset_overlay_layout"), GUILayout.Width(190f)))
                {
                    RuntimeSettingsController.ResetStatisticsHudLayout();
                    NumericFieldTexts.Clear();
                    _status = I18n.T("statistics.overlay_layout_reset");
                    preferencesChanged = true;
                }
            }

            Section(I18n.T("statistics.results_statistics"));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.ResultsEnabled, I18n.T("statistics.show_spectrumjudge_judgements"), RuntimeSettingsController.SetResultsEnabled);
            if (RuntimeSettingsController.ResultsEnabled)
            {
                SetToggle(ref preferencesChanged, RuntimeSettingsController.ResultsShowZeroRules, I18n.T("statistics.show_zero_count_judgements_example_all_121"), RuntimeSettingsController.SetResultsShowZeroRules);

                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("statistics.font"), GUILayout.Width(72f));
                _resultsFontNameText = GUILayout.TextField(_resultsFontNameText ?? string.Empty, GUILayout.MinWidth(180f));
                if (GUILayout.Button(I18n.T("statistics.save_font"), GUILayout.Width(92f)))
                {
                    RuntimeSettingsController.SetResultsFontName(_resultsFontNameText);
                    _status = string.IsNullOrWhiteSpace(_resultsFontNameText) ? I18n.T("statistics.results_statistics_now_use_game_font")
                        : I18n.T("statistics.font_saved_game_cannot_find_game_font");
                    preferencesChanged = true;
                }
                if (!string.IsNullOrWhiteSpace(RuntimeSettingsController.ResultsFontName) &&
                    GUILayout.Button(I18n.T("statistics.use_game_font"), GUILayout.Width(72f)))
                {
                    _resultsFontNameText = string.Empty;
                    RuntimeSettingsController.SetResultsFontName(string.Empty);
                    _status = I18n.T("statistics.results_statistics_restored_game_font");
                    preferencesChanged = true;
                }
                GUILayout.EndHorizontal();

                int nativeMode = DrawChoiceGrid((int)RuntimeSettingsController.ResultsNativeMode, NativeResultModes, 2);
                if (nativeMode != (int)RuntimeSettingsController.ResultsNativeMode)
                {
                    RuntimeSettingsController.SetResultsNativeMode((DetailedResultsNativeMode)nativeMode);
                    preferencesChanged = true;
                }
                if (RuntimeSettingsController.ResultsNativeMode == DetailedResultsNativeMode.Auto)
                {
                    GUILayout.Label(I18n.T("statistics.auto_removes_only_vanilla_judgement_stats_fully"));
                    GUILayout.Label(RuntimeSettingsController.BuildResultsAutoCoverageSummary());
                }
                else if (RuntimeSettingsController.ResultsNativeMode == DetailedResultsNativeMode.PreserveAll)
                {
                    GUILayout.Label(I18n.T("statistics.keep_all_vanilla_statistics_add_spectrumjudge_judgements"));
                }
                else if (RuntimeSettingsController.ResultsNativeMode == DetailedResultsNativeMode.ReplaceTiming)
                {
                    GUILayout.Label(I18n.T("statistics.replace_vanilla_early_perfect_late_similar_timing"));
                }
                else
                {
                    GUILayout.Label(I18n.T("statistics.remove_vanilla_results_content_show_only_spectrumjudge"));
                }

                float scale = DrawFloatSliderValue(I18n.T("statistics.statistics_text_scale"), RuntimeSettingsController.ResultsTextScale, 0.10f, 3.00f, value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.ResultsTextScale, scale, RuntimeSettingsController.SetResultsTextScale);
                float lineSpacing = DrawFloatSliderValue(I18n.T("statistics.line_spacing"), RuntimeSettingsController.ResultsLineSpacing, LocalPreferencesPolicy.ResultsLineSpacingMinimum, LocalPreferencesPolicy.ResultsLineSpacingMaximum, value => value.ToString("0.00", CultureInfo.InvariantCulture) + "x");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.ResultsLineSpacing, lineSpacing, RuntimeSettingsController.SetResultsLineSpacing);
                float resultX = DrawDynamicFloatSlider(I18n.T("statistics.horizontal_offset"), RuntimeSettingsController.ResultsOffsetX, -800f, 800f, value => value.ToString("0", CultureInfo.InvariantCulture) + " px");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.ResultsOffsetX, resultX, RuntimeSettingsController.SetResultsOffsetX);
                float resultY = DrawDynamicFloatSlider(I18n.T("statistics.vertical_offset"), RuntimeSettingsController.ResultsOffsetY, -800f, 800f, value => value.ToString("0", CultureInfo.InvariantCulture) + " px");
                SetFloat(ref preferencesChanged, RuntimeSettingsController.ResultsOffsetY, resultY, RuntimeSettingsController.SetResultsOffsetY);
                SetToggle(ref preferencesChanged, RuntimeSettingsController.ResultsAutoFit, I18n.T("statistics.auto_shrink_content_large"), RuntimeSettingsController.SetResultsAutoFit);
                SetToggle(ref preferencesChanged, RuntimeSettingsController.ResultsAutoPosition, I18n.T("statistics.grow_upward_too_tall_avoid_screen_bottom"), RuntimeSettingsController.SetResultsAutoPosition);
                if (GUILayout.Button(I18n.T("statistics.reset_results_layout"), GUILayout.Width(150f)))
                {
                    RuntimeSettingsController.ResetResultsLayout();
                    NumericFieldTexts.Clear();
                    _status = I18n.T("statistics.results_layout_reset");
                    preferencesChanged = true;
                }
            }

            bool hasStatisticsAdvanced = RuntimeSettingsController.StatisticsHudEnabled || RuntimeSettingsController.ResultsEnabled;
            if (!hasStatisticsAdvanced)
            {
                _showStatisticsAdvanced = false;
            }
            else
            {
                GUILayout.Space(6f);
                if (GUILayout.Button(_showStatisticsAdvanced ? I18n.T("common.hide_advanced_settings") : I18n.T("common.advanced_settings"), GUILayout.Width(160f)))
                    _showStatisticsAdvanced = !_showStatisticsAdvanced;
                if (_showStatisticsAdvanced)
                {
                    if (RuntimeSettingsController.StatisticsHudEnabled)
                    {
                        Section(I18n.T("statistics.overlay_advanced_settings"));
                        bool shadowEnabled = GUILayout.Toggle(RuntimeSettingsController.OverlayShadowEnabled, I18n.T("statistics.text_shadow"));
                        if (shadowEnabled != RuntimeSettingsController.OverlayShadowEnabled)
                        {
                            RuntimeSettingsController.SetOverlayShadowEnabled(shadowEnabled);
                            preferencesChanged = true;
                        }
                        if (RuntimeSettingsController.OverlayShadowEnabled)
                        {
                            float shadowAlpha = DrawFloatSliderValue(I18n.T("statistics.shadow_opacity"), RuntimeSettingsController.OverlayShadowAlpha, LocalPreferencesPolicy.UnitIntervalMinimum, LocalPreferencesPolicy.UnitIntervalMaximum, value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                            if (Math.Abs(shadowAlpha - RuntimeSettingsController.OverlayShadowAlpha) > 0.0001f)
                            {
                                RuntimeSettingsController.SetOverlayShadowAlpha(shadowAlpha);
                                preferencesChanged = true;
                            }

                            float shadowX = DrawFloatSliderValue(I18n.T("statistics.shadow_x"), RuntimeSettingsController.OverlayShadowOffsetX, LocalPreferencesPolicy.OverlayShadowOffsetMinimum, LocalPreferencesPolicy.OverlayShadowOffsetMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture) + " px");
                            if (Math.Abs(shadowX - RuntimeSettingsController.OverlayShadowOffsetX) > 0.0001f)
                            {
                                RuntimeSettingsController.SetOverlayShadowOffsetX(shadowX);
                                preferencesChanged = true;
                            }

                            float shadowY = DrawFloatSliderValue(I18n.T("statistics.shadow_y"), RuntimeSettingsController.OverlayShadowOffsetY, LocalPreferencesPolicy.OverlayShadowOffsetMinimum, LocalPreferencesPolicy.OverlayShadowOffsetMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture) + " px");
                            if (Math.Abs(shadowY - RuntimeSettingsController.OverlayShadowOffsetY) > 0.0001f)
                            {
                                RuntimeSettingsController.SetOverlayShadowOffsetY(shadowY);
                                preferencesChanged = true;
                            }
                        }

                        int layerOffset = DrawIntSliderValue(I18n.T("statistics.layer_offset"), RuntimeSettingsController.StatisticsHudLayerOffset, -2,
                            6, value => value >= 0 ? "+" + value.ToString(CultureInfo.InvariantCulture) : value.ToString(CultureInfo.InvariantCulture));
                        SetInt(ref preferencesChanged, RuntimeSettingsController.StatisticsHudLayerOffset, layerOffset, RuntimeSettingsController.SetStatisticsHudLayerOffset);
                        GUILayout.Label(I18n.T("statistics.n_0_same_layer_vanilla_timing_meter_default"));
                        SetToggle(ref preferencesChanged, RuntimeSettingsController.StatisticsHudAutoFit, I18n.T("statistics.auto_shrink_there_too_many_rows"), RuntimeSettingsController.SetStatisticsHudAutoFit);
                        int minimumFont = DrawIntSliderValue(I18n.T("statistics.minimum_font_size"), RuntimeSettingsController.StatisticsHudMinimumFontSize, LocalPreferencesPolicy.StatisticsHudMinimumFontSizeMinimum, Math.Max(LocalPreferencesPolicy.StatisticsHudMinimumFontSizeMinimum, RuntimeSettingsController.StatisticsHudFontSize), value => value.ToString(CultureInfo.InvariantCulture));
                        SetInt(ref preferencesChanged, RuntimeSettingsController.StatisticsHudMinimumFontSize, minimumFont, RuntimeSettingsController.SetStatisticsHudMinimumFontSize);
                        int maxRows = DrawIntSliderValue(I18n.T("statistics.maximum_rows"), RuntimeSettingsController.StatisticsHudMaximumRows, LocalPreferencesPolicy.StatisticsHudMaximumRowsMinimum, LocalPreferencesPolicy.StatisticsHudMaximumRowsMaximum, value => value.ToString(CultureInfo.InvariantCulture));
                        SetInt(ref preferencesChanged, RuntimeSettingsController.StatisticsHudMaximumRows, maxRows, RuntimeSettingsController.SetStatisticsHudMaximumRows);
                        float rowSpacing = DrawFloatSliderValue(I18n.T("statistics.row_spacing"), RuntimeSettingsController.StatisticsHudRowSpacing, LocalPreferencesPolicy.StatisticsHudRowSpacingMinimum, LocalPreferencesPolicy.StatisticsHudRowSpacingMaximum, value => value.ToString("0.0", CultureInfo.InvariantCulture));
                        SetFloat(ref preferencesChanged, RuntimeSettingsController.StatisticsHudRowSpacing, rowSpacing, RuntimeSettingsController.SetStatisticsHudRowSpacing);
                        float alpha = DrawFloatSliderValue(I18n.T("common.opacity"), RuntimeSettingsController.StatisticsHudAlpha, 0.10f, 1f, value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                        SetFloat(ref preferencesChanged, RuntimeSettingsController.StatisticsHudAlpha, alpha, RuntimeSettingsController.SetStatisticsHudAlpha);
                        SetToggle(ref preferencesChanged, RuntimeSettingsController.StatisticsHudShowPlayerLabels, I18n.T("statistics.show_p1_p2_multiplayer"), RuntimeSettingsController.SetStatisticsHudShowPlayerLabels);
                    }

                    if (RuntimeSettingsController.ResultsEnabled)
                    {
                        Section(I18n.T("statistics.results_advanced_settings"));
                        int perLine = DrawIntSliderValue(I18n.T("statistics.judgement_items_per_row"), RuntimeSettingsController.ResultsItemsPerLine, LocalPreferencesPolicy.ResultsItemsPerLineMinimum, LocalPreferencesPolicy.ResultsItemsPerLineMaximum, value => value == 0 ? I18n.T("common.auto") : value.ToString(CultureInfo.InvariantCulture));
                        SetInt(ref preferencesChanged, RuntimeSettingsController.ResultsItemsPerLine, perLine, RuntimeSettingsController.SetResultsItemsPerLine);
                        float minScale = DrawFloatSliderValue(I18n.T("statistics.minimum_scale_auto_shrink"), RuntimeSettingsController.ResultsMinimumTextScale, LocalPreferencesPolicy.ResultsTextScaleMinimum, Math.Max(LocalPreferencesPolicy.ResultsTextScaleMinimum, RuntimeSettingsController.ResultsTextScale), value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                        SetFloat(ref preferencesChanged, RuntimeSettingsController.ResultsMinimumTextScale, minScale, RuntimeSettingsController.SetResultsMinimumTextScale);
                        int lines = DrawIntSliderValue(I18n.T("statistics.maximum_visible_rows"), RuntimeSettingsController.ResultsMaximumCustomLines, LocalPreferencesPolicy.ResultsMaximumRowsMinimum, LocalPreferencesPolicy.ResultsMaximumRowsMaximum, value => value.ToString(CultureInfo.InvariantCulture));
                        SetInt(ref preferencesChanged, RuntimeSettingsController.ResultsMaximumCustomLines, lines, RuntimeSettingsController.SetResultsMaximumCustomLines);
                        float margin = DrawFloatSliderValue(I18n.T("statistics.bottom_safe_margin"), RuntimeSettingsController.ResultsBottomSafeMargin, LocalPreferencesPolicy.ResultsBottomSafeMarginMinimum, LocalPreferencesPolicy.ResultsBottomSafeMarginMaximum, value => value.ToString("0", CultureInfo.InvariantCulture) + " px");
                        SetFloat(ref preferencesChanged, RuntimeSettingsController.ResultsBottomSafeMargin, margin, RuntimeSettingsController.SetResultsBottomSafeMargin);
                    }
                }
            }
        }
    }
}
