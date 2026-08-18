using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static class VisualColorRuntime
    {
        private sealed class CacheEntry
        {
            public bool Valid;
            public ParsedColorSpec Parsed;
            public string Error;
        }

        private static readonly object Gate = new object();
        private static readonly Dictionary<string, CacheEntry> Cache =
            new Dictionary<string, CacheEntry>(StringComparer.Ordinal);

        private static bool _hasAnimatedSpecs;
        private static bool _hasMillisecondsSpecs;

        internal static bool HasAnimatedSpecs
        {
            get { lock (Gate) return _hasAnimatedSpecs; }
        }

        internal static bool HasMillisecondsDependentSpecs
        {
            get { lock (Gate) return _hasMillisecondsSpecs; }
        }

        internal static void ApplyProfile(SpectrumProfile profile)
        {
            bool animated = false;
            bool milliseconds = false;

            lock (Gate)
                Cache.Clear();

            if (profile != null && profile.Rules != null)
            {
                for (int i = 0; i < profile.Rules.Count; i++)
                {
                    ProfileRule rule = profile.Rules[i];
                    if (rule == null || !rule.ColorSet || string.IsNullOrWhiteSpace(rule.Color))
                        continue;

                    ParsedColorSpec parsed;
                    if (TryGetParsed(rule.Color, out parsed))
                    {
                        animated |= parsed.IsAnimated;
                        milliseconds |= parsed.DependsOnMilliseconds;
                    }
                }
            }

            lock (Gate)
            {
                _hasAnimatedSpecs = animated;
                _hasMillisecondsSpecs = milliseconds;
            }
        }

        internal static bool TryEvaluate(
            string spec,
            double angleDegrees,
            double milliseconds,
            double timeSeconds,
            out Color color)
        {
            color = Color.white;

            ParsedColorSpec parsed;
            if (!TryGetParsed(spec, out parsed))
                return false;

            try
            {
                RgbaColor rgba = parsed.Evaluate(
                    new ColorEvaluationContext(
                        angleDegrees,
                        milliseconds,
                        timeSeconds));

                color = new Color(
                    (float)rgba.R,
                    (float)rgba.G,
                    (float)rgba.B,
                    (float)rgba.A);

                return true;
            }
            catch
            {
                return false;
            }
        }

        internal static bool TryEvaluateNow(
            string spec,
            double angleDegrees,
            double milliseconds,
            out Color color)
        {
            return TryEvaluate(
                spec,
                angleDegrees,
                milliseconds,
                Time.unscaledTime,
                out color);
        }

        internal static bool TryParseSolid(string spec, out Color color)
        {
            color = Color.white;
            ParsedColorSpec parsed;
            if (!TryGetParsed(spec, out parsed) || parsed.Kind != ColorSpecKind.Solid)
                return false;

            RgbaColor rgba = parsed.Evaluate(new ColorEvaluationContext(0.0, 0.0, 0.0));
            color = new Color((float)rgba.R, (float)rgba.G, (float)rgba.B, (float)rgba.A);
            return true;
        }

        private static bool TryGetParsed(string spec, out ParsedColorSpec parsed)
        {
            parsed = null;
            if (string.IsNullOrWhiteSpace(spec))
                return false;

            string key = spec.Trim();
            CacheEntry entry;

            lock (Gate)
            {
                if (Cache.TryGetValue(key, out entry))
                {
                    parsed = entry.Parsed;
                    return entry.Valid;
                }
            }

            string error;
            ParsedColorSpec value;
            bool valid = ColorSpecParser.TryParse(key, out value, out error);
            entry = new CacheEntry
            {
                Valid = valid,
                Parsed = value,
                Error = error ?? string.Empty
            };

            lock (Gate)
            {
                Cache[key] = entry;
            }

            if (valid)
            {
                parsed = value;
                return true;
            }

            return false;
        }
    }
}
