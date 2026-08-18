using System;

namespace SpectrumJudge.Core
{
    public static class JudgementPairingScore
    {
        public const int NoMatch = int.MinValue;

        public static int Score(
            long showSequenceId,
            int showPlayerId,
            int showFrame,
            string showVanillaHitMargin,
            long resolvedSequenceId,
            int resolvedPlayerId,
            int resolvedFrame,
            string resolvedVanillaHitMargin,
            int maxFrameDistance = 8)
        {
            if (showSequenceId > 0 && resolvedSequenceId > 0)
            {
                return showSequenceId == resolvedSequenceId
                    ? 100000
                    : NoMatch;
            }

            int distance = Math.Abs(resolvedFrame - showFrame);
            if (distance > Math.Max(0, maxFrameDistance))
                return NoMatch;

            bool showPlayerKnown = showPlayerId >= 0;
            bool resolvedPlayerKnown = resolvedPlayerId >= 0;

            if (showPlayerKnown &&
                resolvedPlayerKnown &&
                showPlayerId != resolvedPlayerId)
            {
                return NoMatch;
            }

            if (!string.IsNullOrEmpty(showVanillaHitMargin) &&
                !string.IsNullOrEmpty(resolvedVanillaHitMargin) &&
                !string.Equals(
                    showVanillaHitMargin,
                    resolvedVanillaHitMargin,
                    StringComparison.OrdinalIgnoreCase))
            {
                return NoMatch;
            }

            int score = 100 - distance;

            if (showPlayerKnown &&
                resolvedPlayerKnown &&
                showPlayerId == resolvedPlayerId)
            {
                score += 1000;
            }

            if (!string.IsNullOrEmpty(showVanillaHitMargin) &&
                !string.IsNullOrEmpty(resolvedVanillaHitMargin))
            {
                score += 100;
            }

            return score;
        }
    }
}
