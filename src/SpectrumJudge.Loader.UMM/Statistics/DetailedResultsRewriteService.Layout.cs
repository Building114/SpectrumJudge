using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class DetailedResultsRewriteService
    {
        private static void CaptureLayout(ResultVisualState state)
        {
            if (state == null || state.TextComponent == null)
                return;

            Component component = state.TextComponent as Component;
            RectTransform rect = component != null
                ? component.transform as RectTransform
                : null;
            if (rect == null)
                return;

            state.RectTransform = rect;
            state.OriginalAnchoredPosition = rect.anchoredPosition;
            state.OriginalSizeDelta = rect.sizeDelta;
            CaptureLineSpacing(state);
            CaptureFont(state);
            state.HasOriginalLayout = true;
        }

        private static void RestoreLayout(ResultVisualState state)
        {
            if (state == null ||
                !state.HasOriginalLayout ||
                state.RectTransform == null)
            {
                return;
            }

            try
            {
                state.RectTransform.anchoredPosition = state.OriginalAnchoredPosition;
                state.RectTransform.sizeDelta = state.OriginalSizeDelta;
                RestoreLineSpacing(state);
                RestoreFont(state);
            }
            catch
            {
            }
        }

        private static void ApplySafeLayout(ResultVisualState state)
        {
            if (state == null ||
                !state.HasOriginalLayout ||
                state.RectTransform == null)
            {
                return;
            }

            RestoreLayout(state);

            try
            {
                RectTransform rect = state.RectTransform;
                ApplyFont(state);
                ApplyLineSpacing(state);

                Vector2 manual = rect.anchoredPosition;
                manual.x += Math.Max(LocalPreferencesPolicy.FreePositionMinimum, Math.Min(LocalPreferencesPolicy.FreePositionMaximum, OffsetX));
                manual.y += Math.Max(LocalPreferencesPolicy.FreePositionMinimum, Math.Min(LocalPreferencesPolicy.FreePositionMaximum, OffsetY));
                rect.anchoredPosition = manual;

                if (!AutoPosition)
                    return;

                Canvas.ForceUpdateCanvases();

                float preferredHeight = ResolvePreferredHeight(state.TextComponent);
                float currentHeight = Math.Max(0f, rect.rect.height);
                if (preferredHeight > currentHeight + 1f)
                {
                    float delta = preferredHeight - currentHeight;
                    Vector2 size = rect.sizeDelta;
                    size.y += delta;
                    rect.sizeDelta = size;

                    // Keep the original bottom edge stable so dense result text grows upward.
                    Vector2 anchored = rect.anchoredPosition;
                    anchored.y += delta * rect.pivot.y;
                    rect.anchoredPosition = anchored;
                }

                ShiftAboveBottomSafeArea(
                    rect,
                    Math.Max(LocalPreferencesPolicy.ResultsBottomSafeMarginMinimum, Math.Min(LocalPreferencesPolicy.ResultsBottomSafeMarginMaximum, BottomSafeMargin)));
            }
            catch
            {
            }
        }

        private static void CaptureLineSpacing(ResultVisualState state)
        {
            if (state == null || state.TextComponent == null)
                return;
            try
            {
                object value = HarmonyLib.Traverse.Create(state.TextComponent)
                    .Property("lineSpacing")
                    .GetValue();
                if (value != null)
                {
                    state.OriginalLineSpacing = Convert.ToSingle(
                        value,
                        CultureInfo.InvariantCulture);
                    state.HasOriginalLineSpacing = true;
                }
            }
            catch
            {
            }
        }

        private static void ApplyLineSpacing(ResultVisualState state)
        {
            if (state == null || state.TextComponent == null)
                return;
            try
            {
                float value = Math.Max(LocalPreferencesPolicy.ResultsLineSpacingMinimum, Math.Min(LocalPreferencesPolicy.ResultsLineSpacingMaximum, LineSpacing));
                HarmonyLib.Traverse.Create(state.TextComponent)
                    .Property("lineSpacing")
                    .SetValue(value);
            }
            catch
            {
            }
        }

        private static void RestoreLineSpacing(ResultVisualState state)
        {
            if (state == null ||
                state.TextComponent == null ||
                !state.HasOriginalLineSpacing)
            {
                return;
            }
            try
            {
                HarmonyLib.Traverse.Create(state.TextComponent)
                    .Property("lineSpacing")
                    .SetValue(state.OriginalLineSpacing);
            }
            catch
            {
            }
        }

        internal static void ReleaseFont()
        {
            if (_font != null)
            {
                UnityEngine.Object.Destroy(_font);
                _font = null;
            }
            _fontKey = string.Empty;
        }

        private static void CaptureFont(ResultVisualState state)
        {
            if (state == null || state.TextComponent == null)
                return;
            try
            {
                object value = HarmonyLib.Traverse.Create(state.TextComponent)
                    .Property("font")
                    .GetValue();
                Font font = value as Font;
                if (font != null)
                {
                    state.OriginalFont = font;
                    state.HasOriginalFont = true;
                }
            }
            catch
            {
            }
        }

        private static void ApplyFont(ResultVisualState state)
        {
            if (state == null || state.TextComponent == null)
                return;

            string requested = (FontName ?? string.Empty).Trim();
            if (requested.Length == 0)
            {
                RestoreFont(state);
                return;
            }

            try
            {
                if (_font == null || !string.Equals(_fontKey, requested, StringComparison.Ordinal))
                {
                    ReleaseFont();
                    _font = Font.CreateDynamicFontFromOSFont(requested, 24);
                    _fontKey = requested;
                }

                if (_font == null)
                {
                    RestoreFont(state);
                    return;
                }

                HarmonyLib.Traverse.Create(state.TextComponent)
                    .Property("font")
                    .SetValue(_font);
            }
            catch
            {
                RestoreFont(state);
            }
        }

        private static void RestoreFont(ResultVisualState state)
        {
            if (state == null || state.TextComponent == null || !state.HasOriginalFont)
                return;
            try
            {
                HarmonyLib.Traverse.Create(state.TextComponent)
                    .Property("font")
                    .SetValue(state.OriginalFont);
            }
            catch
            {
            }
        }

        private static float ResolvePreferredHeight(object textComponent)
        {
            if (textComponent == null)
                return 0f;

            try
            {
                object value = HarmonyLib.Traverse.Create(textComponent)
                    .Property("preferredHeight")
                    .GetValue();
                if (value != null)
                    return Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }
            catch
            {
            }

            return 0f;
        }

        private static void ShiftAboveBottomSafeArea(
            RectTransform rect,
            float bottomMargin)
        {
            if (rect == null || Screen.height <= 0)
                return;

            Canvas canvas = rect.GetComponentInParent<Canvas>();
            Camera camera = canvas != null &&
                canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            float minimumY = float.MaxValue;
            for (int i = 0; i < corners.Length; i++)
            {
                Vector2 point = RectTransformUtility.WorldToScreenPoint(
                    camera,
                    corners[i]);
                minimumY = Math.Min(minimumY, point.y);
            }

            if (minimumY >= bottomMargin)
                return;

            float deltaPixels = bottomMargin - minimumY;
            RectTransform parent = rect.parent as RectTransform;
            if (parent == null)
            {
                rect.position += Vector3.up * deltaPixels;
                return;
            }

            Vector3 from;
            Vector3 to;
            bool fromResolved = RectTransformUtility.ScreenPointToWorldPointInRectangle(
                parent,
                Vector2.zero,
                camera,
                out from);
            bool toResolved = RectTransformUtility.ScreenPointToWorldPointInRectangle(
                parent,
                new Vector2(0f, deltaPixels),
                camera,
                out to);
            if (fromResolved && toResolved)
            {
                rect.position += to - from;
            }
        }

        private static ResultVisualState FindState(object textComponent)
        {
            for (int i = VisualStates.Count - 1; i >= 0; i--)
            {
                ResultVisualState state = VisualStates[i];
                if (state != null && ReferenceEquals(state.TextComponent, textComponent))
                    return state;
            }

            return null;
        }
    }
}
