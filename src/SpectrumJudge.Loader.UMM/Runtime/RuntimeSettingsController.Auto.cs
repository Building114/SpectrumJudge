namespace SpectrumJudge
{
    internal static partial class RuntimeSettingsController
    {
        internal static void SetAutoProtectionAndCorrectionEnabled(bool value)
        {
            AutoPlayRuntimeService.ProtectionAndCorrectionEnabled = value;
        }
    }
}
