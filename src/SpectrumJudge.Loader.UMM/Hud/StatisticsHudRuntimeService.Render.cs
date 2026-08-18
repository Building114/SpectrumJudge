using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SpectrumJudge
{
    internal static partial class StatisticsHudRuntimeService
    {
        private static void Render()
        {
            IReadOnlyList<int> playerIds = StatisticsRuntimeService.GetPlayerIds(StatisticsScope.Run);

            var blocks = new List<Tuple<int?, bool>>();
            if (playerIds == null || playerIds.Count == 0)
                blocks.Add(Tuple.Create<int?, bool>(null, false));
            else
            {
                bool showPlayer = ShowPlayerLabels && playerIds.Count > 1;
                for (int i = 0; i < playerIds.Count; i++)
                    blocks.Add(Tuple.Create<int?, bool>(playerIds[i], showPlayer));
            }

            int requested = Math.Max(LocalPreferencesPolicy.StatisticsHudFontSizeMinimum,
                Math.Min(LocalPreferencesPolicy.StatisticsHudFontSizeMaximum, FontSize));
            int minimum = Math.Max(LocalPreferencesPolicy.StatisticsHudMinimumFontSizeMinimum, Math.Min(requested, MinimumFontSize));
            int effective = requested;
            List<string> lines = null;

            for (int font = requested; font >= minimum; font--)
            {
                lines = BuildLines(blocks, font);
                effective = font;
                if (!AutoFit || lines.Count <= Math.Max(LocalPreferencesPolicy.StatisticsHudMaximumRowsMinimum, MaximumRows))
                    break;
            }

            if (lines == null)
                lines = new List<string>();

            EnsureRows(lines.Count);
            float lineHeight = effective + 7f;
            float y = OffsetY;
            for (int i = 0; i < Rows.Count; i++)
            {
                Text text = Rows[i];
                bool active = i < lines.Count;
                text.gameObject.SetActive(active);
                if (!active)
                    continue;

                text.font = ResolveFont(null);
                text.fontSize = effective;
                text.fontStyle = FontStyle.Bold;
                text.supportRichText = true;
                text.raycastTarget = false;
                text.color = new Color(1f, 1f, 1f, Clamp01(Alpha));
                text.text = lines[i];
                text.alignment = ResolveAlignment();

                Shadow shadow = text.GetComponent<Shadow>();
                if (shadow != null)
                {
                    shadow.enabled = ShadowEnabled;
                    shadow.effectColor = new Color(0f, 0f, 0f, Clamp01(ShadowAlpha));
                    shadow.effectDistance = new Vector2(ShadowOffsetX, -ShadowOffsetY);
                    shadow.useGraphicAlpha = true;
                }

                RectTransform rect = text.rectTransform;
                ApplyAnchor(rect, y, lineHeight);
                y += lineHeight + Math.Max(0f, RowSpacing);
            }
        }

        private static List<string> BuildLines(List<Tuple<int?, bool>> blocks, int fontSize)
        {
            var lines = new List<string>();
            float maxWidth = ResolveMaximumWidth();
            float spacing = EffectiveSpacing(fontSize);
            Font font = ResolveFont(null);
            Dictionary<char, float> characterWidths = BuildCharacterWidths(font, fontSize);
            string separator = BuildSeparator(fontSize, spacing, characterWidths);

            for (int block = 0; block < blocks.Count; block++)
            {
                int? playerId = blocks[block].Item1;
                bool showPlayer = blocks[block].Item2;
                StatisticsSnapshot snapshot = StatisticsRuntimeService.GetSnapshot(StatisticsScope.Run, playerId);
                List<CountItem> items = BuildItems(snapshot);
                if (items.Count == 0)
                    continue;

                string prefix = showPlayer && playerId.HasValue
                    ? "P" + (playerId.Value + 1).ToString(CultureInfo.InvariantCulture) + " "
                    : string.Empty;
                string current = prefix;
                float visibleWidth = MeasureTextWidth(prefix, fontSize, characterWidths);
                bool hasItem = false;

                for (int i = 0; i < items.Count; i++)
                {
                    string raw = CountText(items[i]);
                    float rawWidth = MeasureTextWidth(raw, fontSize, characterWidths);
                    float needed = rawWidth + (hasItem ? spacing : 0f);
                    if (hasItem && visibleWidth + needed > maxWidth)
                    {
                        lines.Add(current);
                        current = string.Empty;
                        visibleWidth = 0f;
                        hasItem = false;
                    }

                    if (hasItem && spacing > 0f)
                    {
                        current += separator;
                        visibleWidth += spacing;
                    }

                    current += ColorTag(items[i].Color, raw);
                    visibleWidth += rawWidth;
                    hasItem = true;
                }

                if (visibleWidth > 0f)
                    lines.Add(current);
            }

            return lines;
        }

        private static Dictionary<char, float> BuildCharacterWidths(Font font, int fontSize)
        {
            const string characters = " 0123456789P";
            var widths = new Dictionary<char, float>();

            bool requested = false;
            if (font != null)
            {
                try
                {
                    font.RequestCharactersInTexture(characters, fontSize, FontStyle.Bold);
                    requested = true;
                }
                catch
                {
                }
            }

            for (int i = 0; i < characters.Length; i++)
            {
                char character = characters[i];
                float width = character == ' '
                    ? Math.Max(1f, fontSize * 0.33f)
                    : Math.Max(1f, fontSize * 0.62f);

                if (requested)
                {
                    try
                    {
                        CharacterInfo info;
                        if (font.GetCharacterInfo(character, out info, fontSize, FontStyle.Bold) && info.advance > 0)
                            width = info.advance;
                    }
                    catch
                    {
                    }
                }

                widths[character] = width;
            }

            return widths;
        }

        private static float MeasureTextWidth(string text, int fontSize, Dictionary<char, float> characterWidths)
        {
            if (string.IsNullOrEmpty(text))
                return 0f;

            float width = 0f;
            for (int i = 0; i < text.Length; i++)
            {
                float characterWidth;
                if (characterWidths != null && characterWidths.TryGetValue(text[i], out characterWidth))
                    width += characterWidth;
                else
                    width += Math.Max(1f, fontSize * 0.62f);
            }

            return width;
        }

        private static string BuildSeparator(int fontSize, float spacing, Dictionary<char, float> characterWidths)
        {
            if (spacing <= 0.01f)
                return string.Empty;

            float spaceWidth;
            if (characterWidths == null || !characterWidths.TryGetValue(' ', out spaceWidth) || spaceWidth <= 0.01f)
                spaceWidth = Math.Max(1f, fontSize * 0.33f);

            int fullSpaces = Math.Max(0, (int)Math.Floor(spacing / spaceWidth));
            float remaining = spacing - (fullSpaces * spaceWidth);
            string result = fullSpaces > 0 ? new string(' ', fullSpaces) : string.Empty;

            if (remaining > 0.25f)
            {
                int size = Math.Max(1, Math.Min(fontSize,
                    (int)Math.Round(fontSize * remaining / spaceWidth)));
                result += "<size=" + size.ToString(CultureInfo.InvariantCulture) + "> </size>";
            }

            return result;
        }

        private static string ColorTag(Color color, string text)
        {
            Color32 c = (Color32)color;
            return string.Format(CultureInfo.InvariantCulture, "<color=#{0:X2}{1:X2}{2:X2}{3:X2}>{4}</color>", c.r,
                c.g, c.b, (byte)Math.Round(Clamp01(Alpha) * 255f), text);
        }

        private static void EnsureRows(int count)
        {
            while (Rows.Count < count)
            {
                var row = new GameObject("Row" + Rows.Count.ToString(CultureInfo.InvariantCulture));
                row.layer = _canvasObject.layer;
                RectTransform rect = row.AddComponent<RectTransform>();
                rect.SetParent(_canvasObject.transform, false);
                Text text = row.AddComponent<Text>();
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                text.verticalOverflow = VerticalWrapMode.Overflow;
                row.AddComponent<Shadow>();
                Rows.Add(text);
            }
        }

        private static void ApplyAnchor(RectTransform rect, float y, float lineHeight)
        {
            float width = ResolveMaximumWidth();
            float x = ScreenPixelsToCanvasUnitsX(OffsetX);
            float top = ScreenPixelsToCanvasUnitsY(y);
            float edge = ScreenPixelsToCanvasUnitsX(8f);
            switch (HorizontalAnchor)
            {
                case StatisticsHudHorizontalAnchor.Left: rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
                    rect.pivot = new Vector2(0f, 1f);
                    rect.anchoredPosition = new Vector2(edge + x, -top);
                    break;
                case StatisticsHudHorizontalAnchor.Right: rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
                    rect.pivot = new Vector2(1f, 1f);
                    rect.anchoredPosition = new Vector2(-edge + x, -top);
                    break;
                default: rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
                    rect.pivot = new Vector2(0.5f, 1f);
                    rect.anchoredPosition = new Vector2(x, -top);
                    break;
            }
            rect.sizeDelta = new Vector2(width, lineHeight + 4f);
        }

        private static float ResolveMaximumWidth()
        {
            float ratio = Math.Max(LocalPreferencesPolicy.StatisticsHudMaxWidthRatioMinimum,
                Math.Min(LocalPreferencesPolicy.StatisticsHudMaxWidthRatioMaximum, MaxWidthRatio));
            return Math.Max(80f, ResolveCanvasWidth() * ratio);
        }

        private static float ResolveCanvasWidth()
        {
            RectTransform canvasRect = _canvasObject != null ? _canvasObject.transform as RectTransform : null;
            if (canvasRect != null && canvasRect.rect.width > 1f)
                return canvasRect.rect.width;

            return Math.Max(1f, Screen.width);
        }

        private static float ResolveCanvasHeight()
        {
            RectTransform canvasRect = _canvasObject != null ? _canvasObject.transform as RectTransform : null;
            if (canvasRect != null && canvasRect.rect.height > 1f)
                return canvasRect.rect.height;

            return Math.Max(1f, Screen.height);
        }

        private static float ScreenPixelsToCanvasUnitsX(float pixels)
        {
            return pixels * ResolveCanvasWidth() / Math.Max(1f, Screen.width);
        }

        private static float ScreenPixelsToCanvasUnitsY(float pixels)
        {
            return pixels * ResolveCanvasHeight() / Math.Max(1f, Screen.height);
        }

        private static TextAnchor ResolveAlignment()
        {
            switch (HorizontalAnchor)
            {
                case StatisticsHudHorizontalAnchor.Left: return TextAnchor.UpperLeft;
                case StatisticsHudHorizontalAnchor.Right: return TextAnchor.UpperRight;
                default: return TextAnchor.UpperCenter;
            }
        }

        private static float EffectiveSpacing(int fontSize)
        {
            float configured = Math.Max(LocalPreferencesPolicy.StatisticsHudSpacingMinimum, Math.Min(LocalPreferencesPolicy.StatisticsHudSpacingMaximum, Spacing));
            if (!AutoFit || FontSize <= 0)
                return configured;
            return configured * ((float)fontSize / Math.Max(1, FontSize));
        }

        private static float Clamp01(float value)
        {
            if (value < 0f)
                return 0f;
            if (value > 1f)
                return 1f;
            return value;
        }

        private static string CountText(CountItem item)
        {
            return item == null ? "0" : item.Value.ToString(CultureInfo.InvariantCulture);
        }

        internal static Color ResolveRuleColor(ProfileRule rule)
        {
            if (rule == null || !rule.ColorSet || string.IsNullOrWhiteSpace(rule.Color))
            {
                return Color.white;
            }

            ParsedColorSpec parsed;
            if (!ColorSpecParser.TryParse(rule.Color, out parsed) || parsed == null)
                return Color.white;

            double sample = (parsed.Minimum * 0.5) + (parsed.Maximum * 0.5);

            Color color;
            if (VisualColorRuntime.TryEvaluateNow(rule.Color, sample, sample, out color))
            {
                return color;
            }

            return Color.white;
        }

        private static List<CountItem> BuildItems(StatisticsSnapshot snapshot)
        {
            var result = new List<CountItem>();
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null)
                return result;

            for (int i = 0; i < profile.Rules.Count; i++)
            {
                ProfileRule rule = profile.Rules[i];
                if (rule == null || !rule.Enabled || string.IsNullOrWhiteSpace(rule.Id))
                    continue;

                long count = snapshot == null ? 0L : snapshot.GetPrimaryRuleCount(rule.Id);
                if (!ShowZeroCounts && count == 0L)
                    continue;

                result.Add(new CountItem
                {
                    Value = count, Color = ResolveRuleColor(rule)
                });
            }

            return result;
        }
    }
}
