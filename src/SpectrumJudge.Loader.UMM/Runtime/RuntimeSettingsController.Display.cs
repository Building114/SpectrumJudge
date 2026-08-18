namespace SpectrumJudge
{
    internal static partial class RuntimeSettingsController
    {
        internal static void SetDisplayEnabled(bool value)
        {
            if (DisplayRewriteService.Enabled == value)
                return;

            DisplayRewriteService.Enabled = value;
            if (value)
                return;

            DisplayRewriteService.CancelPendingWrites();
            DisplayRewriteService.RestoreOriginalVisuals();
        }

        internal static void SetWriteText(bool value)
        {
            if (DisplayRewriteService.WriteText == value)
                return;

            DisplayRewriteService.WriteText = value;
            if (value)
                return;

            DisplayRewriteService.RestoreOriginalText();
            if (!DisplayRewriteService.WriteColor)
                DisplayRewriteService.CancelPendingWrites();
        }

        internal static void SetWriteColor(bool value)
        {
            if (DisplayRewriteService.WriteColor == value)
                return;

            DisplayRewriteService.WriteColor = value;
            if (value)
                return;

            DisplayRewriteService.RestoreOriginalColor();
            if (!DisplayRewriteService.WriteText)
                DisplayRewriteService.CancelPendingWrites();
        }

        internal static void SetDisplayStrategy(DisplayWriteStrategy value)
        {
            DisplayRewriteService.Strategy = value;
        }

        internal static void SetDisplayReadDelayFrames(int value)
        {
            DisplayRewriteService.ReadDelayFrames = Clamp(value, LocalPreferencesPolicy.ReadDelayFramesMinimum, LocalPreferencesPolicy.ReadDelayFramesMaximum);
        }
    }
}
