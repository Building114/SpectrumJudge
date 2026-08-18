using SpectrumJudge.Core;
using System;

namespace SpectrumJudge
{
    internal static partial class RuntimeSettingsController
    {
        internal static void SetResultsEnabled(bool value)
        {
            DetailedResultsRewriteService.Enabled = value;
        }

        internal static void SetResultsShowZeroRules(bool value)
        {
            DetailedResultsRewriteService.ShowZeroRules = value;
        }

        internal static void SetResultsFontName(string value)
        {
            DetailedResultsRewriteService.FontName = LocalPreferencesPolicy.NormalizeFontName(value);
            DetailedResultsRewriteService.ReleaseFont();
        }

        internal static void SetResultsNativeMode(DetailedResultsNativeMode value)
        {
            DetailedResultsRewriteService.NativeMode = value;
        }

        internal static void SetResultsTextScale(float value)
        {
            DetailedResultsRewriteService.TextScale = Clamp(value, LocalPreferencesPolicy.ResultsTextScaleMinimum, LocalPreferencesPolicy.ResultsTextScaleMaximum, DetailedResultsRewriteService.TextScale);
            if (DetailedResultsRewriteService.MinimumTextScale > DetailedResultsRewriteService.TextScale)
                DetailedResultsRewriteService.MinimumTextScale = DetailedResultsRewriteService.TextScale;
        }

        internal static void SetResultsLineSpacing(float value)
        {
            DetailedResultsRewriteService.LineSpacing = Clamp(value, LocalPreferencesPolicy.ResultsLineSpacingMinimum, LocalPreferencesPolicy.ResultsLineSpacingMaximum, DetailedResultsRewriteService.LineSpacing);
        }

        internal static void SetResultsOffsetX(float value)
        {
            DetailedResultsRewriteService.OffsetX = Clamp(value, LocalPreferencesPolicy.FreePositionMinimum, LocalPreferencesPolicy.FreePositionMaximum, DetailedResultsRewriteService.OffsetX);
        }

        internal static void SetResultsOffsetY(float value)
        {
            DetailedResultsRewriteService.OffsetY = Clamp(value, LocalPreferencesPolicy.FreePositionMinimum, LocalPreferencesPolicy.FreePositionMaximum, DetailedResultsRewriteService.OffsetY);
        }

        internal static void SetResultsAutoFit(bool value)
        {
            DetailedResultsRewriteService.AutoFit = value;
        }

        internal static void SetResultsAutoPosition(bool value)
        {
            DetailedResultsRewriteService.AutoPosition = value;
        }

        internal static void SetResultsItemsPerLine(int value)
        {
            DetailedResultsRewriteService.ItemsPerLine = Clamp(value, LocalPreferencesPolicy.ResultsItemsPerLineMinimum, LocalPreferencesPolicy.ResultsItemsPerLineMaximum);
        }

        internal static void SetResultsMinimumTextScale(float value)
        {
            DetailedResultsRewriteService.MinimumTextScale = Clamp(
                value,
                LocalPreferencesPolicy.ResultsTextScaleMinimum,
                Math.Max(LocalPreferencesPolicy.ResultsTextScaleMinimum, DetailedResultsRewriteService.TextScale),
                DetailedResultsRewriteService.MinimumTextScale);
        }

        internal static void SetResultsMaximumCustomLines(int value)
        {
            DetailedResultsRewriteService.MaximumCustomLines = Clamp(value, LocalPreferencesPolicy.ResultsMaximumRowsMinimum, LocalPreferencesPolicy.ResultsMaximumRowsMaximum);
        }

        internal static void SetResultsBottomSafeMargin(float value)
        {
            DetailedResultsRewriteService.BottomSafeMargin = Clamp(value, LocalPreferencesPolicy.ResultsBottomSafeMarginMinimum, LocalPreferencesPolicy.ResultsBottomSafeMarginMaximum, DetailedResultsRewriteService.BottomSafeMargin);
        }

        internal static void ResetResultsLayout()
        {
            SetResultsLineSpacing(LocalPreferencesPolicy.DefaultResultsLineSpacing);
            SetResultsOffsetX(LocalPreferencesPolicy.DefaultResultsOffsetX);
            SetResultsOffsetY(LocalPreferencesPolicy.DefaultResultsOffsetY);
            SetResultsBottomSafeMargin(LocalPreferencesPolicy.DefaultResultsBottomSafeMargin);
        }

        internal static void SetReviewModeEnabled(bool value)
        {
            ReviewRuntimeService.SetModeEnabled(value);
        }

        internal static string BuildResultsAutoCoverageSummary()
        {
            return DetailedResultsRewriteService.BuildAutoCoverageSummary();
        }

    }
}
