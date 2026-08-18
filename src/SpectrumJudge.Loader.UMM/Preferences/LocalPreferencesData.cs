using System.Runtime.Serialization;

namespace SpectrumJudge
{
    [DataContract]
    internal sealed class LocalPreferencesData
    {
        [DataMember(Name = "schemaVersion", Order = 0)]
        public int SchemaVersion { get; set; }

        [DataMember(Name = "displayEnabled", Order = 1)]
        public bool DisplayEnabled { get; set; }

        [DataMember(Name = "writeText", Order = 2)]
        public bool WriteText { get; set; }

        [DataMember(Name = "writeColor", Order = 3)]
        public bool WriteColor { get; set; }

        [DataMember(Name = "displayStrategy", Order = 4)]
        public string DisplayStrategy { get; set; }

        [DataMember(Name = "readDelayFrames", Order = 5)]
        public int ReadDelayFrames { get; set; }

        [DataMember(Name = "meterEnabled", Order = 6)]
        public bool MeterEnabled { get; set; }

        [DataMember(Name = "meterShape", Order = 7)]
        public string MeterShape { get; set; }

        [DataMember(Name = "reviewHoldKey", Order = 8)]
        public string ReviewHoldKey { get; set; }

        // Kept for old local preference files. Runtime ignores this field now.
        [DataMember(Name = "textOwnership", Order = 9, EmitDefaultValue = false)]
        public string TextOwnership { get; set; }

        [DataMember(Name = "reviewToggleKey", Order = 15, EmitDefaultValue = false)]
        public string ReviewToggleKey { get; set; }

        [DataMember(Name = "reviewModeEnabled", Order = 16, EmitDefaultValue = false)]
        public bool? ReviewModeEnabled { get; set; }


        // Legacy 0.7.5 boundary-overlay preference. Runtime ignores it.
        [DataMember(Name = "meterShowVanillaBoundaries", Order = 20, EmitDefaultValue = false)]
        public bool? MeterShowVanillaBoundaries { get; set; }

        [DataMember(Name = "statisticsHudEnabled", Order = 23, EmitDefaultValue = false)]
        public bool? StatisticsHudEnabled { get; set; }

        [DataMember(Name = "statisticsHudMaxItems", Order = 24, EmitDefaultValue = false)]
        public int? StatisticsHudMaxItems { get; set; }

        [DataMember(Name = "meterAnimationQuality", Order = 25, EmitDefaultValue = false)]
        public string MeterAnimationQuality { get; set; }


        [DataMember(Name = "curvedAntialiasing", Order = 26, EmitDefaultValue = false)]
        public string CurvedAntialiasing { get; set; }

        [DataMember(Name = "centerMarkerWidth", Order = 27, EmitDefaultValue = false)]
        public float? CenterMarkerWidth { get; set; }

        [DataMember(Name = "centerMarkerLength", Order = 28, EmitDefaultValue = false)]
        public float? CenterMarkerLength { get; set; }

        [DataMember(Name = "centerMarkerRadius", Order = 29, EmitDefaultValue = false)]
        public float? CenterMarkerRadius { get; set; }

        [DataMember(Name = "centerMarkerAlpha", Order = 30, EmitDefaultValue = false)]
        public float? CenterMarkerAlpha { get; set; }

        [DataMember(Name = "statisticsHudMode", Order = 31, EmitDefaultValue = false)]
        public string StatisticsHudMode { get; set; }

        [DataMember(Name = "statisticsHudFontSize", Order = 32, EmitDefaultValue = false)]
        public int? StatisticsHudFontSize { get; set; }

        [DataMember(Name = "statisticsHudSpacing", Order = 33, EmitDefaultValue = false)]
        public float? StatisticsHudSpacing { get; set; }

        [DataMember(Name = "statisticsHudOffsetX", Order = 34, EmitDefaultValue = false)]
        public float? StatisticsHudOffsetX { get; set; }

        [DataMember(Name = "statisticsHudOffsetY", Order = 35, EmitDefaultValue = false)]
        public float? StatisticsHudOffsetY { get; set; }

        [DataMember(Name = "replaceDetailedResults", Order = 36, EmitDefaultValue = false)]
        public bool? ReplaceDetailedResults { get; set; }

        [DataMember(Name = "statisticsHudShowZeroConfiguredCounters", Order = 37, EmitDefaultValue = false)]
        public bool? StatisticsHudShowZeroConfiguredCounters { get; set; }

        [DataMember(Name = "resultsItemsPerLine", Order = 38, EmitDefaultValue = false)]
        public int? ResultsItemsPerLine { get; set; }

        [DataMember(Name = "statisticsHudAlpha", Order = 39, EmitDefaultValue = false)]
        public float? StatisticsHudAlpha { get; set; }

        [DataMember(Name = "statisticsHudMaxWidthRatio", Order = 40, EmitDefaultValue = false)]
        public float? StatisticsHudMaxWidthRatio { get; set; }

        [DataMember(Name = "statisticsHudRowSpacing", Order = 41, EmitDefaultValue = false)]
        public float? StatisticsHudRowSpacing { get; set; }

        [DataMember(Name = "statisticsHudShowPlayerLabels", Order = 42, EmitDefaultValue = false)]
        public bool? StatisticsHudShowPlayerLabels { get; set; }

        [DataMember(Name = "statisticsHudAutoFit", Order = 43, EmitDefaultValue = false)]
        public bool? StatisticsHudAutoFit { get; set; }

        [DataMember(Name = "statisticsHudMinFontSize", Order = 44, EmitDefaultValue = false)]
        public int? StatisticsHudMinFontSize { get; set; }

        [DataMember(Name = "statisticsHudMaxRows", Order = 45, EmitDefaultValue = false)]
        public int? StatisticsHudMaxRows { get; set; }

        [DataMember(Name = "statisticsHudHorizontalAnchor", Order = 46, EmitDefaultValue = false)]
        public string StatisticsHudHorizontalAnchor { get; set; }

        [DataMember(Name = "resultsNativeMode", Order = 47, EmitDefaultValue = false)]
        public string ResultsNativeMode { get; set; }

        [DataMember(Name = "resultsTextScale", Order = 48, EmitDefaultValue = false)]
        public float? ResultsTextScale { get; set; }

        [DataMember(Name = "resultsAutoFit", Order = 49, EmitDefaultValue = false)]
        public bool? ResultsAutoFit { get; set; }

        [DataMember(Name = "resultsMinTextScale", Order = 50, EmitDefaultValue = false)]
        public float? ResultsMinTextScale { get; set; }

        [DataMember(Name = "resultsMaxRows", Order = 51, EmitDefaultValue = false)]
        public int? ResultsMaxRows { get; set; }

        [DataMember(Name = "resultsShowZeroRules", Order = 52, EmitDefaultValue = false)]
        public bool? ResultsShowZeroRules { get; set; }

        [DataMember(Name = "statisticsHudFontName", Order = 53, EmitDefaultValue = false)]
        public string StatisticsHudFontName { get; set; }

        [DataMember(Name = "resultsAutoPosition", Order = 54, EmitDefaultValue = false)]
        public bool? ResultsAutoPosition { get; set; }

        [DataMember(Name = "resultsBottomSafeMargin", Order = 55, EmitDefaultValue = false)]
        public float? ResultsBottomSafeMargin { get; set; }

        [DataMember(Name = "resultsLineSpacing", Order = 56, EmitDefaultValue = false)]
        public float? ResultsLineSpacing { get; set; }

        [DataMember(Name = "resultsOffsetX", Order = 57, EmitDefaultValue = false)]
        public float? ResultsOffsetX { get; set; }

        [DataMember(Name = "resultsOffsetY", Order = 58, EmitDefaultValue = false)]
        public float? ResultsOffsetY { get; set; }

        [DataMember(Name = "resultsFontName", Order = 67, EmitDefaultValue = false)]
        public string ResultsFontName { get; set; }

        [DataMember(Name = "overlayShadowEnabled", Order = 68, EmitDefaultValue = false)]
        public bool? OverlayShadowEnabled { get; set; }

        [DataMember(Name = "overlayShadowAlpha", Order = 69, EmitDefaultValue = false)]
        public float? OverlayShadowAlpha { get; set; }

        [DataMember(Name = "overlayShadowOffsetX", Order = 70, EmitDefaultValue = false)]
        public float? OverlayShadowOffsetX { get; set; }

        [DataMember(Name = "overlayShadowOffsetY", Order = 71, EmitDefaultValue = false)]
        public float? OverlayShadowOffsetY { get; set; }

        [DataMember(Name = "statisticsHudLayerOffset", Order = 72, EmitDefaultValue = false)]
        public int? StatisticsHudLayerOffset { get; set; }


        [DataMember(Name = "uiLanguage", Order = 73, EmitDefaultValue = false)]
        public string UiLanguage { get; set; }

        [DataMember(Name = "meterEdgeCapsEnabled", Order = 74, EmitDefaultValue = false)]
        public bool? MeterEdgeCapsEnabled { get; set; }

        [DataMember(Name = "meterEdgeCapsColor", Order = 75, EmitDefaultValue = false)]
        public string MeterEdgeCapsColor { get; set; }

        [DataMember(Name = "autoProtectionAndCorrectionEnabled", Order = 76, EmitDefaultValue = false)]
        public bool? AutoProtectionAndCorrectionEnabled { get; set; }

        [DataMember(Name = "preserveJudgementsOnCheckpointRespawn", Order = 77, EmitDefaultValue = false)]
        public bool? PreserveJudgementsOnCheckpointRespawn { get; set; }

        internal static LocalPreferencesData Defaults()
        {
            return LocalPreferencesPolicy.CreateDefaults();
        }
    }
}
