using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static partial class RuntimeSettingsController
    {
        internal static void Apply(LocalPreferencesData data)
        {
            if (data == null)
                return;

            DisplayWriteStrategy strategy =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.DisplayStrategy,
                    LocalPreferencesPolicy.DefaultDisplayStrategy);
            MeterShapeMode shape =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.MeterShape,
                    LocalPreferencesPolicy.DefaultMeterShape);
            MeterAnimationQuality animationQuality =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.MeterAnimationQuality,
                    LocalPreferencesPolicy.DefaultMeterAnimationQuality);
            CurvedAntialiasingMode curvedAa =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.CurvedAntialiasing,
                    LocalPreferencesPolicy.DefaultCurvedAntialiasing);
            StatisticsHudHorizontalAnchor counterAnchor =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.StatisticsHudHorizontalAnchor,
                    LocalPreferencesPolicy.DefaultStatisticsHudHorizontalAnchor);
            UiLanguage uiLanguage =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.UiLanguage,
                    LocalPreferencesPolicy.DefaultUiLanguage);
            I18n.SetLanguage(uiLanguage);

            DetailedResultsNativeMode resultsNativeMode =
                LocalPreferencesPolicy.ParseDefinedEnumOrDefault(
                    data.ResultsNativeMode,
                    LocalPreferencesPolicy.DefaultResultsNativeMode);

            SetDisplayEnabled(data.DisplayEnabled);
            SetWriteText(data.WriteText);
            SetWriteColor(data.WriteColor);
            SetDisplayStrategy(strategy);
            SetDisplayReadDelayFrames(data.ReadDelayFrames);

            SetMeterEnabled(data.MeterEnabled);
            SetMeterShape(shape);
            SetMeterAnimationQuality(animationQuality);
            SetCurvedAntialiasing(curvedAa);
            SetCenterMarkerWidth(data.CenterMarkerWidth ?? LocalPreferencesPolicy.DefaultCenterMarkerWidth);
            SetCenterMarkerLength(data.CenterMarkerLength ?? LocalPreferencesPolicy.DefaultCenterMarkerLength);
            SetCenterMarkerRadius(data.CenterMarkerRadius ?? LocalPreferencesPolicy.DefaultCenterMarkerRadius);
            SetCenterMarkerAlpha(data.CenterMarkerAlpha ?? LocalPreferencesPolicy.DefaultCenterMarkerAlpha);
            SetMeterEdgeCapsEnabled(data.MeterEdgeCapsEnabled ?? LocalPreferencesPolicy.DefaultMeterEdgeCapsEnabled);
            SetMeterEdgeCapsFallbackColor(data.MeterEdgeCapsColor ?? LocalPreferencesPolicy.DefaultMeterEdgeCapsColor);
            SetAutoProtectionAndCorrectionEnabled(data.AutoProtectionAndCorrectionEnabled ?? LocalPreferencesPolicy.DefaultAutoProtectionAndCorrectionEnabled);
            SetPreserveJudgementsOnCheckpointRespawn(data.PreserveJudgementsOnCheckpointRespawn ?? LocalPreferencesPolicy.DefaultPreserveJudgementsOnCheckpointRespawn);
            InvalidateMeter();

            SetStatisticsHudEnabled(data.StatisticsHudEnabled ?? LocalPreferencesPolicy.DefaultStatisticsHudEnabled);
            SetStatisticsHudFontSize(data.StatisticsHudFontSize ?? LocalPreferencesPolicy.DefaultStatisticsHudFontSize);
            SetStatisticsHudSpacing(data.StatisticsHudSpacing ?? LocalPreferencesPolicy.DefaultStatisticsHudSpacing);
            SetStatisticsHudOffsetX(data.StatisticsHudOffsetX ?? LocalPreferencesPolicy.DefaultStatisticsHudOffsetX);
            SetStatisticsHudOffsetY(data.StatisticsHudOffsetY ?? LocalPreferencesPolicy.DefaultStatisticsHudOffsetY);
            SetStatisticsHudAlpha(data.StatisticsHudAlpha ?? LocalPreferencesPolicy.DefaultStatisticsHudAlpha);
            SetStatisticsHudMaxWidthRatio(data.StatisticsHudMaxWidthRatio ?? LocalPreferencesPolicy.DefaultStatisticsHudMaxWidthRatio);
            SetStatisticsHudRowSpacing(data.StatisticsHudRowSpacing ?? LocalPreferencesPolicy.DefaultStatisticsHudRowSpacing);
            SetStatisticsHudShowPlayerLabels(data.StatisticsHudShowPlayerLabels ?? LocalPreferencesPolicy.DefaultStatisticsHudShowPlayerLabels);
            SetStatisticsHudShowZeroCounts(data.StatisticsHudShowZeroConfiguredCounters ?? LocalPreferencesPolicy.DefaultStatisticsHudShowZeroConfiguredCounters);
            SetStatisticsHudFontName(data.StatisticsHudFontName ?? LocalPreferencesPolicy.DefaultStatisticsHudFontName);
            SetStatisticsHudAutoFit(data.StatisticsHudAutoFit ?? LocalPreferencesPolicy.DefaultStatisticsHudAutoFit);
            SetStatisticsHudMinimumFontSize(data.StatisticsHudMinFontSize ?? LocalPreferencesPolicy.DefaultStatisticsHudMinFontSize);
            SetStatisticsHudMaximumRows(data.StatisticsHudMaxRows ?? LocalPreferencesPolicy.DefaultStatisticsHudMaxRows);
            SetStatisticsHudHorizontalAnchor(counterAnchor);
            SetOverlayShadowEnabled(data.OverlayShadowEnabled ?? LocalPreferencesPolicy.DefaultOverlayShadowEnabled);
            SetOverlayShadowAlpha(data.OverlayShadowAlpha ?? LocalPreferencesPolicy.DefaultOverlayShadowAlpha);
            SetOverlayShadowOffsetX(data.OverlayShadowOffsetX ?? LocalPreferencesPolicy.DefaultOverlayShadowOffsetX);
            SetOverlayShadowOffsetY(data.OverlayShadowOffsetY ?? LocalPreferencesPolicy.DefaultOverlayShadowOffsetY);
            SetStatisticsHudLayerOffset(data.StatisticsHudLayerOffset ?? LocalPreferencesPolicy.DefaultStatisticsHudLayerOffset);

            SetResultsEnabled(data.ReplaceDetailedResults ?? LocalPreferencesPolicy.DefaultReplaceDetailedResults);
            SetResultsItemsPerLine(data.ResultsItemsPerLine ?? LocalPreferencesPolicy.DefaultResultsItemsPerLine);
            SetResultsNativeMode(resultsNativeMode);
            SetResultsTextScale(data.ResultsTextScale ?? LocalPreferencesPolicy.DefaultResultsTextScale);
            SetResultsAutoFit(data.ResultsAutoFit ?? LocalPreferencesPolicy.DefaultResultsAutoFit);
            SetResultsMinimumTextScale(data.ResultsMinTextScale ?? LocalPreferencesPolicy.DefaultResultsMinTextScale);
            SetResultsMaximumCustomLines(data.ResultsMaxRows ?? LocalPreferencesPolicy.DefaultResultsMaxRows);
            SetResultsShowZeroRules(data.ResultsShowZeroRules ?? LocalPreferencesPolicy.DefaultResultsShowZeroRules);
            SetResultsAutoPosition(data.ResultsAutoPosition ?? LocalPreferencesPolicy.DefaultResultsAutoPosition);
            SetResultsBottomSafeMargin(data.ResultsBottomSafeMargin ?? LocalPreferencesPolicy.DefaultResultsBottomSafeMargin);
            SetResultsLineSpacing(data.ResultsLineSpacing ?? LocalPreferencesPolicy.DefaultResultsLineSpacing);
            SetResultsOffsetX(data.ResultsOffsetX ?? LocalPreferencesPolicy.DefaultResultsOffsetX);
            SetResultsOffsetY(data.ResultsOffsetY ?? LocalPreferencesPolicy.DefaultResultsOffsetY);
            SetResultsFontName(data.ResultsFontName ?? LocalPreferencesPolicy.DefaultResultsFontName);

            SetReviewModeEnabled(data.ReviewModeEnabled ?? LocalPreferencesPolicy.DefaultReviewModeEnabled);
        }

        internal static LocalPreferencesData Capture(
            string reviewHoldKey,
            string reviewToggleKey)
        {
            return new LocalPreferencesData
            {
                SchemaVersion = LocalPreferencesPolicy.SchemaVersion,
                DisplayEnabled = DisplayEnabled,
                WriteText = WriteText,
                WriteColor = WriteColor,
                DisplayStrategy = DisplayStrategy.ToString(),
                ReadDelayFrames = DisplayReadDelayFrames,
                MeterEnabled = MeterEnabled,
                MeterShape = MeterShape.ToString(),
                MeterShowVanillaBoundaries = null,
                ReviewHoldKey = reviewHoldKey,
                TextOwnership = null,
                ReviewToggleKey = reviewToggleKey,
                ReviewModeEnabled = ReviewModeEnabled,
                StatisticsHudEnabled = StatisticsHudEnabled,
                StatisticsHudMaxItems = null,
                MeterAnimationQuality = MeterAnimationQuality.ToString(),
                CurvedAntialiasing = CurvedAntialiasing.ToString(),
                CenterMarkerWidth = CenterMarkerWidth,
                CenterMarkerLength = CenterMarkerLength,
                CenterMarkerRadius = CenterMarkerRadius,
                CenterMarkerAlpha = CenterMarkerAlpha,
                MeterEdgeCapsEnabled = MeterEdgeCapsEnabled,
                MeterEdgeCapsColor = MeterEdgeCapsFallbackColor,
                AutoProtectionAndCorrectionEnabled = AutoProtectionAndCorrectionEnabled,
                PreserveJudgementsOnCheckpointRespawn = PreserveJudgementsOnCheckpointRespawn,
                StatisticsHudMode = null,
                StatisticsHudFontSize = StatisticsHudFontSize,
                StatisticsHudSpacing = StatisticsHudSpacing,
                StatisticsHudOffsetX = StatisticsHudOffsetX,
                StatisticsHudOffsetY = StatisticsHudOffsetY,
                StatisticsHudShowZeroConfiguredCounters = StatisticsHudShowZeroCounts,
                ReplaceDetailedResults = ResultsEnabled,
                ResultsItemsPerLine = ResultsItemsPerLine,
                StatisticsHudAlpha = StatisticsHudAlpha,
                StatisticsHudMaxWidthRatio = StatisticsHudMaxWidthRatio,
                StatisticsHudRowSpacing = StatisticsHudRowSpacing,
                StatisticsHudShowPlayerLabels = StatisticsHudShowPlayerLabels,
                StatisticsHudAutoFit = StatisticsHudAutoFit,
                StatisticsHudMinFontSize = StatisticsHudMinimumFontSize,
                StatisticsHudMaxRows = StatisticsHudMaximumRows,
                StatisticsHudHorizontalAnchor = StatisticsHudHorizontalAnchor.ToString(),
                StatisticsHudFontName = StatisticsHudFontName,
                OverlayShadowEnabled = OverlayShadowEnabled,
                OverlayShadowAlpha = OverlayShadowAlpha,
                OverlayShadowOffsetX = OverlayShadowOffsetX,
                OverlayShadowOffsetY = OverlayShadowOffsetY,
                StatisticsHudLayerOffset = StatisticsHudLayerOffset,
                ResultsNativeMode = ResultsNativeMode.ToString(),
                ResultsTextScale = ResultsTextScale,
                ResultsAutoFit = ResultsAutoFit,
                ResultsMinTextScale = ResultsMinimumTextScale,
                ResultsMaxRows = ResultsMaximumCustomLines,
                ResultsShowZeroRules = ResultsShowZeroRules,
                ResultsAutoPosition = ResultsAutoPosition,
                ResultsBottomSafeMargin = ResultsBottomSafeMargin,
                ResultsLineSpacing = ResultsLineSpacing,
                ResultsOffsetX = ResultsOffsetX,
                ResultsOffsetY = ResultsOffsetY,
                ResultsFontName = ResultsFontName,
                UiLanguage = I18n.Language.ToString()
            };
        }
    }
}
