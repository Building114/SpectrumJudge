using System;

namespace SpectrumJudge
{
    internal static partial class RuntimeSettingsController
    {
        internal static void SetStatisticsHudEnabled(bool value)
        {
            StatisticsHudRuntimeService.Enabled = value;
            if (!value)
                StatisticsHudRuntimeService.Hide();
        }

        internal static void SetStatisticsHudShowZeroCounts(bool value)
        {
            StatisticsHudRuntimeService.ShowZeroCounts = value;
        }

        internal static void SetStatisticsHudFontName(string value)
        {
            StatisticsHudRuntimeService.FontName = LocalPreferencesPolicy.NormalizeFontName(value);
            StatisticsHudRuntimeService.ReleaseFont();
        }

        internal static void SetStatisticsHudFontSize(int value)
        {
            StatisticsHudRuntimeService.FontSize = Clamp(value, LocalPreferencesPolicy.StatisticsHudFontSizeMinimum, LocalPreferencesPolicy.StatisticsHudFontSizeMaximum);
            if (StatisticsHudRuntimeService.MinimumFontSize > StatisticsHudRuntimeService.FontSize)
                StatisticsHudRuntimeService.MinimumFontSize = StatisticsHudRuntimeService.FontSize;
        }

        internal static void SetStatisticsHudHorizontalAnchor(StatisticsHudHorizontalAnchor value)
        {
            StatisticsHudRuntimeService.HorizontalAnchor = value;
        }

        internal static void SetStatisticsHudOffsetX(float value)
        {
            StatisticsHudRuntimeService.OffsetX = Clamp(value, LocalPreferencesPolicy.FreePositionMinimum, LocalPreferencesPolicy.FreePositionMaximum, StatisticsHudRuntimeService.OffsetX);
        }

        internal static void SetStatisticsHudOffsetY(float value)
        {
            StatisticsHudRuntimeService.OffsetY = Clamp(value, LocalPreferencesPolicy.FreePositionMinimum, LocalPreferencesPolicy.FreePositionMaximum, StatisticsHudRuntimeService.OffsetY);
        }

        internal static void SetOverlayShadowEnabled(bool value)
        {
            StatisticsHudRuntimeService.ShadowEnabled = value;
            ReviewOverlayRenderer.ShadowEnabled = value;
        }

        internal static void SetOverlayShadowAlpha(float value)
        {
            float next = Clamp(value, LocalPreferencesPolicy.UnitIntervalMinimum, LocalPreferencesPolicy.UnitIntervalMaximum, StatisticsHudRuntimeService.ShadowAlpha);
            StatisticsHudRuntimeService.ShadowAlpha = next;
            ReviewOverlayRenderer.ShadowAlpha = next;
        }

        internal static void SetOverlayShadowOffsetX(float value)
        {
            float next = Clamp(value, LocalPreferencesPolicy.OverlayShadowOffsetMinimum, LocalPreferencesPolicy.OverlayShadowOffsetMaximum, StatisticsHudRuntimeService.ShadowOffsetX);
            StatisticsHudRuntimeService.ShadowOffsetX = next;
            ReviewOverlayRenderer.ShadowOffsetX = next;
        }

        internal static void SetOverlayShadowOffsetY(float value)
        {
            float next = Clamp(value, LocalPreferencesPolicy.OverlayShadowOffsetMinimum, LocalPreferencesPolicy.OverlayShadowOffsetMaximum, StatisticsHudRuntimeService.ShadowOffsetY);
            StatisticsHudRuntimeService.ShadowOffsetY = next;
            ReviewOverlayRenderer.ShadowOffsetY = next;
        }

        internal static void SetStatisticsHudLayerOffset(int value)
        {
            StatisticsHudRuntimeService.LayerOffset = Clamp(value, LocalPreferencesPolicy.StatisticsHudLayerOffsetMinimum, LocalPreferencesPolicy.StatisticsHudLayerOffsetMaximum);
        }

        internal static void SetStatisticsHudAutoFit(bool value)
        {
            StatisticsHudRuntimeService.AutoFit = value;
        }

        internal static void SetStatisticsHudMinimumFontSize(int value)
        {
            StatisticsHudRuntimeService.MinimumFontSize = Clamp(
                value,
                LocalPreferencesPolicy.StatisticsHudMinimumFontSizeMinimum,
                Math.Max(LocalPreferencesPolicy.StatisticsHudMinimumFontSizeMinimum, StatisticsHudRuntimeService.FontSize));
        }

        internal static void SetStatisticsHudMaximumRows(int value)
        {
            StatisticsHudRuntimeService.MaximumRows = Clamp(value, LocalPreferencesPolicy.StatisticsHudMaximumRowsMinimum, LocalPreferencesPolicy.StatisticsHudMaximumRowsMaximum);
        }

        internal static void SetStatisticsHudSpacing(float value)
        {
            StatisticsHudRuntimeService.Spacing = Clamp(value, LocalPreferencesPolicy.StatisticsHudSpacingMinimum, LocalPreferencesPolicy.StatisticsHudSpacingMaximum, StatisticsHudRuntimeService.Spacing);
        }

        internal static void SetStatisticsHudRowSpacing(float value)
        {
            StatisticsHudRuntimeService.RowSpacing = Clamp(value, LocalPreferencesPolicy.StatisticsHudRowSpacingMinimum, LocalPreferencesPolicy.StatisticsHudRowSpacingMaximum, StatisticsHudRuntimeService.RowSpacing);
        }

        internal static void SetStatisticsHudAlpha(float value)
        {
            StatisticsHudRuntimeService.Alpha = Clamp(value, LocalPreferencesPolicy.UnitIntervalMinimum, LocalPreferencesPolicy.UnitIntervalMaximum, StatisticsHudRuntimeService.Alpha);
        }

        internal static void SetStatisticsHudMaxWidthRatio(float value)
        {
            StatisticsHudRuntimeService.MaxWidthRatio = Clamp(value, LocalPreferencesPolicy.StatisticsHudMaxWidthRatioMinimum, LocalPreferencesPolicy.StatisticsHudMaxWidthRatioMaximum, StatisticsHudRuntimeService.MaxWidthRatio);
        }

        internal static void SetStatisticsHudShowPlayerLabels(bool value)
        {
            StatisticsHudRuntimeService.ShowPlayerLabels = value;
        }

        internal static void ResetStatisticsHudLayout()
        {
            SetStatisticsHudFontSize(LocalPreferencesPolicy.DefaultStatisticsHudFontSize);
            SetStatisticsHudHorizontalAnchor(
                LocalPreferencesPolicy.DefaultStatisticsHudHorizontalAnchor);
            SetStatisticsHudOffsetX(LocalPreferencesPolicy.DefaultStatisticsHudOffsetX);
            SetStatisticsHudOffsetY(LocalPreferencesPolicy.DefaultStatisticsHudOffsetY);
            SetStatisticsHudAutoFit(LocalPreferencesPolicy.DefaultStatisticsHudAutoFit);
            SetStatisticsHudMinimumFontSize(LocalPreferencesPolicy.DefaultStatisticsHudMinFontSize);
            SetStatisticsHudMaximumRows(LocalPreferencesPolicy.DefaultStatisticsHudMaxRows);
            SetStatisticsHudSpacing(LocalPreferencesPolicy.DefaultStatisticsHudSpacing);
            SetStatisticsHudRowSpacing(LocalPreferencesPolicy.DefaultStatisticsHudRowSpacing);
            SetStatisticsHudAlpha(LocalPreferencesPolicy.DefaultStatisticsHudAlpha);
            SetStatisticsHudMaxWidthRatio(LocalPreferencesPolicy.DefaultStatisticsHudMaxWidthRatio);
            SetStatisticsHudShowPlayerLabels(LocalPreferencesPolicy.DefaultStatisticsHudShowPlayerLabels);
            SetStatisticsHudLayerOffset(LocalPreferencesPolicy.DefaultStatisticsHudLayerOffset);
        }

    }
}
