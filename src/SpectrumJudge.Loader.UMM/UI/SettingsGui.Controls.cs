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
        private static readonly Dictionary<string, string> NumericFieldTexts = new Dictionary<string, string>(StringComparer.Ordinal);
        private static int DrawChoiceGrid(int selected, string[] labels, int columns)
        {
            if (labels == null || labels.Length == 0)
                return 0;

            selected = Math.Max(0, Math.Min(labels.Length - 1, selected));
            columns = Math.Max(1, Math.Min(labels.Length, columns));
            return GUILayout.SelectionGrid(selected, I18n.Labels(labels), columns);
        }

        private static void Section(string title)
        {
            GUILayout.Space(8f);
            GUILayout.Label(I18n.T(title));
        }

        private static void DrawTextFieldRow(string label, ref string value, float labelWidth)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(I18n.T(label), GUILayout.Width(labelWidth));
            value = GUILayout.TextField(value ?? string.Empty);
            GUILayout.EndHorizontal();
        }

        private static void DrawReadOnlyRow(string label, string value, float labelWidth)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(I18n.T(label), GUILayout.Width(labelWidth));
            GUILayout.Label(value ?? string.Empty);
            GUILayout.EndHorizontal();
        }

        private static float DrawFloatSliderValue(string label, float value, float minimum, float maximum, Func<float, string> formatter)
        {
            return DrawFloatSliderValue(label, value, minimum, maximum, minimum, maximum, formatter);
        }

        private static float DrawFloatSliderValue(string label, float value, float sliderMinimum,
            float sliderMaximum, float numericMinimum, float numericMaximum, Func<float, string> formatter)
        {
            if (sliderMaximum <= sliderMinimum)
                return value;

            if (numericMaximum < numericMinimum)
            {
                float swap = numericMinimum;
                numericMinimum = numericMaximum;
                numericMaximum = swap;
            }

            string key = _page.ToString(CultureInfo.InvariantCulture) + "|" + I18n.T(label) + "|" +
                sliderMinimum.ToString("R", CultureInfo.InvariantCulture) + "|" + sliderMaximum.ToString("R", CultureInfo.InvariantCulture) + "|" +
                numericMinimum.ToString("R", CultureInfo.InvariantCulture) + "|" + numericMaximum.ToString("R", CultureInfo.InvariantCulture);

            string text;
            if (!NumericFieldTexts.TryGetValue(key, out text))
                text = value.ToString("0.###", CultureInfo.InvariantCulture);

            float sliderSeed = Math.Max(sliderMinimum, Math.Min(sliderMaximum, value));

            GUILayout.BeginHorizontal();
            GUILayout.Label(I18n.T(label), GUILayout.Width(130f));
            float slider = GUILayout.HorizontalSlider(sliderSeed, sliderMinimum, sliderMaximum, GUILayout.MinWidth(120f));
            string edited = GUILayout.TextField(text ?? string.Empty, GUILayout.Width(76f));

            bool sliderChanged = Math.Abs(slider - sliderSeed) >= 0.0001f;
            if (sliderChanged)
                edited = slider.ToString("0.###", CultureInfo.InvariantCulture);
            NumericFieldTexts[key] = edited;

            float next = sliderChanged ? slider : value;
            float parsed = value;
            bool numericTextValid = sliderChanged || (float.TryParse(edited, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out parsed) && !float.IsNaN(parsed) && !float.IsInfinity(parsed));
            bool numericTextOutOfRange = false;
            if (!sliderChanged && numericTextValid)
            {
                numericTextOutOfRange = parsed < numericMinimum || parsed > numericMaximum;
                next = Math.Max(numericMinimum, Math.Min(numericMaximum, parsed));
            }

            GUILayout.Label(formatter(next), GUILayout.MinWidth(72f));
            GUILayout.EndHorizontal();
            if (!numericTextValid)
                GUILayout.Label(I18n.T("ui.invalid_number_keeping_previous_value"));
            else if (numericTextOutOfRange)
                GUILayout.Label(I18n.T("ui.out_range_nearest_limit_being_used"));
            return next;
        }

        private static float DrawDynamicFloatSlider(string label, float value, float normalMinimum, float normalMaximum, Func<float, string> formatter)
        {
            return DrawFloatSliderValue(label, value, normalMinimum,
                normalMaximum, LocalPreferencesPolicy.FreePositionMinimum, LocalPreferencesPolicy.FreePositionMaximum, formatter);
        }

        private static int DrawIntSliderValue(string label, int value, int minimum, int maximum, Func<int, string> formatter)
        {
            if (maximum <= minimum)
                return minimum;
            float raw = DrawFloatSliderValue(label, value, minimum, maximum, next => formatter((int)Math.Round(next)));
            return Math.Max(minimum, Math.Min(maximum, (int)Math.Round(raw)));
        }

        private static void SetToggle(ref bool changed, bool current, string label, Action<bool> setter)
        {
            bool next = GUILayout.Toggle(current, I18n.T(label));
            if (next == current)
                return;
            setter(next);
            changed = true;
        }

        private static void SetFloat(ref bool changed, float current, float next, Action<float> setter)
        {
            if (Math.Abs(current - next) < 0.0001f)
                return;
            setter(next);
            changed = true;
        }

        private static void SetInt(ref bool changed, int current, int next, Action<int> setter)
        {
            if (current == next)
                return;
            setter(next);
            changed = true;
        }

        private static void SetMeterFloat(ref bool changed, float current, float next, Action<float> setter)
        {
            if (Math.Abs(current - next) < 0.0001f)
                return;
            setter(next);
            _meterVisualDirty = true;
            changed = true;
        }
    }
}
