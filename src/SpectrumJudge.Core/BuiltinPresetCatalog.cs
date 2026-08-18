using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public sealed class BuiltinPresetInfo
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }

        public BuiltinPresetInfo(string id, string name)
            : this(id, name, string.Empty)
        {
        }

        public BuiltinPresetInfo(
            string id,
            string name,
            string description)
        {
            Id = id ?? string.Empty;
            Name = name ?? string.Empty;
            Description = description ?? string.Empty;
        }
    }

    public static class BuiltinPresetCatalog
    {
        public const string OriginalApproxId = "builtin-original-approx-v1";
        public const string ContinuousSpectrumId = "builtin-continuous-spectrum-v1";
        public const string RainbowId = "builtin-rainbow-v1";

        private static readonly BuiltinPresetInfo[] Infos =
        {
            new BuiltinPresetInfo(
                Builtin121Preset.ProfileId,
                Builtin121Preset.ProfileName,
                "把 -60° 到 +60° 细分成 121 档，0° 单独处理。想要更细的判定就用它。"),
            new BuiltinPresetInfo(
                OriginalApproxId,
                "贴近原版",
                "只分 7 档，边界尽量贴近原版，文字和红黄绿配色也保留原来的感觉。"),
            new BuiltinPresetInfo(
                ContinuousSpectrumId,
                "连续光谱",
                "按击中偏差连续变色，中心单独处理。颜色不会自己流动。"),
            new BuiltinPresetInfo(
                RainbowId,
                "流动彩虹",
                "按击中偏差连续变色，同时让颜色随时间流动。正中保持冷白色。")
        };

        public static IReadOnlyList<BuiltinPresetInfo> GetInfos()
        {
            return Array.AsReadOnly(Infos);
        }

        public static BuiltinPresetInfo FindInfo(string presetId)
        {
            for (int i = 0; i < Infos.Length; i++)
            {
                if (string.Equals(
                    Infos[i].Id,
                    presetId,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return Infos[i];
                }
            }
            return null;
        }

        public static SpectrumProfile CreateEditableCopy(string presetId)
        {
            SpectrumProfile profile = Create(presetId);
            profile.ProfileId =
                "profile-" + Guid.NewGuid().ToString("N");
            return profile;
        }

        public static SpectrumProfile Create(string presetId)
        {
            if (string.Equals(
                presetId,
                Builtin121Preset.ProfileId,
                StringComparison.OrdinalIgnoreCase))
            {
                return Builtin121Preset.CreateProfile();
            }

            if (string.Equals(
                presetId,
                OriginalApproxId,
                StringComparison.OrdinalIgnoreCase))
            {
                return CreateOriginalApprox();
            }

            if (string.Equals(
                presetId,
                ContinuousSpectrumId,
                StringComparison.OrdinalIgnoreCase))
            {
                return CreateContinuousSpectrum();
            }

            if (string.Equals(
                presetId,
                RainbowId,
                StringComparison.OrdinalIgnoreCase))
            {
                return CreateRainbow();
            }

            throw new ArgumentOutOfRangeException(
                nameof(presetId),
                presetId,
                "Unknown built-in preset.");
        }

        private static SpectrumProfile CreateOriginalApprox()
        {
            var profile = NewProfile(
                OriginalApproxId,
                "贴近原版");

            const string vanilla = VanillaJudgementText.Token;

            profile.Rules.Add(Rule(
                "original-too-early",
                "TooEarly",
                -360.0,
                -60.0,
                true,
                false,
                vanilla,
                "#FF0000"));

            profile.Rules.Add(Rule(
                "original-early",
                "Early",
                -60.0,
                -45.0,
                true,
                false,
                vanilla,
                "#FF6F4D"));

            profile.Rules.Add(Rule(
                "original-eperfect",
                "EPerfect",
                -45.0,
                -30.0,
                true,
                false,
                vanilla,
                "#FCFF4D"));

            profile.Rules.Add(Rule(
                "original-perfect",
                "Perfect",
                -30.0,
                30.0,
                true,
                true,
                vanilla,
                "#5FFF4E"));

            profile.Rules.Add(Rule(
                "original-lperfect",
                "LPerfect",
                30.0,
                45.0,
                false,
                true,
                vanilla,
                "#FCFF4D"));

            profile.Rules.Add(Rule(
                "original-late",
                "Late",
                45.0,
                60.0,
                false,
                true,
                vanilla,
                "#FF6F4D"));

            profile.Rules.Add(Rule(
                "original-too-late",
                "TooLate",
                60.0,
                360.0,
                false,
                true,
                vanilla,
                "#FF0000"));

            profile.Counters.Add(Counter(
                "vanilla-too-early",
                "Early!!",
                "original-too-early"));
            profile.Counters.Add(Counter(
                "vanilla-early",
                "Early!",
                "original-early"));
            profile.Counters.Add(Counter(
                "vanilla-eperfect",
                "EPerfect!",
                "original-eperfect"));
            profile.Counters.Add(Counter(
                "vanilla-perfect",
                "Perfect!",
                "original-perfect"));
            profile.Counters.Add(Counter(
                "vanilla-lperfect",
                "LPerfect!",
                "original-lperfect"));
            profile.Counters.Add(Counter(
                "vanilla-late",
                "Late!",
                "original-late"));
            profile.Counters.Add(Counter(
                "vanilla-too-late",
                "Late!!",
                "original-too-late"));

            ProfileCodec.ValidateProfile(profile);
            return profile;
        }

        private static SpectrumProfile CreateContinuousSpectrum()
        {
            var profile = NewProfile(
                ContinuousSpectrumId,
                "连续光谱");

            profile.Rules.Add(new ProfileRule
            {
                Id = "continuous-spectrum-base",
                Name = "连续光谱",
                Enabled = true,
                Priority = 0,
                Unit = TimingUnitCodec.AngleToken,
                Minimum = -60.0,
                Maximum = 60.0,
                IncludeMinimum = true,
                IncludeMaximum = true,
                MatchRoundingEnabled = false,
                MatchRoundingDigits = 0,
                MatchRoundingMode = "AwayFromZero",
                TextSet = false,
                Text = null,
                ColorSet = true,
                Color = "spectrum(angle,-60,60,1.0)"
            });

            profile.Rules.Add(CenterRule("continuous-spectrum-center"));
            ProfileCodec.ValidateProfile(profile);
            return profile;
        }

        private static SpectrumProfile CreateRainbow()
        {
            var profile = NewProfile(
                RainbowId,
                "彩虹");

            profile.Rules.Add(new ProfileRule
            {
                Id = "rainbow-base",
                Name = "流动彩虹",
                Enabled = true,
                Priority = 0,
                Unit = TimingUnitCodec.AngleToken,
                Minimum = -60.0,
                Maximum = 60.0,
                IncludeMinimum = true,
                IncludeMaximum = true,
                MatchRoundingEnabled = false,
                MatchRoundingDigits = 0,
                MatchRoundingMode = "AwayFromZero",
                TextSet = false,
                Text = null,
                ColorSet = true,
                Color = "rainbow(angle,-60,60,0.20,1.0)"
            });

            ProfileRule center = CenterRule("rainbow-center");
            profile.Rules.Add(center);

            ProfileCodec.ValidateProfile(profile);
            return profile;
        }

        private static SpectrumProfile NewProfile(
            string id,
            string name)
        {
            return new SpectrumProfile
            {
                SchemaVersion = ProfileCodec.CurrentSchemaVersion,
                ProfileId = id,
                Name = name,
                Rules = new List<ProfileRule>(),
                Counters = new List<ProfileCounter>(),
                ResultsTemplate = string.Empty,
                Restriction = new ProfileRestriction()
            };
        }

        private static ProfileRule Rule(
            string id,
            string name,
            double minimum,
            double maximum,
            bool includeMinimum,
            bool includeMaximum,
            string text,
            string color)
        {
            return new ProfileRule
            {
                Id = id,
                Name = name,
                Enabled = true,
                Priority = 0,
                Unit = TimingUnitCodec.AngleToken,
                Minimum = minimum,
                Maximum = maximum,
                IncludeMinimum = includeMinimum,
                IncludeMaximum = includeMaximum,
                MatchRoundingEnabled = false,
                MatchRoundingDigits = 0,
                MatchRoundingMode = "AwayFromZero",
                TextSet = true,
                Text = text,
                ColorSet = true,
                Color = color
            };
        }

        private static ProfileCounter Counter(
            string id,
            string name,
            string ruleId)
        {
            return new ProfileCounter
            {
                Id = id,
                Name = name,
                RuleIds = new List<string> { ruleId },
                PrimaryOnly = true
            };
        }

        private static ProfileRule CenterRule(string id)
        {
            return new ProfileRule
            {
                Id = id,
                Name = "Center",
                Enabled = true,
                Priority = 100,
                Unit = TimingUnitCodec.AngleToken,
                Minimum = 0.0,
                Maximum = 0.0,
                IncludeMinimum = true,
                IncludeMaximum = true,
                MatchRoundingEnabled = false,
                MatchRoundingDigits = 0,
                MatchRoundingMode = "AwayFromZero",
                TextSet = true,
                Text = "正中！！",
                ColorSet = true,
                Color = "#F4FFFF"
            };
        }
    }
}
