using System;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class VanillaTextRuntime
    {
        internal static string Resolve(
            string hitMargin,
            string capturedText)
        {
            string captured = Normalize(capturedText);
            if (!string.IsNullOrEmpty(captured))
                return captured;

            string localized = TryGetLocalized(hitMargin);
            if (!string.IsNullOrEmpty(localized))
                return localized;

            return VanillaJudgementText.CanonicalEnglish(hitMargin);
        }

        internal static string ExpandTemplate(
            string template,
            RawJudgementEvent raw,
            ResolvedJudgement resolved,
            string capturedText)
        {
            if (raw == null || resolved == null)
                return template ?? string.Empty;

            string vanilla = Resolve(
                raw.VanillaHitMargin.ToString(),
                capturedText);

            var context = new JudgementTextTemplateContext(
                resolved.Facts,
                vanilla,
                resolved.PrimaryRuleId,
                resolved.PrimaryRuleName,
                raw.PlayerId,
                raw.TileIndex);

            return JudgementTextTemplateEngine.Render(
                template ?? string.Empty,
                context);
        }

        internal static string Expand(
            string text,
            string hitMargin,
            string capturedText)
        {
            string source = text ?? string.Empty;
            if (source.IndexOf(VanillaJudgementText.Token, StringComparison.Ordinal) < 0)
                return source;

            return source.Replace(
                VanillaJudgementText.Token,
                Resolve(hitMargin, capturedText));
        }

        internal static string ResolveRuleLabel(ProfileRule rule)
        {
            if (rule == null)
                return string.Empty;

            string template = rule.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(template))
                return rule.Name ?? string.Empty;

            if (ContainsPerHitToken(template))
                return string.IsNullOrWhiteSpace(rule.Name) ? rule.Id ?? string.Empty : rule.Name;

            string hitMargin = RuleNameToHitMargin(rule.Name);
            var context = new JudgementTextTemplateContext(
                new JudgementFacts(0.0, 0.0, hitMargin),
                Resolve(hitMargin, null),
                rule.Id,
                rule.Name,
                0,
                0);

            return JudgementTextTemplateEngine.Render(template, context);
        }

        private static bool ContainsPerHitToken(string template)
        {
            return template.IndexOf("{ms", StringComparison.OrdinalIgnoreCase) >= 0 ||
                template.IndexOf("{angle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                template.IndexOf("{player", StringComparison.OrdinalIgnoreCase) >= 0 ||
                template.IndexOf("{tile", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string RuleNameToHitMargin(string name)
        {
            return string.IsNullOrWhiteSpace(name)
                ? string.Empty
                : name.Trim();
        }

        private static string TryGetLocalized(string hitMargin)
        {
            if (string.IsNullOrWhiteSpace(hitMargin))
                return string.Empty;

            try
            {
                return Normalize(
                    RDString.Get(
                        "HitMargin." + hitMargin.Trim(),
                        null));
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "\u00A0")
                return string.Empty;
            return value.Trim();
        }
    }
}
