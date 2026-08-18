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
        private static readonly string[] DisplayStrategies = { "display.standard", "display.write_slightly_later", "display.delayed_write", "display.persistent_rewrite" };
        private static readonly string[] MeterShapes = { "common.auto", "display.straight", "display.curved" };
        private static readonly string[] CurvedAaModes = { "display.off", "2x", "4x" };
        private static bool _showDisplayAdvanced;
        private static string _meterEdgeCapsColorText;
        private static void DrawDisplayPage(ref bool preferencesChanged)
        {
            Section(I18n.T("display.judgement_text"));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.DisplayEnabled, I18n.T("common.custom_judgement_text"),
                RuntimeSettingsController.SetDisplayEnabled);
            if (RuntimeSettingsController.DisplayEnabled)
            {
                SetToggle(ref preferencesChanged, RuntimeSettingsController.WriteText, I18n.T("display.change_judgement_text"),
                    RuntimeSettingsController.SetWriteText);
                SetToggle(ref preferencesChanged, RuntimeSettingsController.WriteColor, I18n.T("display.change_judgement_color"),
                    RuntimeSettingsController.SetWriteColor);
            }

            Section(I18n.T("common.timing_meter"));
            SetToggle(ref preferencesChanged, RuntimeSettingsController.MeterEnabled, I18n.T("display.enable_timing_meter"),
                value => RuntimeSettingsController.SetMeterEnabled(value));
            if (RuntimeSettingsController.MeterEnabled)
            {
                GUILayout.Label(I18n.T("display.shape"));
                int shape = DrawChoiceGrid((int)RuntimeSettingsController.MeterShape, MeterShapes, 3);
                if (shape != (int)RuntimeSettingsController.MeterShape)
                {
                    RuntimeSettingsController.SetMeterShape((MeterShapeMode)shape);
                    preferencesChanged = true;
                }

                if (VisualColorRuntime.HasAnimatedSpecs)
                {
                    GUILayout.Label(I18n.T("display.animated_color_refresh_rate"));
                    int quality = DrawChoiceGrid((int)RuntimeSettingsController.MeterAnimationQuality, BuildMeterQualityLabels(), 3);
                    if (quality != (int)RuntimeSettingsController.MeterAnimationQuality)
                    {
                        RuntimeSettingsController.SetMeterAnimationQuality((MeterAnimationQuality)quality);
                        preferencesChanged = true;
                    }
                }

                if (RuntimeSettingsController.MeterShape != MeterShapeMode.Straight)
                {
                    GUILayout.Label(I18n.T("display.curve_antialiasing"));
                    int aa = CurvedAaIndex(RuntimeSettingsController.CurvedAntialiasing);
                    int nextAa = DrawChoiceGrid(aa, CurvedAaModes, 3);
                    if (nextAa != aa)
                    {
                        RuntimeSettingsController.SetCurvedAntialiasing(CurvedAaValue(nextAa));
                        preferencesChanged = true;
                    }
                }

                SetToggle(ref preferencesChanged, RuntimeSettingsController.MeterEdgeCapsEnabled,
                    I18n.T("display.show_meter_edge_caps"), RuntimeSettingsController.SetMeterEdgeCapsEnabled);
                if (RuntimeSettingsController.MeterEdgeCapsEnabled)
                {
                    if (_meterEdgeCapsColorText == null)
                        _meterEdgeCapsColorText = RuntimeSettingsController.MeterEdgeCapsFallbackColor;

                    GUILayout.BeginHorizontal();
                    GUILayout.Label(I18n.T("display.meter_edge_caps_color"), GUILayout.Width(130f));
                    string edited = GUILayout.TextField(_meterEdgeCapsColorText ?? string.Empty);
                    GUILayout.EndHorizontal();

                    if (!string.Equals(edited, _meterEdgeCapsColorText, StringComparison.Ordinal))
                    {
                        _meterEdgeCapsColorText = edited;
                        if (LooksLikeHex(edited))
                        {
                            string normalized = LocalPreferencesPolicy.NormalizeMeterEdgeCapsColor(edited);
                            if (!string.Equals(normalized, RuntimeSettingsController.MeterEdgeCapsFallbackColor,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                RuntimeSettingsController.SetMeterEdgeCapsFallbackColor(normalized);
                                preferencesChanged = true;
                            }
                        }
                    }

                    if (!LooksLikeHex(_meterEdgeCapsColorText))
                        GUILayout.Label(I18n.T("display.meter_edge_caps_invalid_color"));
                    GUILayout.Label(I18n.T("display.parts_timing_meter_beyond_vanilla_valid_range"));
                }
            }

            if (!RuntimeSettingsController.DisplayEnabled)
            {
                _showDisplayAdvanced = false;
            }
            else
            {
                GUILayout.Space(6f);
                if (GUILayout.Button(_showDisplayAdvanced ? I18n.T("common.hide_advanced_settings") : I18n.T("common.advanced_settings"), GUILayout.Width(160f)))
                    _showDisplayAdvanced = !_showDisplayAdvanced;
                if (_showDisplayAdvanced)
                {
                    GUILayout.Label(I18n.T("display.rewrite_anomaly_help"));
                    GUILayout.Label(I18n.T("display.write_strategy"));
                    int strategy = DrawChoiceGrid((int)RuntimeSettingsController.DisplayStrategy, DisplayStrategies, 2);
                    if (strategy != (int)RuntimeSettingsController.DisplayStrategy)
                    {
                        RuntimeSettingsController.SetDisplayStrategy((DisplayWriteStrategy)strategy);
                        preferencesChanged = true;
                    }
                    GUILayout.Label(BuildDisplayStrategyDescription(RuntimeSettingsController.DisplayStrategy, RuntimeSettingsController.DisplayReadDelayFrames));
                    int delay = DrawIntSliderValue(I18n.T("display.extra_delay"), RuntimeSettingsController.DisplayReadDelayFrames, LocalPreferencesPolicy.ReadDelayFramesMinimum, LocalPreferencesPolicy.ReadDelayFramesMaximum, value => value.ToString(CultureInfo.InvariantCulture) + I18n.T("display.frames"));
                    SetInt(ref preferencesChanged, RuntimeSettingsController.DisplayReadDelayFrames, delay, RuntimeSettingsController.SetDisplayReadDelayFrames);
                    GUILayout.Label(I18n.T("display.extra_write_frames_help"));
                }
            }
        }

        private static string[] BuildMeterQualityLabels()
        {
            return new[]
            {
                BuildMeterQualityLabel("display.performance", MeterAnimationQuality.Performance),
                BuildMeterQualityLabel("display.balanced", MeterAnimationQuality.Balanced),
                BuildMeterQualityLabel("display.smooth", MeterAnimationQuality.HighQuality)
            };
        }

        private static string BuildMeterQualityLabel(string label, MeterAnimationQuality quality)
        {
            return I18n.T(label) + " (" + MeterAnimationQualityPolicy.GetRefreshRateHz(quality).ToString(CultureInfo.InvariantCulture) + " Hz）";
        }

        private static string BuildDisplayStrategyDescription(DisplayWriteStrategy strategy, int additionalDelayFrames)
        {
            int writeCount = DisplayWriteStrategyPolicy.GetWriteCount(strategy);
            int firstOffset = DisplayWriteStrategyPolicy.GetEffectiveFrameOffset(strategy, 0, additionalDelayFrames);
            string start = firstOffset == 0 ? I18n.T("display.current_frame") : firstOffset == 1 ? I18n.T("display.next_frame")
                    : firstOffset.ToString(CultureInfo.InvariantCulture) + I18n.T("display.frames_later");
            string schedule = start + I18n.T("display.start_total_writes") + writeCount.ToString(CultureInfo.InvariantCulture) + I18n.T("display.times");

            switch (strategy)
            {
                case DisplayWriteStrategy.SlightlyLate:
                    return I18n.T("display.write_slightly_later_2") + schedule + I18n.T("display.avoid_same_frame_overwrites");
                case DisplayWriteStrategy.Delayed: return I18n.T("display.delayed_write_2") + schedule + I18n.T("display.overwrites_happen_later");
                case DisplayWriteStrategy.Persistent:
                    return I18n.T("display.persistent_rewrite_2") + schedule + I18n.T("display.better_against_repeated_overwrites_higher_cost");
                default: return I18n.T("display.standard_2") + schedule + I18n.T("display.lowest_cost");
            }
        }
    }
}
