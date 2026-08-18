using System;
using System.Globalization;
using System.Text;

namespace SpectrumJudge.Core
{
    public sealed class JudgementTextTemplateContext
    {
        public JudgementFacts Facts { get; }
        public string VanillaText { get; }
        public string RuleId { get; }
        public string RuleName { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }

        public JudgementTextTemplateContext(
            JudgementFacts facts,
            string vanillaText,
            string ruleId,
            string ruleName,
            int playerId,
            int tileIndex)
        {
            Facts = facts ?? throw new ArgumentNullException(nameof(facts));
            VanillaText = vanillaText ?? string.Empty;
            RuleId = ruleId ?? string.Empty;
            RuleName = ruleName ?? string.Empty;
            PlayerId = playerId;
            TileIndex = tileIndex;
        }
    }

    public static class JudgementTextTemplateEngine
    {
        public static string Render(
            string template,
            JudgementTextTemplateContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            string source = template ?? string.Empty;
            if (source.Length == 0)
                return string.Empty;

            var output = new StringBuilder(source.Length + 16);
            int index = 0;

            while (index < source.Length)
            {
                char current = source[index];

                if (current == '{' && index + 1 < source.Length && source[index + 1] == '{')
                {
                    output.Append('{');
                    index += 2;
                    continue;
                }

                if (current == '}' && index + 1 < source.Length && source[index + 1] == '}')
                {
                    output.Append('}');
                    index += 2;
                    continue;
                }

                if (current != '{')
                {
                    output.Append(current);
                    index++;
                    continue;
                }

                int end = source.IndexOf('}', index + 1);
                if (end < 0)
                {
                    output.Append(source, index, source.Length - index);
                    break;
                }

                string expression = source.Substring(index + 1, end - index - 1);
                string replacement;
                if (TryResolve(expression, context, out replacement))
                {
                    output.Append(replacement);
                }
                else
                {
                    output.Append(source, index, end - index + 1);
                }

                index = end + 1;
            }

            return output.ToString();
        }

        private static bool TryResolve(
            string expression,
            JudgementTextTemplateContext context,
            out string value)
        {
            value = string.Empty;
            if (string.IsNullOrWhiteSpace(expression))
                return false;

            string token = expression;
            string format = null;
            int separator = expression.IndexOf(':');
            if (separator >= 0)
            {
                token = expression.Substring(0, separator);
                format = expression.Substring(separator + 1);
            }

            token = token.Trim().ToLowerInvariant();

            switch (token)
            {
                case "vanilla":
                    value = context.VanillaText;
                    return true;
                case "vanilla_id":
                    value = context.Facts.VanillaHitMargin;
                    return true;
                case "judge":
                case "rule":
                    value = context.RuleName;
                    return true;
                case "rule_id":
                    value = context.RuleId;
                    return true;
                case "player":
                    value = context.PlayerId.ToString(CultureInfo.InvariantCulture);
                    return true;
                case "tile":
                    value = context.TileIndex.ToString(CultureInfo.InvariantCulture);
                    return true;
                case "ms":
                    value = FormatNumber(context.Facts.Milliseconds, format);
                    return true;
                case "ms_abs":
                    value = FormatNumber(Math.Abs(context.Facts.Milliseconds), format);
                    return true;
                case "angle":
                    value = FormatNumber(context.Facts.AngleDegrees, format);
                    return true;
                case "angle_abs":
                    value = FormatNumber(Math.Abs(context.Facts.AngleDegrees), format);
                    return true;
                default:
                    return false;
            }
        }

        private static string FormatNumber(double value, string format)
        {
            if (string.IsNullOrWhiteSpace(format))
                return value.ToString("0.###", CultureInfo.InvariantCulture);

            string normalized = NormalizeSignedFormat(format.Trim());
            try
            {
                return value.ToString(normalized, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                return value.ToString("0.###", CultureInfo.InvariantCulture);
            }
        }

        private static string NormalizeSignedFormat(string format)
        {
            if (format.Length > 1 &&
                format[0] == '+' &&
                format.IndexOf(';') < 0)
            {
                string body = format.Substring(1);
                return format + ";-" + body + ";" + body;
            }

            return format;
        }
    }
}
