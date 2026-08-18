namespace SpectrumJudge.Core
{
    public sealed class RulePatch
    {
        public static readonly RulePatch Empty = new RulePatch();

        public OptionalValue<string> Text { get; }
        public OptionalValue<string> ColorSpec { get; }

        public RulePatch(
            OptionalValue<string> text = null,
            OptionalValue<string> colorSpec = null)
        {
            Text = text ?? OptionalValue<string>.Unset;
            ColorSpec = colorSpec ?? OptionalValue<string>.Unset;
        }
    }

    public sealed class JudgementDefaults
    {
        public OptionalValue<string> Text { get; }
        public OptionalValue<string> ColorSpec { get; }

        public JudgementDefaults(
            OptionalValue<string> text = null,
            OptionalValue<string> colorSpec = null)
        {
            Text = text ?? OptionalValue<string>.Unset;
            ColorSpec = colorSpec ?? OptionalValue<string>.Unset;
        }
    }
}
