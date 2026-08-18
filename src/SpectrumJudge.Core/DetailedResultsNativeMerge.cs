using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SpectrumJudge.Core
{
    public enum DetailedResultsNativeMode
    {
        Auto = 0,
        PreserveAll = 1,
        ReplaceTiming = 2,
        ReplaceAll = 3
    }

    public static class DetailedResultsNativeMerge
    {
        private static readonly Regex RichTagRegex =
            new Regex("<[^>]+>", RegexOptions.Compiled);

        private static readonly Regex SegmentSplitRegex =
            new Regex("(?:\\t+| {2,})", RegexOptions.Compiled);

        public static string Merge(
            string original,
            string replacement,
            int leadingLineCount,
            DetailedResultsNativeMode mode,
            IEnumerable<string> innerTimingLabels,
            IEnumerable<string> allTimingLabels)
        {
            if (leadingLineCount < 0)
                throw new ArgumentOutOfRangeException(nameof(leadingLineCount));

            string newline = DetectNewline(original);
            string[] replacementLines = SplitLines(replacement);
            var result = new List<string>();

            for (int i = 0; i < replacementLines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(replacementLines[i]))
                    result.Add(replacementLines[i]);
            }

            string filtered = FilterOriginal(
                original,
                leadingLineCount,
                mode,
                innerTimingLabels,
                allTimingLabels);
            string[] filteredLines = SplitLines(filtered);
            for (int i = 0; i < filteredLines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(filteredLines[i]))
                    result.Add(filteredLines[i]);
            }

            return string.Join(newline, result.ToArray());
        }

        public static string FilterOriginal(
            string original,
            int leadingLineCount,
            DetailedResultsNativeMode mode,
            IEnumerable<string> innerTimingLabels,
            IEnumerable<string> allTimingLabels)
        {
            if (leadingLineCount < 0)
                throw new ArgumentOutOfRangeException(nameof(leadingLineCount));

            if (string.IsNullOrEmpty(original))
                return string.Empty;
            if (mode == DetailedResultsNativeMode.PreserveAll)
                return original;
            if (mode == DetailedResultsNativeMode.ReplaceAll)
                return string.Empty;

            string newline = DetectNewline(original);
            string[] originalLines = SplitLines(original);
            var result = new List<string>();
            var inner = BuildNormalizedSet(innerTimingLabels);
            var all = BuildNormalizedSet(allTimingLabels);
            int leading = Math.Min(leadingLineCount, originalLines.Length);

            if (mode == DetailedResultsNativeMode.Auto ||
                mode == DetailedResultsNativeMode.ReplaceTiming)
            {
                for (int i = 0; i < originalLines.Length; i++)
                {
                    string kept = FilterLine(
                        originalLines[i],
                        mode,
                        inner,
                        all);
                    if (!string.IsNullOrWhiteSpace(kept))
                        result.Add(kept);
                }
            }
            else
            {
                for (int i = 0; i < leading; i++)
                {
                    string kept = FilterLine(
                        originalLines[i],
                        mode,
                        inner,
                        all);
                    if (!string.IsNullOrWhiteSpace(kept))
                        result.Add(kept);
                }

                for (int i = leading; i < originalLines.Length; i++)
                    result.Add(originalLines[i]);
            }

            return string.Join(newline, result.ToArray());
        }


        public static IDictionary<VanillaDetailedResultSlot, string> InferVanillaTimingLabels(
            string original)
        {
            var result =
                new Dictionary<VanillaDetailedResultSlot, string>();
            string[] lines = SplitLines(original);
            var triplets = new List<string[]>();

            for (int i = 0; i < lines.Length && triplets.Count < 2; i++)
            {
                string[] labels;
                if (TryExtractResultTriplet(lines[i], out labels))
                    triplets.Add(labels);
            }

            if (triplets.Count < 2)
                return result;

            result[VanillaDetailedResultSlot.EPerfect] = triplets[0][0];
            result[VanillaDetailedResultSlot.Perfect] = triplets[0][1];
            result[VanillaDetailedResultSlot.LPerfect] = triplets[0][2];
            result[VanillaDetailedResultSlot.TooEarly] = triplets[1][0];
            result[VanillaDetailedResultSlot.Early] = triplets[1][1];
            result[VanillaDetailedResultSlot.Late] = triplets[1][2];
            return result;
        }

        private static bool TryExtractResultTriplet(
            string line,
            out string[] labels)
        {
            labels = Array.Empty<string>();
            if (string.IsNullOrWhiteSpace(line))
                return false;

            string[] segments = SegmentSplitRegex.Split(line);
            var parsed = new List<string>();
            for (int i = 0; i < segments.Length; i++)
            {
                string segment = segments[i];
                if (string.IsNullOrWhiteSpace(segment))
                    continue;

                string label = ExtractLabel(segment);
                if (string.IsNullOrEmpty(label) || !HasNumericValue(segment))
                    return false;
                parsed.Add(label);
            }

            if (parsed.Count != 3)
                return false;

            labels = parsed.ToArray();
            return true;
        }

        private static bool HasNumericValue(string segment)
        {
            string plain = StripRichText(segment);
            int colon = plain.IndexOf(':');
            int chineseColon = plain.IndexOf('：');
            int split = -1;
            if (colon >= 0 && chineseColon >= 0)
                split = Math.Min(colon, chineseColon);
            else if (colon >= 0)
                split = colon;
            else if (chineseColon >= 0)
                split = chineseColon;

            if (split < 0 || split >= plain.Length - 1)
                return false;

            for (int i = split + 1; i < plain.Length; i++)
            {
                if (char.IsDigit(plain[i]))
                    return true;
            }
            return false;
        }

        public static string CleanResultLabel(string value)
        {
            string text = StripRichText(value).Trim();
            while (text.Length > 0)
            {
                char tail = text[text.Length - 1];
                if (tail != '!' && tail != '！')
                    break;
                text = text.Substring(0, text.Length - 1).TrimEnd();
            }
            return text;
        }

        public static string NormalizeLabel(string value)
        {
            string text = StripRichText(value).Trim();
            return text.Replace(" ", string.Empty)
                .Replace("\u00a0", string.Empty)
                .Replace("！", "!")
                .Trim()
                .ToLowerInvariant();
        }

        private static string FilterLine(
            string line,
            DetailedResultsNativeMode mode,
            HashSet<string> inner,
            HashSet<string> all)
        {
            if (string.IsNullOrWhiteSpace(line))
                return line ?? string.Empty;

            string[] segments = SegmentSplitRegex.Split(line);
            if (segments.Length <= 1)
                return ShouldRemoveSegment(line, mode, inner, all)
                    ? string.Empty
                    : line;

            var kept = new List<string>();
            for (int i = 0; i < segments.Length; i++)
            {
                string segment = segments[i];
                if (string.IsNullOrWhiteSpace(segment))
                    continue;
                if (!ShouldRemoveSegment(segment, mode, inner, all))
                    kept.Add(segment.Trim());
            }

            return string.Join("     ", kept.ToArray());
        }

        private static bool ShouldRemoveSegment(
            string segment,
            DetailedResultsNativeMode mode,
            HashSet<string> inner,
            HashSet<string> all)
        {
            string label = ExtractLabel(segment);
            if (string.IsNullOrEmpty(label))
                return false;

            string normalized = NormalizeLabel(label);
            if (mode == DetailedResultsNativeMode.ReplaceTiming ||
                mode == DetailedResultsNativeMode.Auto)
            {
                return all.Contains(normalized);
            }
            return false;
        }

        private static string ExtractLabel(string segment)
        {
            if (string.IsNullOrWhiteSpace(segment))
                return string.Empty;

            string plain = StripRichText(segment);
            int colon = plain.IndexOf(':');
            int chineseColon = plain.IndexOf('：');
            int split = -1;
            if (colon >= 0 && chineseColon >= 0)
                split = Math.Min(colon, chineseColon);
            else if (colon >= 0)
                split = colon;
            else if (chineseColon >= 0)
                split = chineseColon;

            if (split <= 0)
                return string.Empty;
            return plain.Substring(0, split).Trim();
        }

        private static HashSet<string> BuildNormalizedSet(IEnumerable<string> values)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (values == null)
                return result;

            foreach (string value in values)
            {
                AddNormalized(result, value);
                AddNormalized(result, CleanResultLabel(value));
            }
            return result;
        }

        private static void AddNormalized(HashSet<string> target, string value)
        {
            string normalized = NormalizeLabel(value);
            if (!string.IsNullOrEmpty(normalized))
                target.Add(normalized);
        }

        private static string StripRichText(string value)
        {
            return RichTagRegex.Replace(value ?? string.Empty, string.Empty);
        }

        private static string[] SplitLines(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            return text
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split(new[] { '\n' }, StringSplitOptions.None);
        }

        private static string DetectNewline(string text)
        {
            if (!string.IsNullOrEmpty(text) &&
                text.IndexOf("\r\n", StringComparison.Ordinal) >= 0)
            {
                return "\r\n";
            }
            return "\n";
        }
    }
}
