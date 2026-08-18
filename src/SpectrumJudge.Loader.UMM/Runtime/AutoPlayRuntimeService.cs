namespace SpectrumJudge
{
    internal static class AutoPlayRuntimeService
    {
        internal static bool ProtectionAndCorrectionEnabled { get; set; } = true;

        internal static bool IsGlobalActive
        {
            get
            {
                try
                {
                    return RDC.auto;
                }
                catch
                {
                    return false;
                }
            }
        }

        internal static bool IsActive =>
            IsGlobalActive || TimingCaptureService.CurrentJudgementIsAutomated;

        internal static bool ShouldProtectCurrentJudgement =>
            ProtectionAndCorrectionEnabled && IsActive;

        internal static bool ShouldCorrectTiming(bool automated) =>
            ProtectionAndCorrectionEnabled && automated;

        internal static bool IsAutomatedSource(object source)
        {
            return IsGlobalActive || GameAccess.IsAutoTile(source);
        }

        internal static bool ObserveHitMargin(HitMargin margin)
        {
            return IsGlobalActive ||
                TimingCaptureService.CurrentJudgementIsAutomated ||
                margin == HitMargin.Auto;
        }
    }
}
