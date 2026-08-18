namespace SpectrumJudge.Api
{
    public sealed class ColorValueV1
    {
        public double R { get; }
        public double G { get; }
        public double B { get; }
        public double A { get; }

        internal ColorValueV1(double r, double g, double b, double a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }
    }
}
