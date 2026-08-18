using System;

namespace SpectrumJudge.Core
{
    public static class VanillaJudgementText
    {
        public const string Token = "{vanilla}";

        public static string CanonicalEnglish(string hitMargin)
        {
            if (string.IsNullOrWhiteSpace(hitMargin))
                return string.Empty;

            switch (hitMargin.Trim())
            {
                case "TooEarly": return "Early!!";
                case "VeryEarly":
                case "Early": return "Early!";
                case "EarlyPerfect":
                case "EPerfect": return "EPerfect!";
                case "Perfect": return "Perfect!";
                case "LatePerfect":
                case "LPerfect": return "LPerfect!";
                case "VeryLate":
                case "Late": return "Late!";
                case "TooLate": return "Late!!";
                default: return hitMargin;
            }
        }
    }
}
