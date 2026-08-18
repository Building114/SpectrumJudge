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
        private static GeneratedMeter GenerateStraight()
        {
            Color32[] pixels = TransparentPixels();
            Color32 background = new Color32(0, 0, 0, 85);

            for (int y = 67; y <= 132; y++)
            {
                for (int x = 35; x <= 364; x++)
                {
                    if (InsideRoundedRect(x, y, 35, 67, 364, 132, 10))
                        SetPixel(pixels, x, y, background);
                }
            }

            int meterLeft = EdgeCapsEnabled ? 41 : 49;
            int meterRight = EdgeCapsEnabled ? 357 : 349;
            for (int y = 94; y <= 105; y++)
            {
                for (int x = meterLeft; x <= meterRight; x++)
                {
                    double angle = MeterCoordinateMath.StraightPixelToMeterAngle(x + 0.5);
                    SetPixel(pixels, x, y, ResolveColor(angle, Math.Abs(angle) > 60.0));
                }
            }

            DrawStraightCenterMarker(pixels);

            return BuildSprite(pixels, "SpectrumJudge_Straight");
        }

        private static GeneratedMeter GenerateCurved()
        {
            Color32[] pixels = TransparentPixels();
            int samples = Math.Max(1, (int)CurvedAntialiasing);

            for (int pngY = 0; pngY < Height; pngY++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Color32 color = SampleCurvedPixel(x, pngY, samples);
                    if (color.a > 0)
                        SetPngPixel(pixels, x, pngY, color);
                }
            }

            DrawCurvedCenterMarker(pixels, samples);

            return BuildSprite(pixels, "SpectrumJudge_Curved");
        }

        private static Color32 SampleCurvedPixel(
            int pixelX,
            int pixelPngY,
            int samples)
        {
            const double cx = 199.5;
            const double cyPng = 198.255;
            const double backgroundAlpha = 85.0 / 255.0;

            double sumA = 0.0;
            double sumR = 0.0;
            double sumG = 0.0;
            double sumB = 0.0;
            int total = samples * samples;
            double colorLimit = EdgeCapsEnabled ? 63.2 : 60.0;

            for (int sy = 0; sy < samples; sy++)
            {
                double pngY = pixelPngY + ((sy + 0.5) / samples);

                for (int sx = 0; sx < samples; sx++)
                {
                    double x = pixelX + ((sx + 0.5) / samples);
                    double dx = x - cx;
                    double dy = cyPng - pngY;
                    double radius = Math.Sqrt((dx * dx) + (dy * dy));
                    double angle = MeterCoordinateMath.CurvedFixturePixelToMeterAngle(
                        x,
                        pngY,
                        cx,
                        cyPng);
                    double abs = Math.Abs(angle);

                    if (abs <= colorLimit && radius >= 145.0 && radius <= 157.0)
                    {
                        Color32 c = ResolveColor(angle, abs > 60.0);
                        double a = c.a / 255.0;
                        sumA += a;
                        sumR += (c.r / 255.0) * a;
                        sumG += (c.g / 255.0) * a;
                        sumB += (c.b / 255.0) * a;
                    }
                    else if (abs <= 67.0 && radius >= 135.0 && radius <= 181.0)
                    {
                        sumA += backgroundAlpha;
                    }
                }
            }

            if (sumA <= 0.000001)
                return new Color32(0, 0, 0, 0);

            double averageA = sumA / total;
            double inv = 1.0 / sumA;
            return new Color32(
                ToByte(sumR * inv),
                ToByte(sumG * inv),
                ToByte(sumB * inv),
                ToByte(averageA));
        }

    }
}
