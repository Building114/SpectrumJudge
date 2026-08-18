namespace SpectrumJudge
{
    internal static class MeterAnimationQualityPolicy
    {
        internal static int GetRefreshRateHz(MeterAnimationQuality quality)
        {
            switch (quality)
            {
                case MeterAnimationQuality.Performance:
                    return 6;
                case MeterAnimationQuality.HighQuality:
                    return 24;
                default:
                    return 12;
            }
        }
    }
}
