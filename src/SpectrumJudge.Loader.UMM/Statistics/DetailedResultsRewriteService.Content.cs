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
        private static BreakdownMetrics BuildBreakdown(int? playerId)
        {
            if (playerId.HasValue)
                return BuildPlayerBreakdown(playerId.Value, false);

            IReadOnlyList<int> ids =
                StatisticsRuntimeService.GetPlayerIds(
                    StatisticsScope.Run);

            if (ids.Count <= 1)
                return BuildPlayerBreakdown(ids.Count == 1 ? ids[0] : (int?)null, false);

            var blocks = new List<string>();
            int lines = 0;
            int maxChars = 0;
            for (int i = 0; i < ids.Count; i++)
            {
                BreakdownMetrics block = BuildPlayerBreakdown(ids[i], true);
                if (string.IsNullOrWhiteSpace(block.Text))
                    continue;
                blocks.Add(block.Text);
                lines += Math.Max(1, block.LineCount);
                maxChars = Math.Max(maxChars, block.MaximumVisibleCharacters);
            }

            return new BreakdownMetrics
            {
                Text = string.Join("\n", blocks.ToArray()),
                LineCount = lines,
                MaximumVisibleCharacters = maxChars
            };
        }

        private static BreakdownMetrics BuildPlayerBreakdown(
            int? playerId,
            bool prefixPlayer)
        {
            StatisticsSnapshot snapshot =
                StatisticsRuntimeService.GetSnapshot(
                    StatisticsScope.Run,
                    playerId);
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null)
                return new BreakdownMetrics();

            var parts = new List<ResultPart>();
            for (int i = 0; i < profile.Rules.Count; i++)
            {
                ProfileRule rule = profile.Rules[i];
                if (rule == null ||
                    !rule.Enabled ||
                    string.IsNullOrWhiteSpace(rule.Id))
                {
                    continue;
                }

                long count = snapshot == null
                    ? 0L
                    : snapshot.GetPrimaryRuleCount(rule.Id);
                if (!ShowZeroRules && count == 0L)
                    continue;

                string label = VanillaTextRuntime.ResolveRuleLabel(rule);
                if (string.IsNullOrWhiteSpace(label))
                    label = string.IsNullOrWhiteSpace(rule.Name) ? rule.Id : rule.Name;
                label = DetailedResultsNativeMerge.CleanResultLabel(label);

                Color color = StatisticsHudRuntimeService.ResolveRuleColor(rule);
                string hex = ColorUtility.ToHtmlStringRGB(color);
                string countText = count.ToString(CultureInfo.InvariantCulture);
                string visible = label + ": " + countText;

                parts.Add(new ResultPart
                {
                    RichText = EscapeRichText(label) + ": <color=#" + hex + ">" +
                        countText + "</color>",
                    VisibleCharacters = visible.Length
                });
            }

            if (parts.Count == 0)
                return new BreakdownMetrics();

            BreakdownMetrics body = JoinParts(parts);
            if (!prefixPlayer || !playerId.HasValue)
                return body;

            string[] lines = body.Text.Split('\n');
            string prefix = "P" +
                (playerId.Value + 1).ToString(CultureInfo.InvariantCulture) +
                "  ";
            lines[0] = prefix + lines[0];
            for (int i = 1; i < lines.Length; i++)
                lines[i] = "    " + lines[i];

            body.Text = string.Join("\n", lines);
            body.MaximumVisibleCharacters += prefix.Length;
            return body;
        }

        private static BreakdownMetrics JoinParts(List<ResultPart> parts)
        {
            int configured = Math.Max(LocalPreferencesPolicy.ResultsItemsPerLineMinimum, Math.Min(LocalPreferencesPolicy.ResultsItemsPerLineMaximum, ItemsPerLine));
            var lines = new List<string>();
            var current = new StringBuilder();
            int currentVisible = 0;
            int currentItems = 0;
            int maxVisible = 0;

            for (int i = 0; i < parts.Count; i++)
            {
                ResultPart part = parts[i];
                int separator = currentItems > 0 ? 5 : 0;
                bool itemLimit = configured > 0 && currentItems >= configured;
                bool autoLimit = configured == 0 &&
                    currentItems > 0 &&
                    currentVisible + separator + part.VisibleCharacters > 78;

                if (itemLimit || autoLimit)
                {
                    lines.Add(current.ToString());
                    maxVisible = Math.Max(maxVisible, currentVisible);
                    current.Length = 0;
                    currentVisible = 0;
                    currentItems = 0;
                    separator = 0;
                }

                if (currentItems > 0)
                    current.Append("     ");
                current.Append(part.RichText);
                currentVisible += separator + part.VisibleCharacters;
                currentItems++;
            }

            if (currentItems > 0)
            {
                lines.Add(current.ToString());
                maxVisible = Math.Max(maxVisible, currentVisible);
            }

            return new BreakdownMetrics
            {
                Text = string.Join("\n", lines.ToArray()),
                LineCount = lines.Count,
                MaximumVisibleCharacters = maxVisible
            };
        }

        private static float CalculateTextScale(BreakdownMetrics breakdown)
        {
            float requested = Math.Max(LocalPreferencesPolicy.ResultsTextScaleMinimum, Math.Min(LocalPreferencesPolicy.ResultsTextScaleMaximum, TextScale));
            if (!AutoFit)
                return requested;

            return ResultsAutoFit.CalculateScale(
                requested,
                Math.Max(LocalPreferencesPolicy.ResultsTextScaleMinimum, Math.Min(requested, MinimumTextScale)),
                Math.Max(1, breakdown.LineCount),
                Math.Max(LocalPreferencesPolicy.ResultsMaximumRowsMinimum, Math.Min(LocalPreferencesPolicy.ResultsMaximumRowsMaximum, MaximumCustomLines)),
                Math.Max(1, breakdown.MaximumVisibleCharacters));
        }

        private static string WrapSize(
            string text,
            float baseFontSize,
            float scale,
            bool appendGuardLine)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            int target = (int)Math.Round(
                Math.Max(5f, Math.Min(200f, baseFontSize * scale)));
            string normalized = text
                .Replace("\r\n", "\n")
                .Replace('\r', '\n');

            var result = new StringBuilder();
            result.Append("<size=");
            result.Append(target.ToString(CultureInfo.InvariantCulture));
            result.Append('>');
            result.Append(normalized);

            if (appendGuardLine)
            {
                result.Append('\n');
                result.Append('\u00A0');
            }

            result.Append("</size>");
            return result.ToString();
        }

        private static float ResolveBaseFontSize(object textComponent)
        {
            try
            {
                object value = HarmonyLib.Traverse.Create(textComponent)
                    .Property("fontSize")
                    .GetValue();
                if (value != null)
                {
                    float parsed = Convert.ToSingle(value, CultureInfo.InvariantCulture);
                    if (parsed > 0f)
                        return parsed;
                }
            }
            catch
            {
            }

            return 24f;
        }
    }
}
