using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SpectrumJudge.Core
{
    public static class ResultTemplateEngine
    {
        private static readonly Regex TokenRegex =
            new Regex(@"\{([^{}]+)\}", RegexOptions.Compiled);

        public static void ValidateTemplate(string template)
        {
            if (string.IsNullOrEmpty(template))
                return;

            MatchCollection matches = TokenRegex.Matches(template);
            for (int i = 0; i < matches.Count; i++)
            {
                string token = matches[i].Groups[1].Value;
                ValidateNumericFormat(token, "mean_ms");
                ValidateNumericFormat(token, "mean_abs_ms");
                ValidateNumericFormat(token, "max_early_ms");
                ValidateNumericFormat(token, "max_late_ms");
            }
        }

        public static string Render(
            string template,
            ResultTemplateContext context)
        {
            if (template == null)
                return string.Empty;

            context = context ?? new ResultTemplateContext(StatisticsSnapshot.Empty);

            return TokenRegex.Replace(
                template,
                match =>
                {
                    string token = match.Groups[1].Value;
                    string value;

                    return TryResolve(token, context, out value)
                        ? value
                        : match.Value;
                });
        }

        private static bool TryResolve(
            string token,
            ResultTemplateContext context,
            out string value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(token))
                return false;

            StatisticsSnapshot stats = context.Statistics;

            if (string.Equals(token, "count", StringComparison.OrdinalIgnoreCase))
            {
                value = stats.JudgementCount.ToString(CultureInfo.InvariantCulture);
                return true;
            }

            if (TryNumericToken(token, "mean_ms", stats.MeanMilliseconds, stats.HasJudgements, out value))
                return true;

            if (TryNumericToken(token, "mean_abs_ms", stats.MeanAbsoluteMilliseconds, stats.HasJudgements, out value))
                return true;

            if (TryNullableNumericToken(token, "max_early_ms", stats.MaxEarlyMilliseconds, out value))
                return true;

            if (TryNullableNumericToken(token, "max_late_ms", stats.MaxLateMilliseconds, out value))
                return true;

            const string vanillaPrefix = "vanilla:";
            if (token.StartsWith(vanillaPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string key = token.Substring(vanillaPrefix.Length);
                value = stats.GetVanillaHitMarginCount(key).ToString(CultureInfo.InvariantCulture);
                return true;
            }

            const string rulePrefix = "rule:";
            if (token.StartsWith(rulePrefix, StringComparison.OrdinalIgnoreCase))
            {
                string key = token.Substring(rulePrefix.Length);
                value = stats.GetMatchedRuleCount(key).ToString(CultureInfo.InvariantCulture);
                return true;
            }

            const string primaryPrefix = "primary:";
            if (token.StartsWith(primaryPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string key = token.Substring(primaryPrefix.Length);
                value = stats.GetPrimaryRuleCount(key).ToString(CultureInfo.InvariantCulture);
                return true;
            }

            const string counterPrefix = "counter:";
            if (token.StartsWith(counterPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string key = token.Substring(counterPrefix.Length);
                long counter;
                if (!context.TryGetCounter(key, out counter))
                    counter = 0;

                value = counter.ToString(CultureInfo.InvariantCulture);
                return true;
            }


            return false;
        }

        private static bool TryNumericToken(
            string token,
            string name,
            double number,
            bool hasValue,
            out string value)
        {
            value = null;

            if (string.Equals(token, name, StringComparison.OrdinalIgnoreCase))
            {
                value = hasValue
                    ? number.ToString("0.###", CultureInfo.InvariantCulture)
                    : string.Empty;
                return true;
            }

            string prefix = name + ":";
            if (!token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;

            string format = token.Substring(prefix.Length);
            value = hasValue
                ? FormatNumber(number, format)
                : string.Empty;

            return true;
        }

        private static string FormatNumber(double value, string format)
        {
            string effective = string.IsNullOrWhiteSpace(format) ? "0.###" : format;
            try
            {
                return value.ToString(effective, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                return value.ToString("0.###", CultureInfo.InvariantCulture);
            }
        }

        private static void ValidateNumericFormat(string token, string name)
        {
            string prefix = name + ":";
            if (!token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return;

            string format = token.Substring(prefix.Length);
            if (string.IsNullOrWhiteSpace(format))
                return;

            try
            {
                0.0.ToString(format, CultureInfo.InvariantCulture);
            }
            catch (FormatException ex)
            {
                throw new FormatException(
                    "结算模板里的 {" + token + "} 数字格式看不懂。",
                    ex);
            }
        }

        private static bool TryNullableNumericToken(
            string token,
            string name,
            double? number,
            out string value)
        {
            value = null;

            if (string.Equals(token, name, StringComparison.OrdinalIgnoreCase))
            {
                value = number.HasValue
                    ? number.Value.ToString("0.###", CultureInfo.InvariantCulture)
                    : string.Empty;
                return true;
            }

            string prefix = name + ":";
            if (!token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;

            string format = token.Substring(prefix.Length);
            value = number.HasValue
                ? FormatNumber(number.Value, format)
                : string.Empty;

            return true;
        }
    }
}
