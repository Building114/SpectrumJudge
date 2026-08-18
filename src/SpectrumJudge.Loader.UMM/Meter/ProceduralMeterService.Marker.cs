using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;
using UnityEngine.UI;


namespace SpectrumJudge
{
    internal static partial class ProceduralMeterService
    {
        private static void DrawStraightCenterMarker(Color32[] pixels)
        {
            float width = Math.Max(LocalPreferencesPolicy.CenterMarkerWidthMinimum, Math.Min(LocalPreferencesPolicy.CenterMarkerWidthMaximum, CenterMarkerWidth));
            float length = Math.Max(LocalPreferencesPolicy.CenterMarkerLengthMinimum, Math.Min(LocalPreferencesPolicy.CenterMarkerLengthMaximum, CenterMarkerLength));
            float radius = Math.Max(LocalPreferencesPolicy.CenterMarkerRadiusMinimum, Math.Min(width * 0.5f, CenterMarkerRadius));
            Color32 center = MarkerColor();

            int left = (int)Math.Floor(199.5f - (width * 0.5f));
            int right = (int)Math.Ceiling(199.5f + (width * 0.5f));
            int bottom = (int)Math.Floor(100f - (length * 0.5f));
            int top = (int)Math.Ceiling(100f + (length * 0.5f));
            int rounded = (int)Math.Round(radius, MidpointRounding.AwayFromZero);

            for (int y = bottom; y <= top; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    if (InsideRoundedRect(x, y, left, bottom, right, top, rounded))
                        SetPixel(pixels, x, y, center);
                }
            }
        }

        private static void DrawCurvedCenterMarker(
            Color32[] pixels,
            int samples)
        {
            const double centerPngY = 46.255;
            const double centerX = 199.5;
            double length = Math.Max(LocalPreferencesPolicy.CenterMarkerLengthMinimum, Math.Min(LocalPreferencesPolicy.CenterMarkerLengthMaximum, CenterMarkerLength));
            double radius = Math.Max(1.0, Math.Min(9.0, CenterMarkerWidth * 0.5));
            double y1 = centerPngY + (length * 0.5);
            double y2 = centerPngY - (length * 0.5);
            Color32 marker = MarkerColor();

            int left = (int)Math.Floor(centerX - radius - 1.0);
            int right = (int)Math.Ceiling(centerX + radius + 1.0);
            int minPngY = (int)Math.Floor(y2 - radius - 1.0);
            int maxPngY = (int)Math.Ceiling(y1 + radius + 1.0);

            for (int pngY = minPngY; pngY <= maxPngY; pngY++)
            {
                if (pngY < 0 || pngY >= Height)
                    continue;

                for (int x = left; x <= right; x++)
                {
                    if (x < 0 || x >= Width)
                        continue;

                    double coverage = CapsuleCoverage(
                        x,
                        pngY,
                        samples,
                        centerX,
                        y1,
                        centerX,
                        y2,
                        radius);

                    if (coverage <= 0.0)
                        continue;

                    Color32 covered = marker;
                    covered.a = ToByte((marker.a / 255.0) * coverage);
                    SetPngPixel(pixels, x, pngY, covered);
                }
            }
        }

        private static double CapsuleCoverage(
            int pixelX,
            int pixelY,
            int samples,
            double x1,
            double y1,
            double x2,
            double y2,
            double radius)
        {
            int hit = 0;
            int total = samples * samples;
            double radiusSquared = radius * radius;

            for (int sy = 0; sy < samples; sy++)
            {
                double y = pixelY + ((sy + 0.5) / samples);
                for (int sx = 0; sx < samples; sx++)
                {
                    double x = pixelX + ((sx + 0.5) / samples);
                    if (DistanceToSegmentSquared(x, y, x1, y1, x2, y2) <= radiusSquared)
                        hit++;
                }
            }

            return total <= 0 ? 0.0 : (double)hit / total;
        }

        private static Color32 MarkerColor()
        {
            return new Color32(
                255,
                255,
                255,
                ToByte(Math.Max(0f, Math.Min(1f, CenterMarkerAlpha))));
        }

        private static byte ToByte(double normalized)
        {
            double clamped = Math.Max(0.0, Math.Min(1.0, normalized));
            return (byte)Math.Round(clamped * 255.0, MidpointRounding.AwayFromZero);
        }

        private static double DistanceToSegmentSquared(
            double px,
            double py,
            double x1,
            double y1,
            double x2,
            double y2)
        {
            double vx = x2 - x1;
            double vy = y2 - y1;
            double wx = px - x1;
            double wy = py - y1;
            double lengthSquared = (vx * vx) + (vy * vy);

            if (lengthSquared <= 0.000001)
                return (wx * wx) + (wy * wy);

            double t = ((wx * vx) + (wy * vy)) / lengthSquared;
            if (t < 0.0) t = 0.0;
            if (t > 1.0) t = 1.0;

            double dx = px - (x1 + (vx * t));
            double dy = py - (y1 + (vy * t));
            return (dx * dx) + (dy * dy);
        }

    }
}
