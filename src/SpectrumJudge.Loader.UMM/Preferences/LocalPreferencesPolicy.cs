using System;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static class LocalPreferencesPolicy
    {
        internal const int SchemaVersion = 1;

        internal const bool DefaultDisplayEnabled = true;
        internal const bool DefaultWriteText = true;
        internal const bool DefaultWriteColor = true;
        internal const DisplayWriteStrategy DefaultDisplayStrategy = DisplayWriteStrategy.Standard;
        internal const int DefaultReadDelayFrames = 2;
        internal const bool DefaultMeterEnabled = true;
        internal const MeterShapeMode DefaultMeterShape = MeterShapeMode.Auto;
        internal const KeyCode DefaultReviewHoldKey = KeyCode.F8;
        internal const KeyCode DefaultReviewToggleKey = KeyCode.F9;
        internal const KeyCode AlternateReviewToggleKey = KeyCode.F11;
        internal const bool DefaultReviewModeEnabled = false;
        internal const bool DefaultStatisticsHudEnabled = false;
        internal const MeterAnimationQuality DefaultMeterAnimationQuality = MeterAnimationQuality.Balanced;
        internal const CurvedAntialiasingMode DefaultCurvedAntialiasing = CurvedAntialiasingMode.TwoX;
        internal const float DefaultCenterMarkerWidth = 6f;
        internal const float DefaultCenterMarkerLength = 23f;
        internal const float DefaultCenterMarkerRadius = 2f;
        internal const float DefaultCenterMarkerAlpha = 1f;
        internal const bool DefaultMeterEdgeCapsEnabled = true;
        internal const string DefaultMeterEdgeCapsColor = "#FF0000";
        internal const bool DefaultAutoProtectionAndCorrectionEnabled = true;
        internal const bool DefaultPreserveJudgementsOnCheckpointRespawn = true;
        internal const int DefaultStatisticsHudFontSize = 18;
        internal const float DefaultStatisticsHudSpacing = 8f;
        internal const float DefaultStatisticsHudOffsetX = 0f;
        internal const float DefaultStatisticsHudOffsetY = 64f;
        internal const bool DefaultReplaceDetailedResults = true;
        internal const bool DefaultStatisticsHudShowZeroConfiguredCounters = true;
        internal const int DefaultResultsItemsPerLine = 0;
        internal const float DefaultStatisticsHudAlpha = 0.96f;
        internal const float DefaultStatisticsHudMaxWidthRatio = 0.94f;
        internal const float DefaultStatisticsHudRowSpacing = 3f;
        internal const bool DefaultStatisticsHudShowPlayerLabels = true;
        internal const bool DefaultStatisticsHudAutoFit = true;
        internal const int DefaultStatisticsHudMinFontSize = 8;
        internal const int DefaultStatisticsHudMaxRows = 6;
        internal const StatisticsHudHorizontalAnchor DefaultStatisticsHudHorizontalAnchor = StatisticsHudHorizontalAnchor.Center;
        internal const DetailedResultsNativeMode DefaultResultsNativeMode = DetailedResultsNativeMode.Auto;
        internal const float DefaultResultsTextScale = 1f;
        internal const bool DefaultResultsAutoFit = true;
        internal const float DefaultResultsMinTextScale = 0.35f;
        internal const int DefaultResultsMaxRows = 6;
        internal const bool DefaultResultsShowZeroRules = true;
        internal const string DefaultStatisticsHudFontName = "";
        internal const bool DefaultOverlayShadowEnabled = true;
        internal const float DefaultOverlayShadowAlpha = 0.72f;
        internal const float DefaultOverlayShadowOffsetX = 1.5f;
        internal const float DefaultOverlayShadowOffsetY = 1.5f;
        internal const int DefaultStatisticsHudLayerOffset = 1;
        internal const bool DefaultResultsAutoPosition = true;
        internal const float DefaultResultsBottomSafeMargin = 28f;
        internal const float DefaultResultsLineSpacing = 1f;
        internal const float DefaultResultsOffsetX = 0f;
        internal const float DefaultResultsOffsetY = 0f;
        internal const string DefaultResultsFontName = "";
        internal const UiLanguage DefaultUiLanguage = UiLanguage.Chinese;

        internal const int ReadDelayFramesMinimum = 0;
        internal const int ReadDelayFramesMaximum = 12;
        internal const float CenterMarkerWidthMinimum = 2f;
        internal const float CenterMarkerWidthMaximum = 18f;
        internal const float CenterMarkerLengthMinimum = 6f;
        internal const float CenterMarkerLengthMaximum = 48f;
        internal const float CenterMarkerRadiusMinimum = 0f;
        internal const float CenterMarkerRadiusMaximum = 9f;
        internal const float UnitIntervalMinimum = 0f;
        internal const float UnitIntervalMaximum = 1f;
        internal const int StatisticsHudFontSizeMinimum = 6;
        internal const int StatisticsHudFontSizeMaximum = 160;
        internal const float StatisticsHudSpacingMinimum = 0f;
        internal const float StatisticsHudSpacingMaximum = 120f;
        internal const float FreePositionMinimum = -8000f;
        internal const float FreePositionMaximum = 8000f;
        internal const float StatisticsHudMaxWidthRatioMinimum = 0.05f;
        internal const float StatisticsHudMaxWidthRatioMaximum = 1f;
        internal const float StatisticsHudRowSpacingMinimum = 0f;
        internal const float StatisticsHudRowSpacingMaximum = 96f;
        internal const int ResultsItemsPerLineMinimum = 0;
        internal const int ResultsItemsPerLineMaximum = 256;
        internal const int StatisticsHudMinimumFontSizeMinimum = 6;
        internal const int StatisticsHudMaximumRowsMinimum = 1;
        internal const int StatisticsHudMaximumRowsMaximum = 64;
        internal const float OverlayShadowOffsetMinimum = -12f;
        internal const float OverlayShadowOffsetMaximum = 12f;
        internal const int StatisticsHudLayerOffsetMinimum = -16;
        internal const int StatisticsHudLayerOffsetMaximum = 16;
        internal const float ResultsTextScaleMinimum = 0.05f;
        internal const float ResultsTextScaleMaximum = 3f;
        internal const int ResultsMaximumRowsMinimum = 1;
        internal const int ResultsMaximumRowsMaximum = 64;
        internal const float ResultsBottomSafeMarginMinimum = 0f;
        internal const float ResultsBottomSafeMarginMaximum = 1000f;
        internal const float ResultsLineSpacingMinimum = 0.25f;
        internal const float ResultsLineSpacingMaximum = 3f;
        internal const int FontNameMaximumLength = 128;

        internal static LocalPreferencesData CreateDefaults()
        {
            return new LocalPreferencesData
            {
                SchemaVersion = SchemaVersion,
                DisplayEnabled = DefaultDisplayEnabled,
                WriteText = DefaultWriteText,
                WriteColor = DefaultWriteColor,
                DisplayStrategy = DefaultDisplayStrategy.ToString(),
                ReadDelayFrames = DefaultReadDelayFrames,
                MeterEnabled = DefaultMeterEnabled,
                MeterShape = DefaultMeterShape.ToString(),
                ReviewHoldKey = DefaultReviewHoldKey.ToString(),
                TextOwnership = null,
                ReviewToggleKey = DefaultReviewToggleKey.ToString(),
                ReviewModeEnabled = DefaultReviewModeEnabled,
                MeterShowVanillaBoundaries = null,
                StatisticsHudEnabled = DefaultStatisticsHudEnabled,
                StatisticsHudMaxItems = null,
                MeterAnimationQuality = DefaultMeterAnimationQuality.ToString(),
                CurvedAntialiasing = DefaultCurvedAntialiasing.ToString(),
                CenterMarkerWidth = DefaultCenterMarkerWidth,
                CenterMarkerLength = DefaultCenterMarkerLength,
                CenterMarkerRadius = DefaultCenterMarkerRadius,
                CenterMarkerAlpha = DefaultCenterMarkerAlpha,
                MeterEdgeCapsEnabled = DefaultMeterEdgeCapsEnabled,
                MeterEdgeCapsColor = DefaultMeterEdgeCapsColor,
                AutoProtectionAndCorrectionEnabled = DefaultAutoProtectionAndCorrectionEnabled,
                PreserveJudgementsOnCheckpointRespawn = DefaultPreserveJudgementsOnCheckpointRespawn,
                StatisticsHudMode = null,
                StatisticsHudFontSize = DefaultStatisticsHudFontSize,
                StatisticsHudSpacing = DefaultStatisticsHudSpacing,
                StatisticsHudOffsetX = DefaultStatisticsHudOffsetX,
                StatisticsHudOffsetY = DefaultStatisticsHudOffsetY,
                ReplaceDetailedResults = DefaultReplaceDetailedResults,
                StatisticsHudShowZeroConfiguredCounters = DefaultStatisticsHudShowZeroConfiguredCounters,
                ResultsItemsPerLine = DefaultResultsItemsPerLine,
                StatisticsHudAlpha = DefaultStatisticsHudAlpha,
                StatisticsHudMaxWidthRatio = DefaultStatisticsHudMaxWidthRatio,
                StatisticsHudRowSpacing = DefaultStatisticsHudRowSpacing,
                StatisticsHudShowPlayerLabels = DefaultStatisticsHudShowPlayerLabels,
                StatisticsHudAutoFit = DefaultStatisticsHudAutoFit,
                StatisticsHudMinFontSize = DefaultStatisticsHudMinFontSize,
                StatisticsHudMaxRows = DefaultStatisticsHudMaxRows,
                StatisticsHudHorizontalAnchor = DefaultStatisticsHudHorizontalAnchor.ToString(),
                ResultsNativeMode = DefaultResultsNativeMode.ToString(),
                ResultsTextScale = DefaultResultsTextScale,
                ResultsAutoFit = DefaultResultsAutoFit,
                ResultsMinTextScale = DefaultResultsMinTextScale,
                ResultsMaxRows = DefaultResultsMaxRows,
                ResultsShowZeroRules = DefaultResultsShowZeroRules,
                StatisticsHudFontName = DefaultStatisticsHudFontName,
                OverlayShadowEnabled = DefaultOverlayShadowEnabled,
                OverlayShadowAlpha = DefaultOverlayShadowAlpha,
                OverlayShadowOffsetX = DefaultOverlayShadowOffsetX,
                OverlayShadowOffsetY = DefaultOverlayShadowOffsetY,
                StatisticsHudLayerOffset = DefaultStatisticsHudLayerOffset,
                ResultsAutoPosition = DefaultResultsAutoPosition,
                ResultsBottomSafeMargin = DefaultResultsBottomSafeMargin,
                ResultsLineSpacing = DefaultResultsLineSpacing,
                ResultsOffsetX = DefaultResultsOffsetX,
                ResultsOffsetY = DefaultResultsOffsetY,
                ResultsFontName = DefaultResultsFontName,
                UiLanguage = DefaultUiLanguage.ToString()
            };
        }

        internal static void Normalize(LocalPreferencesData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            LocalPreferencesData defaults = CreateDefaults();

            data.DisplayStrategy = NormalizeDefinedEnum(data.DisplayStrategy, DefaultDisplayStrategy);
            data.MeterShape = NormalizeDefinedEnum(data.MeterShape, DefaultMeterShape);
            data.MeterAnimationQuality = NormalizeDefinedEnum(data.MeterAnimationQuality, DefaultMeterAnimationQuality);
            data.CurvedAntialiasing = NormalizeDefinedEnum(data.CurvedAntialiasing, DefaultCurvedAntialiasing);
            data.StatisticsHudHorizontalAnchor = NormalizeDefinedEnum(data.StatisticsHudHorizontalAnchor, DefaultStatisticsHudHorizontalAnchor);
            data.ResultsNativeMode = NormalizeDefinedEnum(data.ResultsNativeMode, DefaultResultsNativeMode);

            KeyCode holdKey;
            if (!TryParseReviewKey(data.ReviewHoldKey, out holdKey))
                holdKey = DefaultReviewHoldKey;
            data.ReviewHoldKey = holdKey.ToString();

            KeyCode toggleKey;
            if (!TryParseReviewKey(data.ReviewToggleKey, out toggleKey))
                toggleKey = DefaultReviewToggleKey;
            if (holdKey == toggleKey)
            {
                toggleKey = holdKey == DefaultReviewToggleKey
                    ? AlternateReviewToggleKey
                    : DefaultReviewToggleKey;
            }
            data.ReviewToggleKey = toggleKey.ToString();

            if (!data.ReviewModeEnabled.HasValue)
                data.ReviewModeEnabled = defaults.ReviewModeEnabled;
            if (!data.StatisticsHudEnabled.HasValue)
                data.StatisticsHudEnabled = defaults.StatisticsHudEnabled;
            if (!data.CenterMarkerWidth.HasValue)
                data.CenterMarkerWidth = defaults.CenterMarkerWidth;
            if (!data.CenterMarkerLength.HasValue)
                data.CenterMarkerLength = defaults.CenterMarkerLength;
            if (!data.CenterMarkerRadius.HasValue)
                data.CenterMarkerRadius = defaults.CenterMarkerRadius;
            if (!data.CenterMarkerAlpha.HasValue)
                data.CenterMarkerAlpha = defaults.CenterMarkerAlpha;
            if (!data.MeterEdgeCapsEnabled.HasValue)
                data.MeterEdgeCapsEnabled = defaults.MeterEdgeCapsEnabled;
            data.MeterEdgeCapsColor = NormalizeMeterEdgeCapsColor(data.MeterEdgeCapsColor);
            if (!data.AutoProtectionAndCorrectionEnabled.HasValue)
                data.AutoProtectionAndCorrectionEnabled = defaults.AutoProtectionAndCorrectionEnabled;
            if (!data.PreserveJudgementsOnCheckpointRespawn.HasValue)
                data.PreserveJudgementsOnCheckpointRespawn = defaults.PreserveJudgementsOnCheckpointRespawn;
            if (!data.StatisticsHudFontSize.HasValue)
                data.StatisticsHudFontSize = defaults.StatisticsHudFontSize;
            if (!data.StatisticsHudSpacing.HasValue)
                data.StatisticsHudSpacing = defaults.StatisticsHudSpacing;
            if (!data.StatisticsHudOffsetX.HasValue)
                data.StatisticsHudOffsetX = defaults.StatisticsHudOffsetX;
            if (!data.StatisticsHudOffsetY.HasValue)
                data.StatisticsHudOffsetY = defaults.StatisticsHudOffsetY;
            if (!data.ReplaceDetailedResults.HasValue)
                data.ReplaceDetailedResults = defaults.ReplaceDetailedResults;
            if (!data.StatisticsHudShowZeroConfiguredCounters.HasValue)
                data.StatisticsHudShowZeroConfiguredCounters = defaults.StatisticsHudShowZeroConfiguredCounters;
            if (!data.ResultsItemsPerLine.HasValue)
                data.ResultsItemsPerLine = defaults.ResultsItemsPerLine;
            if (!data.StatisticsHudAlpha.HasValue)
                data.StatisticsHudAlpha = defaults.StatisticsHudAlpha;
            if (!data.StatisticsHudMaxWidthRatio.HasValue)
                data.StatisticsHudMaxWidthRatio = defaults.StatisticsHudMaxWidthRatio;
            if (!data.StatisticsHudRowSpacing.HasValue)
                data.StatisticsHudRowSpacing = defaults.StatisticsHudRowSpacing;
            if (!data.StatisticsHudShowPlayerLabels.HasValue)
                data.StatisticsHudShowPlayerLabels = defaults.StatisticsHudShowPlayerLabels;
            if (!data.StatisticsHudAutoFit.HasValue)
                data.StatisticsHudAutoFit = defaults.StatisticsHudAutoFit;
            if (!data.StatisticsHudMinFontSize.HasValue)
                data.StatisticsHudMinFontSize = defaults.StatisticsHudMinFontSize;
            if (!data.StatisticsHudMaxRows.HasValue)
                data.StatisticsHudMaxRows = defaults.StatisticsHudMaxRows;
            if (!data.ResultsTextScale.HasValue)
                data.ResultsTextScale = defaults.ResultsTextScale;
            if (!data.ResultsAutoFit.HasValue)
                data.ResultsAutoFit = defaults.ResultsAutoFit;
            if (!data.ResultsMinTextScale.HasValue)
                data.ResultsMinTextScale = defaults.ResultsMinTextScale;
            if (!data.ResultsMaxRows.HasValue)
                data.ResultsMaxRows = defaults.ResultsMaxRows;
            if (!data.ResultsShowZeroRules.HasValue)
                data.ResultsShowZeroRules = defaults.ResultsShowZeroRules;
            if (!data.OverlayShadowEnabled.HasValue)
                data.OverlayShadowEnabled = defaults.OverlayShadowEnabled;
            if (!data.OverlayShadowAlpha.HasValue)
                data.OverlayShadowAlpha = defaults.OverlayShadowAlpha;
            if (!data.OverlayShadowOffsetX.HasValue)
                data.OverlayShadowOffsetX = defaults.OverlayShadowOffsetX;
            if (!data.OverlayShadowOffsetY.HasValue)
                data.OverlayShadowOffsetY = defaults.OverlayShadowOffsetY;
            if (!data.StatisticsHudLayerOffset.HasValue)
                data.StatisticsHudLayerOffset = defaults.StatisticsHudLayerOffset;
            if (!data.ResultsAutoPosition.HasValue)
                data.ResultsAutoPosition = defaults.ResultsAutoPosition;
            if (!data.ResultsBottomSafeMargin.HasValue)
                data.ResultsBottomSafeMargin = defaults.ResultsBottomSafeMargin;
            if (!data.ResultsLineSpacing.HasValue)
                data.ResultsLineSpacing = defaults.ResultsLineSpacing;
            if (!data.ResultsOffsetX.HasValue)
                data.ResultsOffsetX = defaults.ResultsOffsetX;
            if (!data.ResultsOffsetY.HasValue)
                data.ResultsOffsetY = defaults.ResultsOffsetY;

            data.ReadDelayFrames = Clamp(data.ReadDelayFrames, ReadDelayFramesMinimum, ReadDelayFramesMaximum);
            data.CenterMarkerWidth = Clamp(data.CenterMarkerWidth ?? DefaultCenterMarkerWidth, CenterMarkerWidthMinimum, CenterMarkerWidthMaximum, DefaultCenterMarkerWidth);
            data.CenterMarkerLength = Clamp(data.CenterMarkerLength ?? DefaultCenterMarkerLength, CenterMarkerLengthMinimum, CenterMarkerLengthMaximum, DefaultCenterMarkerLength);
            data.CenterMarkerRadius = Clamp(data.CenterMarkerRadius ?? DefaultCenterMarkerRadius, CenterMarkerRadiusMinimum, CenterMarkerRadiusMaximum, DefaultCenterMarkerRadius);
            data.CenterMarkerAlpha = Clamp(data.CenterMarkerAlpha ?? DefaultCenterMarkerAlpha, UnitIntervalMinimum, UnitIntervalMaximum, DefaultCenterMarkerAlpha);
            data.StatisticsHudFontSize = Clamp(data.StatisticsHudFontSize ?? DefaultStatisticsHudFontSize, StatisticsHudFontSizeMinimum, StatisticsHudFontSizeMaximum);
            data.StatisticsHudSpacing = Clamp(data.StatisticsHudSpacing ?? DefaultStatisticsHudSpacing, StatisticsHudSpacingMinimum, StatisticsHudSpacingMaximum, DefaultStatisticsHudSpacing);
            data.StatisticsHudOffsetX = Clamp(data.StatisticsHudOffsetX ?? DefaultStatisticsHudOffsetX, FreePositionMinimum, FreePositionMaximum, DefaultStatisticsHudOffsetX);
            data.StatisticsHudOffsetY = Clamp(data.StatisticsHudOffsetY ?? DefaultStatisticsHudOffsetY, FreePositionMinimum, FreePositionMaximum, DefaultStatisticsHudOffsetY);
            data.StatisticsHudAlpha = Clamp(data.StatisticsHudAlpha ?? DefaultStatisticsHudAlpha, UnitIntervalMinimum, UnitIntervalMaximum, DefaultStatisticsHudAlpha);
            data.StatisticsHudMaxWidthRatio = Clamp(data.StatisticsHudMaxWidthRatio ?? DefaultStatisticsHudMaxWidthRatio, StatisticsHudMaxWidthRatioMinimum, StatisticsHudMaxWidthRatioMaximum, DefaultStatisticsHudMaxWidthRatio);
            data.StatisticsHudRowSpacing = Clamp(data.StatisticsHudRowSpacing ?? DefaultStatisticsHudRowSpacing, StatisticsHudRowSpacingMinimum, StatisticsHudRowSpacingMaximum, DefaultStatisticsHudRowSpacing);
            data.ResultsItemsPerLine = Clamp(data.ResultsItemsPerLine ?? DefaultResultsItemsPerLine, ResultsItemsPerLineMinimum, ResultsItemsPerLineMaximum);
            data.StatisticsHudMinFontSize = Clamp(data.StatisticsHudMinFontSize ?? DefaultStatisticsHudMinFontSize, StatisticsHudMinimumFontSizeMinimum, data.StatisticsHudFontSize ?? DefaultStatisticsHudFontSize);
            data.StatisticsHudMaxRows = Clamp(data.StatisticsHudMaxRows ?? DefaultStatisticsHudMaxRows, StatisticsHudMaximumRowsMinimum, StatisticsHudMaximumRowsMaximum);
            data.OverlayShadowAlpha = Clamp(data.OverlayShadowAlpha ?? DefaultOverlayShadowAlpha, UnitIntervalMinimum, UnitIntervalMaximum, DefaultOverlayShadowAlpha);
            data.OverlayShadowOffsetX = Clamp(data.OverlayShadowOffsetX ?? DefaultOverlayShadowOffsetX, OverlayShadowOffsetMinimum, OverlayShadowOffsetMaximum, DefaultOverlayShadowOffsetX);
            data.OverlayShadowOffsetY = Clamp(data.OverlayShadowOffsetY ?? DefaultOverlayShadowOffsetY, OverlayShadowOffsetMinimum, OverlayShadowOffsetMaximum, DefaultOverlayShadowOffsetY);
            data.StatisticsHudLayerOffset = Clamp(data.StatisticsHudLayerOffset ?? DefaultStatisticsHudLayerOffset, StatisticsHudLayerOffsetMinimum, StatisticsHudLayerOffsetMaximum);
            data.ResultsTextScale = Clamp(data.ResultsTextScale ?? DefaultResultsTextScale, ResultsTextScaleMinimum, ResultsTextScaleMaximum, DefaultResultsTextScale);
            data.ResultsMinTextScale = Clamp(data.ResultsMinTextScale ?? DefaultResultsMinTextScale, ResultsTextScaleMinimum, data.ResultsTextScale ?? DefaultResultsTextScale, DefaultResultsMinTextScale);
            data.ResultsMaxRows = Clamp(data.ResultsMaxRows ?? DefaultResultsMaxRows, ResultsMaximumRowsMinimum, ResultsMaximumRowsMaximum);
            data.ResultsBottomSafeMargin = Clamp(data.ResultsBottomSafeMargin ?? DefaultResultsBottomSafeMargin, ResultsBottomSafeMarginMinimum, ResultsBottomSafeMarginMaximum, DefaultResultsBottomSafeMargin);
            data.ResultsLineSpacing = Clamp(data.ResultsLineSpacing ?? DefaultResultsLineSpacing, ResultsLineSpacingMinimum, ResultsLineSpacingMaximum, DefaultResultsLineSpacing);
            data.ResultsOffsetX = Clamp(data.ResultsOffsetX ?? DefaultResultsOffsetX, FreePositionMinimum, FreePositionMaximum, DefaultResultsOffsetX);
            data.ResultsOffsetY = Clamp(data.ResultsOffsetY ?? DefaultResultsOffsetY, FreePositionMinimum, FreePositionMaximum, DefaultResultsOffsetY);
            data.StatisticsHudFontName = NormalizeFontName(data.StatisticsHudFontName);
            data.ResultsFontName = NormalizeFontName(data.ResultsFontName);
            data.UiLanguage = NormalizeDefinedEnum(data.UiLanguage, DefaultUiLanguage);
        }

        internal static bool TryParseReviewKey(string value, out KeyCode parsed)
        {
            return TryParseDefinedEnum(value, out parsed);
        }

        internal static TEnum ParseDefinedEnumOrDefault<TEnum>(string value, TEnum fallback)
            where TEnum : struct
        {
            TEnum parsed;
            return TryParseDefinedEnum(value, out parsed) ? parsed : fallback;
        }

        internal static bool TryParseDefinedEnum<TEnum>(string value, out TEnum parsed)
            where TEnum : struct
        {
            parsed = default(TEnum);
            return typeof(TEnum).IsEnum &&
                !string.IsNullOrWhiteSpace(value) &&
                Enum.TryParse(value, true, out parsed) &&
                Enum.IsDefined(typeof(TEnum), parsed);
        }

        internal static string NormalizeMeterEdgeCapsColor(string value)
        {
            string normalized = (value ?? string.Empty).Trim();
            if (!normalized.StartsWith("#", StringComparison.Ordinal))
                normalized = "#" + normalized;

            ParsedColorSpec parsed;
            if (!ColorSpecParser.TryParse(normalized, out parsed) ||
                parsed == null ||
                parsed.Kind != ColorSpecKind.Solid)
            {
                return DefaultMeterEdgeCapsColor;
            }

            return normalized.ToUpperInvariant();
        }

        internal static string NormalizeFontName(string value)
        {
            string normalized = (value ?? string.Empty).Trim();
            return normalized.Length <= FontNameMaximumLength
                ? normalized
                : normalized.Substring(0, FontNameMaximumLength);
        }

        private static string NormalizeDefinedEnum<TEnum>(string value, TEnum fallback)
            where TEnum : struct
        {
            return ParseDefinedEnumOrDefault(value, fallback).ToString();
        }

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
