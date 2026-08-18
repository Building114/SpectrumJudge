using System;
using System.Collections.Generic;
using System.Text;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class DetailedResultsRewriteService
    {
        private sealed class ResultVisualState
        {
            public object TextComponent;
            public string OriginalText;
            public string RewrittenText;
            public RectTransform RectTransform;
            public Vector2 OriginalAnchoredPosition;
            public Vector2 OriginalSizeDelta;
            public float OriginalLineSpacing;
            public bool HasOriginalLineSpacing;
            public Font OriginalFont;
            public bool HasOriginalFont;
            public bool HasOriginalLayout;
        }

        private sealed class BreakdownMetrics
        {
            public string Text = string.Empty;
            public int LineCount;
            public int MaximumVisibleCharacters;
        }

        private sealed class ResultPart
        {
            public string RichText = string.Empty;
            public int VisibleCharacters;
        }

        private static readonly List<ResultVisualState> VisualStates = new List<ResultVisualState>();

        private static readonly string[] InnerTimingMargins =
        {
            "Early", "EPerfect", "Perfect", "LPerfect", "Late"
        };

        private static readonly string[] AllTimingMargins =
        {
            "TooEarly", "Early", "EPerfect", "Perfect", "LPerfect", "Late", "TooLate"
        };

        private static Font _font;
        private static string _fontKey = string.Empty;

        internal static bool Enabled { get; set; } = true;
        internal static int ItemsPerLine { get; set; } = 0;
        internal static DetailedResultsNativeMode NativeMode { get; set; } = DetailedResultsNativeMode.Auto;
        internal static float TextScale { get; set; } = 1f;
        internal static bool AutoFit { get; set; } = true;
        internal static float MinimumTextScale { get; set; } = 0.35f;
        internal static int MaximumCustomLines { get; set; } = 6;
        internal static bool ShowZeroRules { get; set; } = true;
        internal static bool AutoPosition { get; set; } = true;
        internal static float BottomSafeMargin { get; set; } = 28f;
        internal static float LineSpacing { get; set; } = 1f;
        internal static float OffsetX { get; set; } = 0f;
        internal static float OffsetY { get; set; } = 0f;
        internal static string FontName { get; set; } = string.Empty;

        internal static void Rewrite(object detailedResults, object[] args)
        {
            if (!Enabled || !RuntimeState.Enabled || detailedResults == null)
                return;

            try
            {
                object textComponent = HarmonyLib.Traverse.Create(detailedResults).Field("textComponent").GetValue();

                if (textComponent == null)
                    return;

                HarmonyLib.Traverse textTraverse = HarmonyLib.Traverse.Create(textComponent).Property("text");

                string current = textTraverse.GetValue<string>() ?? string.Empty;
                if (current.Length == 0)
                    return;

                int? playerId = ResolvePlayerId(detailedResults, args);
                BreakdownMetrics breakdown = BuildBreakdown(playerId);
                string finalText = current;

                if (!string.IsNullOrWhiteSpace(breakdown.Text))
                {
                    ResultVisualState previousState = FindState(textComponent);
                    string sourceText = previousState != null && !string.IsNullOrEmpty(previousState.OriginalText) ? previousState.OriginalText : current;

                    List<string> innerLabels = BuildVanillaLabels(InnerTimingMargins);
                    List<string> allLabels;
                    if (NativeMode == DetailedResultsNativeMode.Auto)
                        allLabels = BuildAutoRemovalLabels(sourceText);
                    else if (NativeMode == DetailedResultsNativeMode.ReplaceTiming)
                        allLabels = BuildReplaceTimingRemovalLabels(sourceText);
                    else
                        allLabels = BuildVanillaLabels(AllTimingMargins);

                    float scale = CalculateTextScale(breakdown);
                    string sizedBreakdown = WrapSize(breakdown.Text, ResolveBaseFontSize(textComponent), scale,
                        NativeMode != DetailedResultsNativeMode.ReplaceAll);

                    finalText = DetailedResultsNativeMerge.Merge(sourceText, sizedBreakdown, 2, NativeMode, innerLabels, allLabels);
                }

                string template = StatisticsRuntimeService.RenderResultsTemplate(StatisticsScope.Run, playerId);

                if (!string.IsNullOrWhiteSpace(template))
                {
                    string block = "\n[SpectrumJudge] " + template;
                    if (finalText.IndexOf(block, StringComparison.Ordinal) < 0)
                        finalText += block;
                }

                if (string.Equals(finalText, current, StringComparison.Ordinal))
                    return;

                ApplyState(textComponent, textTraverse, current, finalText);
            }
            catch
            {
            }
        }

        internal static void SetReviewActive(bool active)
        {
            for (int i = VisualStates.Count - 1; i >= 0; i--)
            {
                ResultVisualState state = VisualStates[i];
                if (state == null || state.TextComponent == null)
                {
                    VisualStates.RemoveAt(i);
                    continue;
                }

                try
                {
                    HarmonyLib.Traverse traverse = HarmonyLib.Traverse.Create(state.TextComponent).Property("text");

                    string current = traverse.GetValue<string>() ?? string.Empty;
                    string expected = active ? state.RewrittenText : state.OriginalText;
                    string target = active ? state.OriginalText : state.RewrittenText;

                    if (string.Equals(current, expected, StringComparison.Ordinal) || string.Equals(current, target, StringComparison.Ordinal))
                    {
                        traverse.SetValue(target ?? string.Empty);
                        if (active)
                        {
                            RestoreLayout(state);
                        }
                        else
                        {
                            ApplySafeLayout(state);
                        }
                    }
                }
                catch
                {
                }
            }
        }

        internal static void ClearVisualStates()
        {
            for (int i = 0; i < VisualStates.Count; i++)
                RestoreLayout(VisualStates[i]);
            VisualStates.Clear();
        }

        internal static string BuildAutoCoverageSummary()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null)
                return I18n.T("results.auto_coverage_no_current_profile");

            IReadOnlyList<VanillaDetailedResultDefinition> definitions = VanillaDetailedResultsCatalog.GetDefinitions();
            var parts = new List<string>();
            for (int i = 0; i < definitions.Count; i++)
            {
                VanillaDetailedResultDefinition definition = definitions[i];
                bool removable = VanillaDetailedResultsCatalog.CanAutoRemove(profile.Rules, definition.Slot);
                parts.Add(GetSlotDisplayName(definition.Slot) + " " +
                    FormatSlotRange(definition) + " " + (removable ? I18n.T("results.remove_vanilla") : I18n.T("common.keep_vanilla")));
            }

            return I18n.T("results.auto_coverage") + string.Join(" | ", parts.ToArray());
        }

        private static void ApplyState(object textComponent, HarmonyLib.Traverse textTraverse, string originalText, string rewrittenText)
        {
            ResultVisualState state = FindState(textComponent);
            if (state == null)
            {
                state = new ResultVisualState
                {
                    TextComponent = textComponent
                };
                CaptureLayout(state);

                if (VisualStates.Count >= 8)
                {
                    RestoreLayout(VisualStates[0]);
                    VisualStates.RemoveAt(0);
                }

                VisualStates.Add(state);
            }

            string current = textTraverse.GetValue<string>() ?? string.Empty;
            bool knownPrevious = string.Equals(current, state.OriginalText, StringComparison.Ordinal) ||
                string.Equals(current, state.RewrittenText, StringComparison.Ordinal);

            if (!knownPrevious || string.IsNullOrEmpty(state.OriginalText))
                state.OriginalText = originalText ?? string.Empty;

            state.RewrittenText = rewrittenText ?? string.Empty;

            bool vanilla = ReviewRuntimeService.IsVanillaVisualActive;
            textTraverse.SetValue(vanilla ? state.OriginalText : state.RewrittenText);

            if (vanilla)
                RestoreLayout(state);
            else
                ApplySafeLayout(state);
        }
    }
}
