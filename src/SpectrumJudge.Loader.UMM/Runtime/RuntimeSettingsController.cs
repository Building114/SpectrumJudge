using System;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    /// <summary>
    /// Single mutation boundary for local runtime preferences.
    /// UI and persistence code should not write service settings directly.
    /// Side effects such as restoring game-owned visuals, releasing fonts and
    /// rebuilding meter resources belong here so every settings entry point
    /// observes the same behavior.
    /// </summary>
    internal static partial class RuntimeSettingsController
    {
        internal static bool DisplayEnabled => DisplayRewriteService.Enabled;
        internal static bool WriteText => DisplayRewriteService.WriteText;
        internal static bool WriteColor => DisplayRewriteService.WriteColor;
        internal static DisplayWriteStrategy DisplayStrategy => DisplayRewriteService.Strategy;
        internal static int DisplayReadDelayFrames => DisplayRewriteService.ReadDelayFrames;

        internal static bool MeterEnabled => ProceduralMeterService.Enabled;
        internal static MeterShapeMode MeterShape => ProceduralMeterService.ShapeMode;
        internal static MeterAnimationQuality MeterAnimationQuality => ProceduralMeterService.AnimationQuality;
        internal static CurvedAntialiasingMode CurvedAntialiasing => ProceduralMeterService.CurvedAntialiasing;
        internal static float CenterMarkerWidth => ProceduralMeterService.CenterMarkerWidth;
        internal static float CenterMarkerLength => ProceduralMeterService.CenterMarkerLength;
        internal static float CenterMarkerRadius => ProceduralMeterService.CenterMarkerRadius;
        internal static float CenterMarkerAlpha => ProceduralMeterService.CenterMarkerAlpha;
        internal static bool MeterEdgeCapsEnabled => ProceduralMeterService.EdgeCapsEnabled;
        internal static string MeterEdgeCapsFallbackColor => ProceduralMeterService.EdgeCapsFallbackColor;
        internal static bool AutoProtectionAndCorrectionEnabled => AutoPlayRuntimeService.ProtectionAndCorrectionEnabled;
        internal static bool PreserveJudgementsOnCheckpointRespawn { get; private set; } =
            LocalPreferencesPolicy.DefaultPreserveJudgementsOnCheckpointRespawn;

        internal static bool StatisticsHudEnabled => StatisticsHudRuntimeService.Enabled;
        internal static int StatisticsHudFontSize => StatisticsHudRuntimeService.FontSize;
        internal static int StatisticsHudMinimumFontSize => StatisticsHudRuntimeService.MinimumFontSize;
        internal static bool StatisticsHudAutoFit => StatisticsHudRuntimeService.AutoFit;
        internal static int StatisticsHudMaximumRows => StatisticsHudRuntimeService.MaximumRows;
        internal static float StatisticsHudSpacing => StatisticsHudRuntimeService.Spacing;
        internal static float StatisticsHudOffsetX => StatisticsHudRuntimeService.OffsetX;
        internal static float StatisticsHudOffsetY => StatisticsHudRuntimeService.OffsetY;
        internal static float StatisticsHudAlpha => StatisticsHudRuntimeService.Alpha;
        internal static float StatisticsHudMaxWidthRatio => StatisticsHudRuntimeService.MaxWidthRatio;
        internal static float StatisticsHudRowSpacing => StatisticsHudRuntimeService.RowSpacing;
        internal static bool StatisticsHudShowPlayerLabels => StatisticsHudRuntimeService.ShowPlayerLabels;
        internal static bool StatisticsHudShowZeroCounts => StatisticsHudRuntimeService.ShowZeroCounts;
        internal static string StatisticsHudFontName => StatisticsHudRuntimeService.FontName;
        internal static StatisticsHudHorizontalAnchor StatisticsHudHorizontalAnchor => StatisticsHudRuntimeService.HorizontalAnchor;
        internal static bool OverlayShadowEnabled => StatisticsHudRuntimeService.ShadowEnabled;
        internal static float OverlayShadowAlpha => StatisticsHudRuntimeService.ShadowAlpha;
        internal static float OverlayShadowOffsetX => StatisticsHudRuntimeService.ShadowOffsetX;
        internal static float OverlayShadowOffsetY => StatisticsHudRuntimeService.ShadowOffsetY;
        internal static int StatisticsHudLayerOffset => StatisticsHudRuntimeService.LayerOffset;

        internal static bool ResultsEnabled => DetailedResultsRewriteService.Enabled;
        internal static int ResultsItemsPerLine => DetailedResultsRewriteService.ItemsPerLine;
        internal static DetailedResultsNativeMode ResultsNativeMode => DetailedResultsRewriteService.NativeMode;
        internal static float ResultsTextScale => DetailedResultsRewriteService.TextScale;
        internal static bool ResultsAutoFit => DetailedResultsRewriteService.AutoFit;
        internal static float ResultsMinimumTextScale => DetailedResultsRewriteService.MinimumTextScale;
        internal static int ResultsMaximumCustomLines => DetailedResultsRewriteService.MaximumCustomLines;
        internal static bool ResultsShowZeroRules => DetailedResultsRewriteService.ShowZeroRules;
        internal static bool ResultsAutoPosition => DetailedResultsRewriteService.AutoPosition;
        internal static float ResultsBottomSafeMargin => DetailedResultsRewriteService.BottomSafeMargin;
        internal static float ResultsLineSpacing => DetailedResultsRewriteService.LineSpacing;
        internal static float ResultsOffsetX => DetailedResultsRewriteService.OffsetX;
        internal static float ResultsOffsetY => DetailedResultsRewriteService.OffsetY;
        internal static string ResultsFontName => DetailedResultsRewriteService.FontName;

        internal static bool ReviewModeEnabled => ReviewRuntimeService.ModeEnabled;

        private static int Clamp(int value, int minimum, int maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }

        private static float Clamp(
            float value,
            float minimum,
            float maximum,
            float fallback)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                value = fallback;
            return Math.Max(minimum, Math.Min(maximum, value));
        }
    }
}
