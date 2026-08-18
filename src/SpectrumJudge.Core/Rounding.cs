using System;
using System.Globalization;

namespace SpectrumJudge.Core
{
    public enum RuleRoundingMode
    {
        AwayFromZero = 0,
        ToEven = 1,
        TowardZero = 2,
        Floor = 3,
        Ceiling = 4
    }

    public sealed class RoundingSpec
    {
        public static readonly RoundingSpec Disabled =
            new RoundingSpec(false, 0, RuleRoundingMode.AwayFromZero);

        public bool Enabled { get; }
        public int DecimalPlaces { get; }
        public RuleRoundingMode Mode { get; }

        public RoundingSpec(
            bool enabled,
            int decimalPlaces,
            RuleRoundingMode mode)
        {
            if (decimalPlaces < 0 || decimalPlaces > 15)
                throw new ArgumentOutOfRangeException(
                    nameof(decimalPlaces),
                    "Decimal places must be between 0 and 15.");

            if (!Enum.IsDefined(typeof(RuleRoundingMode), mode))
                throw new ArgumentOutOfRangeException(
                    nameof(mode),
                    "Rounding mode must be a defined RuleRoundingMode value.");

            Enabled = enabled;
            DecimalPlaces = decimalPlaces;
            Mode = mode;
        }

        public double Apply(double value)
        {
            return Enabled
                ? RoundingMath.Apply(value, DecimalPlaces, Mode)
                : value;
        }
    }

    public static class RoundingMath
    {
        public static double Apply(
            double value,
            int decimalPlaces,
            RuleRoundingMode mode)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return value;

            if (decimalPlaces < 0 || decimalPlaces > 15)
                throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

            switch (mode)
            {
                case RuleRoundingMode.AwayFromZero:
                    return Math.Round(
                        value,
                        decimalPlaces,
                        MidpointRounding.AwayFromZero);

                case RuleRoundingMode.ToEven:
                    return Math.Round(
                        value,
                        decimalPlaces,
                        MidpointRounding.ToEven);

                case RuleRoundingMode.TowardZero:
                    return ScaleRound(value, decimalPlaces, Math.Truncate);

                case RuleRoundingMode.Floor:
                    return ScaleRound(value, decimalPlaces, Math.Floor);

                case RuleRoundingMode.Ceiling:
                    return ScaleRound(value, decimalPlaces, Math.Ceiling);

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        private static double ScaleRound(
            double value,
            int decimalPlaces,
            Func<double, double> operation)
        {
            double scale = Math.Pow(10.0, decimalPlaces);
            double scaled = value * scale;

            if (double.IsInfinity(scaled))
                return value;

            return operation(scaled) / scale;
        }
    }

    public static class TimingDisplayFormatter
    {
        public static string Format(
            double value,
            int decimalPlaces,
            RuleRoundingMode mode)
        {
            double rounded = RoundingMath.Apply(
                value,
                decimalPlaces,
                mode);

            return rounded.ToString(
                "F" + decimalPlaces.ToString(CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture);
        }
    }
}
