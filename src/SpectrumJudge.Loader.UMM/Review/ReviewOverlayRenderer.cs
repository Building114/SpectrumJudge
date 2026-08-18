using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace SpectrumJudge
{
    internal static class ReviewOverlayRenderer
    {
        private static GUIStyle _headerStyle;
        private static GUIStyle _lineStyle;

        internal static bool ShadowEnabled { get; set; } = true;
        internal static float ShadowAlpha { get; set; } = 0.72f;
        internal static float ShadowOffsetX { get; set; } = 1.5f;
        internal static float ShadowOffsetY { get; set; } = 1.5f;

        internal static void Draw()
        {
            if (!ReviewRuntimeService.IsVanillaVisualActive || !RuntimeState.Enabled)
            {
                return;
            }

            ReviewSnapshot review = ReviewRuntimeService.GetSnapshot();

            string header = I18n.T("common.spectrumjudge_vanilla_comparison") +
                (review.ModeEnabled ? I18n.T("common.toggle_mode") : I18n.T("common.hold_mode"));

            float width = Math.Max(220f, Screen.width - 24f);
            float y = 12f;
            y = DrawFlowLabel(12f, y, width, header, GetHeaderStyle());

            IReadOnlyList<PlayerJudgementSnapshot> players = PlayerStateRuntimeService.GetAllPlayerStates();

            if (players.Count == 0)
            {
                string timing = review.HasLastTiming ? string.Format(CultureInfo.InvariantCulture, I18n.T("common.vanilla_value_value_ms_value_player_value"),
                        review.VanillaHitMargin, review.Milliseconds, review.AngleDegrees, review.PlayerId,
                        review.TileIndex) : I18n.T("common.vanilla_no_judgement_yet");

                DrawFlowLabel(12f, y, width, timing, GetLineStyle());

                return;
            }

            int count = Math.Min(players.Count, 4);

            for (int i = 0; i < count; i++)
            {
                PlayerJudgementSnapshot state = players[i];

                string custom = string.IsNullOrEmpty(state.CustomText) ? I18n.T("common.inherit_hidden") : state.CustomText;

                string vanillaText = DisplayRewriteService.GetLatestVanillaText(state.PlayerId);

                if (string.IsNullOrEmpty(vanillaText))
                {
                    vanillaText = VanillaTextRuntime.Resolve(state.VanillaHitMargin, null);
                }

                string line = string.Format(CultureInfo.InvariantCulture, I18n.T("common.player_value_tile_value_vanilla_value_value"), state.PlayerId,
                    state.TileIndex, state.VanillaHitMargin,
                    string.IsNullOrEmpty(vanillaText) ? I18n.T("common.no_text") : vanillaText, state.RawMillisecondsError, state.RawAngleError, custom,
                    string.IsNullOrEmpty(state.PrimaryRuleId) ? I18n.T("common.none") : state.PrimaryRuleId);

                y = DrawFlowLabel(12f, y, width, line, GetLineStyle());
            }
        }

        private static float DrawFlowLabel(float x, float y, float width, string text, GUIStyle style)
        {
            GUIContent content = new GUIContent(text ?? string.Empty);
            float height = Math.Max(style.lineHeight + 6f, style.CalcHeight(content, width) + 4f);
            DrawLabel(new Rect(x, y, width, height), text, style);
            return y + height;
        }

        private static void DrawLabel(Rect rect, string text, GUIStyle style)
        {
            if (!ShadowEnabled)
            {
                GUI.Label(rect, text, style);
                return;
            }

            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, Math.Max(0f, Math.Min(1f, ShadowAlpha)));
            GUI.Label(new Rect(rect.x + ShadowOffsetX, rect.y + ShadowOffsetY, rect.width, rect.height), text, style);
            GUI.color = previous;
            GUI.Label(rect, text, style);
        }

        private static GUIStyle GetHeaderStyle()
        {
            if (_headerStyle != null)
                return _headerStyle;

            _headerStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16, fontStyle = FontStyle.Bold, wordWrap = true
                };

            return _headerStyle;
        }

        private static GUIStyle GetLineStyle()
        {
            if (_lineStyle != null)
                return _lineStyle;

            _lineStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14, wordWrap = true
                };

            return _lineStyle;
        }
    }
}
