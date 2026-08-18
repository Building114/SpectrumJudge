using System;
using System.Globalization;

namespace SpectrumJudge.Core
{
    public enum ColorSpecKind
    {
        Solid = 0,
        Gradient = 1,
        Spectrum = 2,
        Rainbow = 3
    }

    public sealed class RgbaColor
    {
        public double R { get; }
        public double G { get; }
        public double B { get; }
        public double A { get; }

        public RgbaColor(double r, double g, double b, double a = 1.0)
        {
            R = Clamp01(r);
            G = Clamp01(g);
            B = Clamp01(b);
            A = Clamp01(a);
        }

        public static RgbaColor Lerp(RgbaColor a, RgbaColor b, double t)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (b == null) throw new ArgumentNullException(nameof(b));
            t = Clamp01(t);
            return new RgbaColor(
                a.R + ((b.R - a.R) * t),
                a.G + ((b.G - a.G) * t),
                a.B + ((b.B - a.B) * t),
                a.A + ((b.A - a.A) * t));
        }

        public static RgbaColor FromHsv(double hue, double saturation, double value, double alpha = 1.0)
        {
            hue -= Math.Floor(hue);
            saturation = Clamp01(saturation);
            value = Clamp01(value);

            if (saturation <= 0.0)
                return new RgbaColor(value, value, value, alpha);

            double scaled = hue * 6.0;
            int sector = (int)Math.Floor(scaled);
            double fraction = scaled - sector;
            double p = value * (1.0 - saturation);
            double q = value * (1.0 - (saturation * fraction));
            double t = value * (1.0 - (saturation * (1.0 - fraction)));

            switch (sector % 6)
            {
                case 0: return new RgbaColor(value, t, p, alpha);
                case 1: return new RgbaColor(q, value, p, alpha);
                case 2: return new RgbaColor(p, value, t, alpha);
                case 3: return new RgbaColor(p, q, value, alpha);
                case 4: return new RgbaColor(t, p, value, alpha);
                default: return new RgbaColor(value, p, q, alpha);
            }
        }

        private static double Clamp01(double value)
        {
            if (double.IsNaN(value)) return 0.0;
            if (value < 0.0) return 0.0;
            if (value > 1.0) return 1.0;
            return value;
        }
    }

    public sealed class ColorEvaluationContext
    {
        public double AngleDegrees { get; }
        public double Milliseconds { get; }
        public double TimeSeconds { get; }

        public ColorEvaluationContext(
            double angleDegrees,
            double milliseconds,
            double timeSeconds)
        {
            AngleDegrees = angleDegrees;
            Milliseconds = milliseconds;
            TimeSeconds = double.IsNaN(timeSeconds) || double.IsInfinity(timeSeconds)
                ? 0.0
                : timeSeconds;
        }

        public double Select(TimingUnit unit)
        {
            return unit == TimingUnit.AngleDegrees
                ? AngleDegrees
                : Milliseconds;
        }
    }

    public sealed class ParsedColorSpec
    {
        public ColorSpecKind Kind { get; }
        public TimingUnit Unit { get; }
        public double Minimum { get; }
        public double Maximum { get; }
        public RgbaColor StartColor { get; }
        public RgbaColor EndColor { get; }
        public double AnimationSpeed { get; }
        public double Alpha { get; }

        public bool IsAnimated => Kind == ColorSpecKind.Rainbow && AnimationSpeed != 0.0;
        public bool DependsOnMilliseconds =>
            Kind != ColorSpecKind.Solid && Unit == TimingUnit.Milliseconds;

        internal ParsedColorSpec(
            ColorSpecKind kind,
            TimingUnit unit,
            double minimum,
            double maximum,
            RgbaColor startColor,
            RgbaColor endColor,
            double animationSpeed,
            double alpha)
        {
            Kind = kind;
            Unit = unit;
            Minimum = minimum;
            Maximum = maximum;
            StartColor = startColor;
            EndColor = endColor;
            AnimationSpeed = animationSpeed;
            Alpha = alpha < 0.0 ? 0.0 : alpha > 1.0 ? 1.0 : alpha;
        }

        public RgbaColor Evaluate(ColorEvaluationContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            if (Kind == ColorSpecKind.Solid)
                return StartColor;

            double value = context.Select(Unit);
            double t = Normalize(value, Minimum, Maximum);

            switch (Kind)
            {
                case ColorSpecKind.Gradient:
                    return RgbaColor.Lerp(StartColor, EndColor, t);

                case ColorSpecKind.Spectrum:
                    return RgbaColor.FromHsv(t, 1.0, 1.0, Alpha);

                case ColorSpecKind.Rainbow:
                    return RgbaColor.FromHsv(
                        t + (context.TimeSeconds * AnimationSpeed),
                        1.0,
                        1.0,
                        Alpha);

                default:
                    return StartColor ?? new RgbaColor(1.0, 1.0, 1.0, Alpha);
            }
        }

        private static double Normalize(double value, double minimum, double maximum)
        {
            if (double.IsNaN(value))
                return 0.5;
            if (maximum <= minimum)
                return 0.5;
            double t = (value - minimum) / (maximum - minimum);
            if (t < 0.0) return 0.0;
            if (t > 1.0) return 1.0;
            return t;
        }
    }

    public static class ColorSpecParser
    {
        public static bool TryParse(string spec, out ParsedColorSpec parsed)
        {
            string ignored;
            return TryParse(spec, out parsed, out ignored);
        }

        public static bool TryParse(
            string spec,
            out ParsedColorSpec parsed,
            out string error)
        {
            parsed = null;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(spec))
            {
                error = "Color spec is empty.";
                return false;
            }

            string value = spec.Trim();
            RgbaColor solid;
            if (TryParseHex(value, out solid))
            {
                parsed = new ParsedColorSpec(
                    ColorSpecKind.Solid,
                    TimingUnit.AngleDegrees,
                    0.0,
                    1.0,
                    solid,
                    solid,
                    0.0,
                    solid.A);
                return true;
            }

            string name;
            string[] args;
            if (!TrySplitFunction(value, out name, out args))
            {
                error = "Unsupported color spec: " + value;
                return false;
            }

            if (string.Equals(name, "gradient", StringComparison.OrdinalIgnoreCase))
                return TryParseGradient(args, out parsed, out error);

            if (string.Equals(name, "spectrum", StringComparison.OrdinalIgnoreCase))
                return TryParseSpectrum(args, false, out parsed, out error);

            if (string.Equals(name, "rainbow", StringComparison.OrdinalIgnoreCase))
                return TryParseSpectrum(args, true, out parsed, out error);

            error = "Unknown color function: " + name;
            return false;
        }

        public static bool IsAnimated(string spec)
        {
            ParsedColorSpec parsed;
            return TryParse(spec, out parsed) && parsed.IsAnimated;
        }

        public static bool DependsOnMilliseconds(string spec)
        {
            ParsedColorSpec parsed;
            return TryParse(spec, out parsed) && parsed.DependsOnMilliseconds;
        }

        private static bool TryParseGradient(
            string[] args,
            out ParsedColorSpec parsed,
            out string error)
        {
            parsed = null;
            error = string.Empty;

            if (args.Length != 5)
            {
                error = "gradient(unit,min,max,colorA,colorB) requires 5 arguments.";
                return false;
            }

            TimingUnit unit;
            double minimum;
            double maximum;
            RgbaColor start;
            RgbaColor end;

            if (!TimingUnitCodec.TryParse(args[0], out unit) ||
                !TryParseDouble(args[1], out minimum) ||
                !TryParseDouble(args[2], out maximum) ||
                !TryParseHex(args[3], out start) ||
                !TryParseHex(args[4], out end))
            {
                error = "Invalid gradient arguments.";
                return false;
            }

            if (!ValidateRange(minimum, maximum, out error))
                return false;

            parsed = new ParsedColorSpec(
                ColorSpecKind.Gradient,
                unit,
                minimum,
                maximum,
                start,
                end,
                0.0,
                1.0);
            return true;
        }

        private static bool TryParseSpectrum(
            string[] args,
            bool animated,
            out ParsedColorSpec parsed,
            out string error)
        {
            parsed = null;
            error = string.Empty;

            int minimumCount = animated ? 4 : 3;
            int maximumCount = animated ? 5 : 4;
            if (args.Length < minimumCount || args.Length > maximumCount)
            {
                error = animated
                    ? "rainbow(unit,min,max,speed[,alpha]) requires 4 or 5 arguments."
                    : "spectrum(unit,min,max[,alpha]) requires 3 or 4 arguments.";
                return false;
            }

            TimingUnit unit;
            double minimum;
            double maximum;
            if (!TimingUnitCodec.TryParse(args[0], out unit) ||
                !TryParseDouble(args[1], out minimum) ||
                !TryParseDouble(args[2], out maximum))
            {
                error = "Invalid spectrum/rainbow range.";
                return false;
            }

            if (!ValidateRange(minimum, maximum, out error))
                return false;

            double speed = 0.0;
            double alpha = 1.0;

            if (animated)
            {
                if (!TryParseDouble(args[3], out speed) ||
                    double.IsNaN(speed) ||
                    double.IsInfinity(speed))
                {
                    error = "Invalid rainbow speed.";
                    return false;
                }

                if (args.Length == 5 && !TryParseAlpha(args[4], out alpha))
                {
                    error = "Invalid rainbow alpha.";
                    return false;
                }
            }
            else if (args.Length == 4 && !TryParseAlpha(args[3], out alpha))
            {
                error = "Invalid spectrum alpha.";
                return false;
            }

            parsed = new ParsedColorSpec(
                animated ? ColorSpecKind.Rainbow : ColorSpecKind.Spectrum,
                unit,
                minimum,
                maximum,
                null,
                null,
                speed,
                alpha);
            return true;
        }

        private static bool TrySplitFunction(
            string value,
            out string name,
            out string[] args)
        {
            name = string.Empty;
            args = null;

            int open = value.IndexOf('(');
            if (open <= 0 || !value.EndsWith(")", StringComparison.Ordinal))
                return false;

            name = value.Substring(0, open).Trim();
            string body = value.Substring(open + 1, value.Length - open - 2);
            string[] raw = body.Split(',');
            args = new string[raw.Length];
            for (int i = 0; i < raw.Length; i++)
                args[i] = raw[i].Trim();
            return true;
        }

        private static bool TryParseDouble(string value, out double result)
        {
            return double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out result);
        }

        private static bool TryParseAlpha(string value, out double alpha)
        {
            if (!TryParseDouble(value, out alpha) ||
                double.IsNaN(alpha) ||
                double.IsInfinity(alpha) ||
                alpha < 0.0 ||
                alpha > 1.0)
            {
                alpha = 1.0;
                return false;
            }
            return true;
        }

        private static bool ValidateRange(
            double minimum,
            double maximum,
            out string error)
        {
            if (double.IsNaN(minimum) || double.IsNaN(maximum) ||
                double.IsInfinity(minimum) || double.IsInfinity(maximum) ||
                maximum <= minimum)
            {
                error = "Color range requires finite min < max.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static bool TryParseHex(string value, out RgbaColor color)
        {
            color = null;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string hex = value.Trim();
            if (hex.StartsWith("#", StringComparison.Ordinal))
                hex = hex.Substring(1);

            if (hex.Length != 6 && hex.Length != 8)
                return false;

            byte r;
            byte g;
            byte b;
            byte a = 255;
            if (!byte.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r) ||
                !byte.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g) ||
                !byte.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b))
                return false;

            if (hex.Length == 8 &&
                !byte.TryParse(hex.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a))
                return false;

            color = new RgbaColor(
                r / 255.0,
                g / 255.0,
                b / 255.0,
                a / 255.0);
            return true;
        }
    }
}
