using System;

namespace SpectrumJudge.Core
{
    public sealed class NumericInterval
    {
        public double Minimum { get; }
        public double Maximum { get; }
        public bool IncludeMinimum { get; }
        public bool IncludeMaximum { get; }

        public bool IsPoint =>
            Minimum == Maximum &&
            IncludeMinimum &&
            IncludeMaximum;

        public bool IsEmpty =>
            Minimum == Maximum &&
            (!IncludeMinimum || !IncludeMaximum);

        public NumericInterval(
            double minimum,
            double maximum,
            bool includeMinimum,
            bool includeMaximum)
        {
            if (double.IsNaN(minimum))
                throw new ArgumentOutOfRangeException(nameof(minimum), "范围下限不能是 NaN。");
            if (double.IsNaN(maximum))
                throw new ArgumentOutOfRangeException(nameof(maximum), "范围上限不能是 NaN。");
            if (minimum > maximum)
                throw new ArgumentException("范围下限不能大于上限。");

            Minimum = minimum;
            Maximum = maximum;
            IncludeMinimum = includeMinimum;
            IncludeMaximum = includeMaximum;
        }

        public bool Contains(double value)
        {
            if (double.IsNaN(value))
                return false;

            bool lower = IncludeMinimum ? value >= Minimum : value > Minimum;
            bool upper = IncludeMaximum ? value <= Maximum : value < Maximum;
            return lower && upper;
        }

        public override string ToString()
        {
            return string.Concat(
                IncludeMinimum ? "[" : "(",
                Minimum.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
                ",",
                Maximum.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
                IncludeMaximum ? "]" : ")");
        }
    }
}
