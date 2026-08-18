using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public static class DetailedResultsTextLayout
    {
        public static string ReplaceLeadingLines(
            string original,
            string replacement,
            int leadingLineCount)
        {
            if (leadingLineCount < 0)
                throw new ArgumentOutOfRangeException(nameof(leadingLineCount));

            string newline = DetectNewline(original);
            string[] originalLines = SplitLines(original);
            string[] replacementLines = SplitLines(replacement);

            var result = new List<string>(
                replacementLines.Length + originalLines.Length);

            for (int i = 0; i < replacementLines.Length; i++)
                result.Add(replacementLines[i]);

            int keepFrom = Math.Min(leadingLineCount, originalLines.Length);
            for (int i = keepFrom; i < originalLines.Length; i++)
                result.Add(originalLines[i]);

            return string.Join(newline, result.ToArray());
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
