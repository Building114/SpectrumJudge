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
        private static List<string> BuildAutoRemovalLabels(string sourceText)
        {
            var labels = new List<string>();
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null || profile.Rules == null)
                return labels;

            IReadOnlyList<VanillaDetailedResultSlot> removableSlots = DetailedResultsAutoPlanner.GetRemovableSlots(profile.Rules);
            for (int i = 0; i < removableSlots.Count; i++)
            {
                VanillaDetailedResultDefinition definition = VanillaDetailedResultsCatalog.Find(removableSlots[i]);
                if (definition != null)
                    AddKnownMarginLabels(labels, definition.Margin);
            }

            IReadOnlyList<string> inferredLabels = DetailedResultsAutoPlanner.GetInferredRemovalLabels(profile.Rules, sourceText);
            for (int i = 0; i < inferredLabels.Count; i++)
                AddLabel(labels, inferredLabels[i]);

            return labels;
        }

        private static List<string> BuildReplaceTimingRemovalLabels(string sourceText)
        {
            List<string> labels = BuildVanillaLabels(AllTimingMargins);
            IDictionary<VanillaDetailedResultSlot, string> inferred = DetailedResultsNativeMerge.InferVanillaTimingLabels(sourceText);
            foreach (KeyValuePair<VanillaDetailedResultSlot, string> pair in inferred)
                AddLabel(labels, pair.Value);
            return labels;
        }

        private static void AddKnownMarginLabels(List<string> labels, string hitMargin)
        {
            AddLabel(labels, VanillaTextRuntime.Resolve(hitMargin, null));
            AddLabel(labels, VanillaJudgementText.CanonicalEnglish(hitMargin));
            AddDetailedResultsAliases(labels, hitMargin);
        }

        private static List<string> BuildVanillaLabels(string[] hitMargins)
        {
            var labels = new List<string>();
            if (hitMargins == null)
                return labels;

            for (int i = 0; i < hitMargins.Length; i++)
            {
                string hitMargin = hitMargins[i];
                AddKnownMarginLabels(labels, hitMargin);
            }
            return labels;
        }

        private static void AddLabel(List<string> labels, string value)
        {
            if (labels == null || string.IsNullOrWhiteSpace(value))
                return;
            if (!labels.Contains(value))
                labels.Add(value);
        }

        private static void AddDetailedResultsAliases(List<string> labels, string hitMargin)
        {
            if (string.IsNullOrWhiteSpace(hitMargin))
                return;

            switch (hitMargin.Trim())
            {
                case "TooEarly": AddLabel(labels, "Early!!");
                    AddLabel(labels, "Too Early");
                    AddLabel(labels, "提前");
                    AddLabel(labels, "太早");
                    break;
                case "Early": AddLabel(labels, "Early!");
                    AddLabel(labels, "Early");
                    AddLabel(labels, "太快");
                    break;
                case "EPerfect": AddLabel(labels, "EPerfect!");
                    AddLabel(labels, "Early Perfect");
                    AddLabel(labels, "早完美");
                    AddLabel(labels, "稍快");
                    break;
                case "Perfect": AddLabel(labels, "Perfect!");
                    AddLabel(labels, "Perfect");
                    AddLabel(labels, "完美");
                    break;
                case "LPerfect": AddLabel(labels, "LPerfect!");
                    AddLabel(labels, "Late Perfect");
                    AddLabel(labels, "晚完美");
                    AddLabel(labels, "稍慢");
                    break;
                case "Late": AddLabel(labels, "Late!");
                    AddLabel(labels, "Late");
                    AddLabel(labels, "太慢");
                    AddLabel(labels, "延后");
                    AddLabel(labels, "延迟");
                    break;
                case "TooLate": AddLabel(labels, "Late!!");
                    AddLabel(labels, "Too Late");
                    AddLabel(labels, "太晚");
                    break;
            }
        }

        private static string GetSlotDisplayName(VanillaDetailedResultSlot slot)
        {
            switch (slot)
            {
                case VanillaDetailedResultSlot.EPerfect: return I18n.T("results.slightly_early");
                case VanillaDetailedResultSlot.Perfect: return I18n.T("results.perfect");
                case VanillaDetailedResultSlot.LPerfect: return I18n.T("results.slightly_late");
                case VanillaDetailedResultSlot.TooEarly: return I18n.T("results.early");
                case VanillaDetailedResultSlot.Early: return I18n.T("results.too_early");
                case VanillaDetailedResultSlot.Late: return I18n.T("results.too_late");
                default: return slot.ToString();
            }
        }

        private static string FormatSlotRange(VanillaDetailedResultDefinition definition)
        {
            if (definition == null)
                return string.Empty;
            if (!definition.HasFiniteRange)
                return "<-60°";

            string left = definition.IncludeMinimum ? "[" : "(";
            string right = definition.IncludeMaximum ? "]" : ")";
            return left + definition.Minimum.ToString("+0;-0;0", CultureInfo.InvariantCulture) +
                "," + definition.Maximum.ToString("+0;-0;0", CultureInfo.InvariantCulture) + right + "°";
        }

        private static string EscapeRichText(string text)
        {
            return (text ?? string.Empty).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }
    }
}
