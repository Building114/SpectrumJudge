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
        private static float AnimationRefreshInterval()
        {
            return 1f / MeterAnimationQualityPolicy.GetRefreshRateHz(AnimationQuality);
        }

        private static Color32[] TransparentPixels()
        {
            return new Color32[Width * Height];
        }

        private static GeneratedMeter BuildSprite(Color32[] pixels, string name)
        {
            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            texture.name = name + "_Texture";
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.SetPixels32(pixels);
            texture.Apply(false, false);

            var sprite = Sprite.Create(
                texture,
                new Rect(0, 0, Width, Height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = name + "_Sprite";

            return new GeneratedMeter
            {
                Texture = texture,
                Sprite = sprite,
                Version = _version
            };
        }

        private static Color32 ResolveColor(double angle, bool edgeCap)
        {
            if (OwnershipProofMode)
            {
                int band = (int)Math.Floor((angle + 60.0) / 8.0);
                return band % 2 == 0
                    ? new Color32(255, 0, 220, 255)
                    : new Color32(0, 255, 255, 255);
            }

            double milliseconds = 0.0;
            if (_bpmTimesSpeed > 0.0 && _conductorPitch > 0.0)
            {
                milliseconds = TimingMath.SignedMilliseconds(
                    angle,
                    _bpmTimesSpeed,
                    _conductorPitch);
            }

            try
            {
                ResolvedJudgement resolved = Resolver.Resolve(
                    RuntimeRuleStore.GetSnapshot(),
                    new JudgementFacts(angle, milliseconds, string.Empty));

                Color parsed;
                bool usableRuleColor =
                    resolved.ColorSpec.IsSet &&
                    (!edgeCap || !string.IsNullOrEmpty(resolved.ColorSpec.SourceRuleId));
                if (usableRuleColor &&
                    VisualColorRuntime.TryEvaluate(
                        resolved.ColorSpec.Value,
                        angle,
                        milliseconds,
                        _generationTime,
                        out parsed))
                {
                    return (Color32)parsed;
                }
            }
            catch
            {
            }

            Color fallback;
            if (edgeCap)
            {
                if (VisualColorRuntime.TryEvaluate(
                    EdgeCapsFallbackColor,
                    angle,
                    milliseconds,
                    _generationTime,
                    out fallback))
                {
                    return (Color32)fallback;
                }

                return new Color32(255, 0, 0, 255);
            }

            if (VisualColorRuntime.TryEvaluate(
                Builtin121Preset.ColorForAngle(angle),
                angle,
                milliseconds,
                _generationTime,
                out fallback))
            {
                return (Color32)fallback;
            }

            return new Color32(255, 255, 255, 255);
        }

        private static bool InsideRoundedRect(int x, int y, int left, int bottom, int right, int top, int radius)
        {
            if (x >= left + radius && x <= right - radius)
                return true;
            if (y >= bottom + radius && y <= top - radius)
                return true;

            int cornerX = x < left + radius ? left + radius : right - radius;
            int cornerY = y < bottom + radius ? bottom + radius : top - radius;
            int dx = x - cornerX;
            int dy = y - cornerY;
            return (dx * dx) + (dy * dy) <= radius * radius;
        }

        private static void SetPngPixel(
            Color32[] pixels,
            int x,
            int pngY,
            Color32 color)
        {
            if (x < 0 || x >= Width || pngY < 0 || pngY >= Height)
                return;

            int textureY = MeterCoordinateMath.PngRowToTextureRow(pngY, Height);
            SetPixel(pixels, x, textureY, color);
        }

        private static void SetPixel(Color32[] pixels, int x, int y, Color32 color)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return;
            pixels[(y * Width) + x] = color;
        }

        private static void Log(string message)
        {
            Action<string> log = _log;
            if (log != null)
                log(message);
        }
    }
}
