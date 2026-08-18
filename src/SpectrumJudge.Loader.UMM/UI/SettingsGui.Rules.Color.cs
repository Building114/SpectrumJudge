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
        private static readonly string[] ColorModes = { "rules.solid", "rules.gradient", "rules.fixed_spectrum", "common.animated_rainbow", "rules.advanced_expression" };
        private static readonly string[] ColorUnits = { "rules.angle", "rules.milliseconds" };
        private static int _ruleColorMode;
        private static string _ruleColorUnit = TimingUnitCodec.AngleToken;
        private static string _ruleColorMinimumText = "-60";
        private static string _ruleColorMaximumText = "60";
        private static string _ruleColorA = "#FFFFFF";
        private static string _ruleColorB = "#FFFFFF";
        private static float _ruleColorAlpha = 1f;
        private static float _ruleRainbowSpeed = 0.20f;
        private static void DrawRuleColorEditor()
        {
            int nextMode = DrawChoiceGrid(Math.Max(0, Math.Min(ColorModes.Length - 1, _ruleColorMode)), ColorModes, 3);
            if (nextMode != _ruleColorMode)
            {
                _ruleColorMode = nextMode;
                SeedFriendlyColorEditor();
            }

            if (_ruleColorMode == 0)
            {
                DrawTextFieldRow(I18n.T("rules.color"), ref _ruleColorA, 110f);
                GUILayout.Label(I18n.T("rules.supports_rrggbb_rrggbbaa_example_f4ffff_ff000080"));
                _ruleColor = (_ruleColorA ?? string.Empty).Trim();
                return;
            }

            if (_ruleColorMode >= 1 && _ruleColorMode <= 3)
            {
                int unit = GUILayout.Toolbar(IsMillisecondUnit(_ruleColorUnit) ? 1 : 0, I18n.Labels(ColorUnits), GUILayout.Width(220f));
                _ruleColorUnit = unit == 1 ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;

                GUILayout.BeginHorizontal();
                GUILayout.Label(I18n.T("rules.color_range"), GUILayout.Width(72f));
                _ruleColorMinimumText = GUILayout.TextField(_ruleColorMinimumText ?? string.Empty, GUILayout.Width(100f));
                GUILayout.Label("~", GUILayout.Width(18f));
                _ruleColorMaximumText = GUILayout.TextField(_ruleColorMaximumText ?? string.Empty, GUILayout.Width(100f));
                GUILayout.Label(IsMillisecondUnit(_ruleColorUnit) ? "ms" : "°", GUILayout.Width(28f));
                GUILayout.EndHorizontal();
                GUILayout.Label(I18n.T("rules.negative_early_positive_late_color_transitions_range"));
            }

            if (_ruleColorMode == 1)
            {
                DrawTextFieldRow(ColorEndpointLabel(true), ref _ruleColorA, 150f);
                DrawTextFieldRow(ColorEndpointLabel(false), ref _ruleColorB, 150f);
                if (GUILayout.Button(I18n.T("rules.swap_end_colors"), GUILayout.Width(200f)))
                {
                    string previous = _ruleColorA;
                    _ruleColorA = _ruleColorB;
                    _ruleColorB = previous;
                    _status = I18n.T("rules.end_colors_swapped_save_rule_apply_change");
                }
                _ruleColor = "gradient(" + ColorUnitToken() + "," + (_ruleColorMinimumText ?? string.Empty).Trim() + "," +
                    (_ruleColorMaximumText ?? string.Empty).Trim() + "," + (_ruleColorA ?? string.Empty).Trim() + "," +
                    (_ruleColorB ?? string.Empty).Trim() + ")";
                GUILayout.Label(I18n.T("rules.gradient_follows_actual_timing_offset_lower_color"));
                return;
            }

            if (_ruleColorMode == 2)
            {
                _ruleColorAlpha = DrawFloatSliderValue(I18n.T("common.opacity"), _ruleColorAlpha, 0f,
                    1f, value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                _ruleColor = "spectrum(" + ColorUnitToken() + "," + (_ruleColorMinimumText ?? string.Empty).Trim() + "," +
                    (_ruleColorMaximumText ?? string.Empty).Trim() + "," + _ruleColorAlpha.ToString("0.###", CultureInfo.InvariantCulture) + ")";
                GUILayout.Label(I18n.T("rules.fixed_spectrum_changes_color_by_hit_offset"));
                return;
            }

            if (_ruleColorMode == 3)
            {
                _ruleRainbowSpeed = DrawFloatSliderValue(I18n.T("rules.animation_speed"), _ruleRainbowSpeed, -2f,
                    2f, value => value.ToString("0.00", CultureInfo.InvariantCulture) + I18n.T("rules.cycles_s"));
                _ruleColorAlpha = DrawFloatSliderValue(I18n.T("common.opacity"), _ruleColorAlpha, 0f,
                    1f, value => Math.Round(value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%");
                _ruleColor = "rainbow(" + ColorUnitToken() + "," + (_ruleColorMinimumText ?? string.Empty).Trim() + "," +
                    (_ruleColorMaximumText ?? string.Empty).Trim() + "," + _ruleRainbowSpeed.ToString("0.###", CultureInfo.InvariantCulture) + "," +
                    _ruleColorAlpha.ToString("0.###", CultureInfo.InvariantCulture) + ")";
                GUILayout.Label(I18n.T("rules.animated_rainbow_moves_fixed_spectrum_over_time"));
                return;
            }

            DrawTextFieldRow("ColorSpec", ref _ruleColor, 110f);
            GUILayout.Label(I18n.T("rules.advanced_expression_edits_underlying_color_syntax_directly"));
        }

        private static void SeedFriendlyColorEditor()
        {
            if (string.IsNullOrWhiteSpace(_ruleColorUnit))
                _ruleColorUnit = IsMillisecondUnit(_ruleUnit) ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;
            if (string.IsNullOrWhiteSpace(_ruleColorMinimumText))
                _ruleColorMinimumText = _ruleMinimumText;
            if (string.IsNullOrWhiteSpace(_ruleColorMaximumText))
                _ruleColorMaximumText = _ruleMaximumText;
            if (string.IsNullOrWhiteSpace(_ruleColorA))
                _ruleColorA = "#F4FFFF";
            if (string.IsNullOrWhiteSpace(_ruleColorB))
                _ruleColorB = "#FF0000";

            if (_ruleColorMode == 0 && !LooksLikeHex(_ruleColorA))
                _ruleColorA = "#F4FFFF";
            if (_ruleColorMode == 1 && !LooksLikeHex(_ruleColorB))
                _ruleColorB = "#FF0000";
        }

        private static void PrepareColorEditorAfterEnable()
        {
            if (string.IsNullOrWhiteSpace(_ruleColor))
            {
                _ruleColorMode = 0;
                _ruleColorUnit = IsMillisecondUnit(_ruleUnit) ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;
                _ruleColorMinimumText = _ruleMinimumText;
                _ruleColorMaximumText = _ruleMaximumText;
                _ruleColorA = "#F4FFFF";
                _ruleColorB = "#FF0000";
                _ruleColorAlpha = 1f;
                _ruleRainbowSpeed = 0.20f;
            }

            SeedFriendlyColorEditor();
        }

        private static void RefreshFriendlyColorEditor()
        {
            _ruleColorMode = 4;
            _ruleColorUnit = IsMillisecondUnit(_ruleUnit) ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;
            _ruleColorMinimumText = _ruleMinimumText;
            _ruleColorMaximumText = _ruleMaximumText;
            _ruleColorA = "#F4FFFF";
            _ruleColorB = "#FF0000";
            _ruleColorAlpha = 1f;
            _ruleRainbowSpeed = 0.20f;

            if (string.IsNullOrWhiteSpace(_ruleColor))
            {
                _ruleColorMode = 0;
                SeedFriendlyColorEditor();
                return;
            }

            ParsedColorSpec parsed;
            if (!ColorSpecParser.TryParse(_ruleColor, out parsed) || parsed == null)
                return;

            _ruleColorUnit = TimingUnitCodec.ToToken(parsed.Unit);
            _ruleColorMinimumText = parsed.Minimum.ToString("0.########", CultureInfo.InvariantCulture);
            _ruleColorMaximumText = parsed.Maximum.ToString("0.########", CultureInfo.InvariantCulture);
            _ruleColorAlpha = (float)parsed.Alpha;
            _ruleRainbowSpeed = (float)parsed.AnimationSpeed;

            switch (parsed.Kind)
            {
                case ColorSpecKind.Solid: _ruleColorMode = 0;
                    _ruleColorA = ColorToHex(parsed.StartColor, true);
                    break;
                case ColorSpecKind.Gradient: _ruleColorMode = 1;
                    _ruleColorA = ColorToHex(parsed.StartColor, true);
                    _ruleColorB = ColorToHex(parsed.EndColor, true);
                    break;
                case ColorSpecKind.Spectrum: _ruleColorMode = 2;
                    break;
                case ColorSpecKind.Rainbow: _ruleColorMode = 3;
                    break;
                default: _ruleColorMode = 4;
                    break;
            }
        }

        private static string ColorUnitToken()
        {
            return IsMillisecondUnit(_ruleColorUnit) ? TimingUnitCodec.MillisecondsToken : TimingUnitCodec.AngleToken;
        }

        private static string ColorEndpointLabel(bool lower)
        {
            string valueText = lower ? (_ruleColorMinimumText ?? string.Empty).Trim() : (_ruleColorMaximumText ?? string.Empty).Trim();
            string unit = IsMillisecondUnit(_ruleColorUnit) ? "ms" : "°";

            double value;
            if (!double.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out value) || double.IsNaN(value) || double.IsInfinity(value))
            {
                return lower ? I18n.T("rules.lower_color") : I18n.T("rules.upper_color");
            }

            string signed = value.ToString("+0.###;-0.###;0", CultureInfo.InvariantCulture);
            string side = value < 0.0 ? I18n.T("rules.early_side") : value > 0.0 ? I18n.T("rules.late_side") : I18n.T("rules.center");
            string endpoint = lower ? I18n.T("rules.range_minimum") : I18n.T("rules.range_maximum");
            return endpoint + I18n.T("rules.color_2") + signed + unit + "，" + side + "）";
        }

        private static bool LooksLikeHex(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            string text = value.Trim();
            if (text.StartsWith("#", StringComparison.Ordinal))
                text = text.Substring(1);
            if (text.Length != 6 && text.Length != 8)
                return false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!hex)
                    return false;
            }
            return true;
        }

        private static string ColorToHex(RgbaColor color, bool includeAlphaWhenNeeded)
        {
            if (color == null)
                return "#FFFFFF";
            int r = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, color.R)) * 255.0);
            int g = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, color.G)) * 255.0);
            int b = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, color.B)) * 255.0);
            int a = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, color.A)) * 255.0);
            if (includeAlphaWhenNeeded && a < 255)
            {
                return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}{3:X2}", r, g, b, a);
            }
            return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", r, g, b);
        }
    }
}
