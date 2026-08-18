namespace SpectrumJudge
{
    internal static class RuntimePreferencesApplier
    {
        internal static void Apply(LocalPreferencesData data)
        {
            RuntimeSettingsController.Apply(data);
        }

        internal static LocalPreferencesData Capture(
            string reviewHoldKey,
            string reviewToggleKey)
        {
            return RuntimeSettingsController.Capture(
                reviewHoldKey,
                reviewToggleKey);
        }
    }
}
