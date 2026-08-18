using System;

namespace SpectrumJudge.Core
{
    public static class ResultsAutoFit
    {
        public static float CalculateScale(
            float requestedScale,
            float minimumScale,
            int lineCount,
            int maximumLines,
            int maximumVisibleCharacters,
            int charactersPerLineAtFullScale = 78)
        {
            float requested = Clamp(requestedScale, 0.10f, 2.00f);
            float minimum = Clamp(minimumScale, 0.10f, requested);
            int lines = Math.Max(1, lineCount);
            int maxLines = Math.Max(1, maximumLines);
            int maxChars = Math.Max(1, maximumVisibleCharacters);
            int charCapacity = Math.Max(8, charactersPerLineAtFullScale);

            float byLines = lines <= maxLines
                ? requested
                : requested * ((float)maxLines / lines);
            float byWidth = maxChars <= charCapacity
                ? requested
                : requested * ((float)charCapacity / maxChars);

            return Clamp(Math.Min(byLines, byWidth), minimum, requested);
        }

        private static float Clamp(float value, float minimum, float maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }
    }
}
