using System;

namespace SpectrumJudge
{
    internal static class DisplayWriteStrategyPolicy
    {
        internal static int GetWriteCount(DisplayWriteStrategy strategy)
        {
            return strategy == DisplayWriteStrategy.Persistent
                ? 5
                : 2;
        }

        internal static int GetFrameOffset(
            DisplayWriteStrategy strategy,
            int index)
        {
            int count = GetWriteCount(strategy);
            if (index < 0 || index >= count)
                throw new ArgumentOutOfRangeException(nameof(index));

            switch (strategy)
            {
                case DisplayWriteStrategy.SlightlyLate:
                    return index + 1;
                case DisplayWriteStrategy.Delayed:
                    return index + 2;
                default:
                    return index;
            }
        }

        internal static int GetEffectiveFrameOffset(
            DisplayWriteStrategy strategy,
            int index,
            int additionalDelayFrames)
        {
            return Math.Max(0, additionalDelayFrames) +
                GetFrameOffset(strategy, index);
        }
    }
}
