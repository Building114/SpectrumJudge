using System;

namespace SpectrumJudge.Core
{
    public static class MeterCoordinateMath
    {
        public static double StraightPixelToMeterAngle(
            double pixelX,
            double centerX = 199.5,
            double pixelsPerDegree = 2.5)
        {
            if (double.IsNaN(pixelX) || double.IsInfinity(pixelX))
                throw new ArgumentOutOfRangeException(nameof(pixelX));
            if (double.IsNaN(centerX) || double.IsInfinity(centerX))
                throw new ArgumentOutOfRangeException(nameof(centerX));
            if (double.IsNaN(pixelsPerDegree) ||
                double.IsInfinity(pixelsPerDegree) ||
                pixelsPerDegree <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(pixelsPerDegree));
            }

            return (pixelX - centerX) / pixelsPerDegree;
        }

        public static double NativeTickAngleToRuleAngle(
            double nativeMeterAngle,
            double countedBoundaryDegrees)
        {
            if (double.IsNaN(nativeMeterAngle) || double.IsInfinity(nativeMeterAngle))
                throw new ArgumentOutOfRangeException(nameof(nativeMeterAngle));
            if (double.IsNaN(countedBoundaryDegrees) ||
                double.IsInfinity(countedBoundaryDegrees) ||
                countedBoundaryDegrees <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(countedBoundaryDegrees));
            }

            // CalculateTickColor uses the opposite signed axis from the rule
            // space used by the generated meter and judgement pipeline.
            return -nativeMeterAngle * countedBoundaryDegrees / 60.0;
        }

        public static double PngYToTextureY(
            double pngY,
            double textureHeight)
        {
            if (double.IsNaN(pngY) || double.IsInfinity(pngY))
                throw new ArgumentOutOfRangeException(nameof(pngY));
            if (double.IsNaN(textureHeight) ||
                double.IsInfinity(textureHeight) ||
                textureHeight <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(textureHeight));
            }

            return (textureHeight - 1.0) - pngY;
        }

        public static int PngRowToTextureRow(
            int pngY,
            int textureHeight)
        {
            if (textureHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(textureHeight));
            if (pngY < 0 || pngY >= textureHeight)
                throw new ArgumentOutOfRangeException(nameof(pngY));

            return textureHeight - 1 - pngY;
        }

        public static double CurvedFixturePixelToMeterAngle(
            double pixelX,
            double pngY,
            double centerX = 199.5,
            double centerPngY = 198.255)
        {
            if (double.IsNaN(pixelX) || double.IsInfinity(pixelX))
                throw new ArgumentOutOfRangeException(nameof(pixelX));
            if (double.IsNaN(pngY) || double.IsInfinity(pngY))
                throw new ArgumentOutOfRangeException(nameof(pngY));
            if (double.IsNaN(centerX) || double.IsInfinity(centerX))
                throw new ArgumentOutOfRangeException(nameof(centerX));
            if (double.IsNaN(centerPngY) || double.IsInfinity(centerPngY))
                throw new ArgumentOutOfRangeException(nameof(centerPngY));

            double dx = pixelX - centerX;
            double dy = centerPngY - pngY;
            // Keep the same timing convention as the straight fixture:
            // screen-left is early/negative, screen-right is late/positive.
            return Math.Atan2(dx, dy) * (180.0 / Math.PI);
        }
    }
}
