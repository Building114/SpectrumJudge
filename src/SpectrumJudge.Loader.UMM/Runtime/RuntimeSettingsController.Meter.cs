using System;

namespace SpectrumJudge
{
    internal static partial class RuntimeSettingsController
    {
        internal static void SetMeterEnabled(bool value)
        {
            if (ProceduralMeterService.Enabled == value)
                return;

            ProceduralMeterService.Enabled = value;
            if (value)
                ProceduralMeterService.RefreshAll();
            else
                ProceduralMeterService.RestoreOriginals();
        }

        internal static void SetMeterShape(MeterShapeMode value)
        {
            if (ProceduralMeterService.ShapeMode == value)
                return;

            ProceduralMeterService.ShapeMode = value;
            ProceduralMeterService.RefreshAll();
        }

        internal static void SetMeterAnimationQuality(MeterAnimationQuality value)
        {
            ProceduralMeterService.AnimationQuality = value;
        }

        internal static void SetCurvedAntialiasing(CurvedAntialiasingMode value)
        {
            if (ProceduralMeterService.CurvedAntialiasing == value)
                return;

            ProceduralMeterService.CurvedAntialiasing = value;
            ProceduralMeterService.RefreshAll();
        }

        internal static void SetMeterEdgeCapsEnabled(bool value)
        {
            if (ProceduralMeterService.EdgeCapsEnabled == value)
                return;

            ProceduralMeterService.EdgeCapsEnabled = value;
            ProceduralMeterService.Invalidate();
        }

        internal static void SetMeterEdgeCapsFallbackColor(string value)
        {
            string normalized = LocalPreferencesPolicy.NormalizeMeterEdgeCapsColor(value);
            if (string.Equals(ProceduralMeterService.EdgeCapsFallbackColor, normalized, StringComparison.OrdinalIgnoreCase))
                return;

            ProceduralMeterService.EdgeCapsFallbackColor = normalized;
            ProceduralMeterService.Invalidate();
        }

        internal static void SetCenterMarkerWidth(float value)
        {
            ProceduralMeterService.CenterMarkerWidth = Clamp(value, LocalPreferencesPolicy.CenterMarkerWidthMinimum, LocalPreferencesPolicy.CenterMarkerWidthMaximum, ProceduralMeterService.CenterMarkerWidth);
        }

        internal static void SetCenterMarkerLength(float value)
        {
            ProceduralMeterService.CenterMarkerLength = Clamp(value, LocalPreferencesPolicy.CenterMarkerLengthMinimum, LocalPreferencesPolicy.CenterMarkerLengthMaximum, ProceduralMeterService.CenterMarkerLength);
        }

        internal static void SetCenterMarkerRadius(float value)
        {
            ProceduralMeterService.CenterMarkerRadius = Clamp(value, LocalPreferencesPolicy.CenterMarkerRadiusMinimum, LocalPreferencesPolicy.CenterMarkerRadiusMaximum, ProceduralMeterService.CenterMarkerRadius);
        }

        internal static void SetCenterMarkerAlpha(float value)
        {
            ProceduralMeterService.CenterMarkerAlpha = Clamp(value, LocalPreferencesPolicy.UnitIntervalMinimum, LocalPreferencesPolicy.UnitIntervalMaximum, ProceduralMeterService.CenterMarkerAlpha);
        }

        internal static void InvalidateMeter()
        {
            ProceduralMeterService.Invalidate();
        }
    }
}
