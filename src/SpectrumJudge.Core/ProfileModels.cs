using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace SpectrumJudge.Core
{
    [DataContract]
    public sealed class SpectrumProfile
    {
        [DataMember(Name = "schemaVersion", Order = 0)]
        public int SchemaVersion { get; set; }

        [DataMember(Name = "profileId", Order = 1)]
        public string ProfileId { get; set; }

        [DataMember(Name = "name", Order = 2)]
        public string Name { get; set; }

        [DataMember(Name = "rules", Order = 3)]
        public List<ProfileRule> Rules { get; set; }

        [DataMember(Name = "counters", Order = 4, EmitDefaultValue = false)]
        public List<ProfileCounter> Counters { get; set; }

        [DataMember(Name = "resultsTemplate", Order = 5, EmitDefaultValue = false)]
        public string ResultsTemplate { get; set; }

        [DataMember(Name = "restriction", Order = 6, EmitDefaultValue = false)]
        public ProfileRestriction Restriction { get; set; }

        public SpectrumProfile()
        {
            SchemaVersion = ProfileCodec.CurrentSchemaVersion;
            ProfileId = string.Empty;
            Name = string.Empty;
            Rules = new List<ProfileRule>();
            Counters = new List<ProfileCounter>();
            ResultsTemplate = string.Empty;
            Restriction = new ProfileRestriction();
        }
    }

    [DataContract]
    public sealed class ProfileRule
    {
        [DataMember(Name = "id", Order = 0)] public string Id { get; set; }
        [DataMember(Name = "name", Order = 1)] public string Name { get; set; }
        [DataMember(Name = "enabled", Order = 2)] public bool Enabled { get; set; }
        [DataMember(Name = "priority", Order = 3)] public int Priority { get; set; }
        [DataMember(Name = "unit", Order = 4)] public string Unit { get; set; }
        [DataMember(Name = "minimum", Order = 5)] public double Minimum { get; set; }
        [DataMember(Name = "maximum", Order = 6)] public double Maximum { get; set; }
        [DataMember(Name = "includeMinimum", Order = 7)] public bool IncludeMinimum { get; set; }
        [DataMember(Name = "includeMaximum", Order = 8)] public bool IncludeMaximum { get; set; }

        [DataMember(Name = "matchRoundingEnabled", Order = 9)] public bool MatchRoundingEnabled { get; set; }
        [DataMember(Name = "matchRoundingDigits", Order = 10)] public int MatchRoundingDigits { get; set; }
        [DataMember(Name = "matchRoundingMode", Order = 11)] public string MatchRoundingMode { get; set; }

        [DataMember(Name = "textSet", Order = 12)] public bool TextSet { get; set; }
        [DataMember(Name = "text", Order = 13, EmitDefaultValue = true)] public string Text { get; set; }
        [DataMember(Name = "colorSet", Order = 14)] public bool ColorSet { get; set; }
        [DataMember(Name = "color", Order = 15, EmitDefaultValue = true)] public string Color { get; set; }
        [DataMember(Name = "matchFailMiss", Order = 16, EmitDefaultValue = false)] public bool MatchFailMiss { get; set; }
        [DataMember(Name = "matchFailOverload", Order = 17, EmitDefaultValue = false)] public bool MatchFailOverload { get; set; }

        public ProfileRule()
        {
            Id = string.Empty;
            Name = string.Empty;
            Enabled = true;
            Unit = TimingUnitCodec.AngleToken;
            MatchRoundingMode = "AwayFromZero";
        }
    }

    [DataContract]
    public sealed class ProfileCounter
    {
        [DataMember(Name = "id", Order = 0)] public string Id { get; set; }
        [DataMember(Name = "name", Order = 1)] public string Name { get; set; }
        [DataMember(Name = "ruleIds", Order = 2)] public List<string> RuleIds { get; set; }
        [DataMember(Name = "primaryOnly", Order = 3)] public bool PrimaryOnly { get; set; }

        public ProfileCounter()
        {
            Id = string.Empty;
            Name = string.Empty;
            RuleIds = new List<string>();
        }
    }

    [DataContract]
    public sealed class ProfileRestriction
    {
        [DataMember(Name = "enabled", Order = 0)] public bool Enabled { get; set; }
        [DataMember(Name = "mode", Order = 1)] public string Mode { get; set; }
        [DataMember(Name = "unit", Order = 2)] public string Unit { get; set; }
        [DataMember(Name = "minimum", Order = 3)] public double Minimum { get; set; }
        [DataMember(Name = "maximum", Order = 4)] public double Maximum { get; set; }
        [DataMember(Name = "includeMinimum", Order = 5)] public bool IncludeMinimum { get; set; }
        [DataMember(Name = "includeMaximum", Order = 6)] public bool IncludeMaximum { get; set; }
        [DataMember(Name = "matchRoundingEnabled", Order = 7)] public bool MatchRoundingEnabled { get; set; }
        [DataMember(Name = "matchRoundingDigits", Order = 8)] public int MatchRoundingDigits { get; set; }
        [DataMember(Name = "matchRoundingMode", Order = 9)] public string MatchRoundingMode { get; set; }
        [DataMember(Name = "ruleIds", Order = 10)] public List<string> RuleIds { get; set; }
        [DataMember(Name = "ruleMatch", Order = 11)] public string RuleMatch { get; set; }
        [DataMember(Name = "killPlayer", Order = 12, EmitDefaultValue = false)] public bool KillPlayer { get; set; }

        public ProfileRestriction()
        {
            Enabled = false;
            Mode = "range";
            Unit = TimingUnitCodec.AngleToken;
            Minimum = -3.0;
            Maximum = 3.0;
            IncludeMinimum = true;
            IncludeMaximum = true;
            MatchRoundingEnabled = false;
            MatchRoundingDigits = 0;
            MatchRoundingMode = "AwayFromZero";
            RuleIds = new List<string>();
            RuleMatch = "primary";
            KillPlayer = false;
        }
    }

    [DataContract]
    internal sealed class SpectrumProfileV1
    {
        [DataMember(Name = "schemaVersion", Order = 0)] public int SchemaVersion { get; set; }
        [DataMember(Name = "profileId", Order = 1)] public string ProfileId { get; set; }
        [DataMember(Name = "name", Order = 2)] public string Name { get; set; }
        [DataMember(Name = "rules", Order = 3)] public List<ProfileRule> Rules { get; set; }
    }

    [DataContract]
    internal sealed class ProfileVersionProbe
    {
        [DataMember(Name = "schemaVersion")] public int SchemaVersion { get; set; }
    }

    public static class ProfileCodec
    {
        public const int CurrentSchemaVersion = 2;
        private const int MaxProfileBytes = 4 * 1024 * 1024;

        public static string Serialize(SpectrumProfile profile)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));

            NormalizeProfile(profile);
            ValidateProfile(profile);
            return SerializeObject(profile);
        }

        public static SpectrumProfile Deserialize(string json)
        {
            ValidateJsonInput(json);

            ProfileVersionProbe probe = DeserializeObject<ProfileVersionProbe>(json);
            if (probe.SchemaVersion == 1)
            {
                SpectrumProfileV1 legacy = DeserializeObject<SpectrumProfileV1>(json);
                SpectrumProfile migrated = MigrateV1(legacy);
                NormalizeProfile(migrated);
                ValidateProfile(migrated);
                return migrated;
            }

            if (probe.SchemaVersion != CurrentSchemaVersion)
                throw new InvalidDataException("这个 schemaVersion 不支持：" + probe.SchemaVersion + "。目前只能导入 v1 或 v2 配置。");

            SpectrumProfile profile = DeserializeObject<SpectrumProfile>(json);
            NormalizeProfile(profile);
            ValidateProfile(profile);
            return profile;
        }

        public static int ReadSchemaVersion(string json)
        {
            ValidateJsonInput(json);
            return DeserializeObject<ProfileVersionProbe>(json).SchemaVersion;
        }

        public static RuleSetSnapshot ToSnapshot(SpectrumProfile profile)
        {
            NormalizeProfile(profile);
            ValidateProfile(profile);
            return BuildSnapshot(profile, includePatches: true);
        }

        public static IReadOnlyList<CounterDefinition> ToCounterDefinitions(SpectrumProfile profile)
        {
            NormalizeProfile(profile);
            ValidateProfile(profile);

            var counters = new List<CounterDefinition>(profile.Counters.Count);
            for (int i = 0; i < profile.Counters.Count; i++)
            {
                ProfileCounter counter = profile.Counters[i];
                counters.Add(new CounterDefinition(
                    counter.Id,
                    counter.Name,
                    counter.RuleIds,
                    counter.PrimaryOnly));
            }
            return counters;
        }

        public static RestrictionDefinition ToRestrictionDefinition(SpectrumProfile profile)
        {
            NormalizeProfile(profile);
            ValidateProfile(profile);

            ProfileRestriction dto = profile.Restriction;
            if (dto == null || !dto.Enabled)
                return RestrictionDefinition.Disabled;

            RestrictionMode mode = ParseRestrictionMode(dto.Mode);
            TimingUnit unit = ParseUnit(dto.Unit);
            RoundingSpec rounding = dto.MatchRoundingEnabled
                ? new RoundingSpec(true, dto.MatchRoundingDigits, ParseRounding(dto.MatchRoundingMode))
                : RoundingSpec.Disabled;

            NumericInterval interval = mode == RestrictionMode.TimingRange
                ? new NumericInterval(dto.Minimum, dto.Maximum, dto.IncludeMinimum, dto.IncludeMaximum)
                : new NumericInterval(0, 0, true, true);

            return new RestrictionDefinition(
                mode,
                unit,
                interval,
                rounding,
                dto.RuleIds,
                ParseRestrictionRuleMatch(dto.RuleMatch),
                dto.KillPlayer);
        }

        public static void ValidateProfile(SpectrumProfile profile)
        {
            if (profile == null)
                throw new InvalidDataException("配置是空的。");

            NormalizeProfile(profile);

            if (profile.SchemaVersion != CurrentSchemaVersion)
                throw new InvalidDataException("这个 schemaVersion 不支持：" + profile.SchemaVersion + "。当前格式是 v2。");
            if (string.IsNullOrWhiteSpace(profile.ProfileId))
                throw new InvalidDataException("缺少 profileId。");
            if (string.IsNullOrWhiteSpace(profile.Name))
                throw new InvalidDataException("缺少 name。");
            if (profile.Rules == null)
                throw new InvalidDataException("缺少 rules。");

            RuleSetSnapshot snapshot = BuildSnapshot(profile, includePatches: false);
            var ruleIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < snapshot.Rules.Count; i++)
                ruleIds.Add(snapshot.Rules[i].Id);

            ValidateCounters(profile.Counters, ruleIds);
            ValidateRestriction(profile.Restriction, ruleIds);
            ResultTemplateEngine.ValidateTemplate(profile.ResultsTemplate);
        }

        private static RuleSetSnapshot BuildSnapshot(SpectrumProfile profile, bool includePatches)
        {
            var rules = new List<JudgementRule>(profile.Rules.Count);
            foreach (ProfileRule dto in profile.Rules)
            {
                if (dto == null)
                    throw new InvalidDataException("rules 里不能有 null。");
                NormalizeRule(dto);
                if (string.IsNullOrWhiteSpace(dto.Id))
                    throw new InvalidDataException("每条规则都要有稳定 ID（id）。");
                if (dto.MatchRoundingDigits < 0 || dto.MatchRoundingDigits > 15)
                    throw new InvalidDataException("规则的 matchRoundingDigits 要在 0 到 15 之间。");
                if (dto.ColorSet)
                {
                    ParsedColorSpec parsedColor;
                    if (!ColorSpecParser.TryParse(dto.Color, out parsedColor))
                    {
                        string ruleLabel = string.IsNullOrWhiteSpace(dto.Name)
                            ? dto.Id
                            : dto.Name;
                        throw new InvalidDataException(
                            "规则“" + ruleLabel + "”的颜色设置有问题。" +
                            "请用 #RRGGBB、#RRGGBBAA，或支持的颜色表达式。");
                    }
                }

                TimingUnit unit = ParseUnit(dto.Unit);
                RoundingSpec rounding = dto.MatchRoundingEnabled
                    ? new RoundingSpec(true, dto.MatchRoundingDigits, ParseRounding(dto.MatchRoundingMode))
                    : RoundingSpec.Disabled;

                RulePatch patch = RulePatch.Empty;
                if (includePatches)
                {
                    patch = new RulePatch(
                        dto.TextSet ? OptionalValue<string>.Set(dto.Text ?? string.Empty) : null,
                        dto.ColorSet ? OptionalValue<string>.Set(dto.Color ?? string.Empty) : null);
                }

                rules.Add(new JudgementRule(
                    dto.Id,
                    dto.Name,
                    unit,
                    new NumericInterval(dto.Minimum, dto.Maximum, dto.IncludeMinimum, dto.IncludeMaximum),
                    patch,
                    dto.Priority,
                    dto.Enabled,
                    rounding,
                    dto.MatchFailMiss,
                    dto.MatchFailOverload));
            }
            return new RuleSetSnapshot(rules);
        }

        private static void ValidateCounters(List<ProfileCounter> counters, HashSet<string> ruleIds)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < counters.Count; i++)
            {
                ProfileCounter counter = counters[i];
                if (counter == null)
                    throw new InvalidDataException("counters 里不能有 null。");
                NormalizeCounter(counter);
                if (string.IsNullOrWhiteSpace(counter.Id))
                    throw new InvalidDataException("每个计数器都要有稳定 ID（id）。");
                if (string.IsNullOrWhiteSpace(counter.Name))
                    throw new InvalidDataException("每个计数器都要有名称（name）。");
                if (!ids.Add(counter.Id))
                    throw new InvalidDataException("计数器 ID 重复了：" + counter.Id + "。");
                if (!names.Add(counter.Name))
                    throw new InvalidDataException("计数器名称重复了：" + counter.Name + "。");

                for (int ruleIndex = 0; ruleIndex < counter.RuleIds.Count; ruleIndex++)
                {
                    string ruleId = counter.RuleIds[ruleIndex];
                    if (string.IsNullOrWhiteSpace(ruleId))
                        continue;
                    if (!ruleIds.Contains(ruleId))
                    {
                        throw new InvalidDataException(
                            "计数器“" + counter.Name + "”引用了找不到的规则 ID：" + ruleId + "。");
                    }
                }
            }
        }

        private static void ValidateRestriction(
            ProfileRestriction restriction,
            HashSet<string> ruleIds)
        {
            if (restriction == null || !restriction.Enabled)
                return;

            if (restriction.MatchRoundingDigits < 0 || restriction.MatchRoundingDigits > 15)
                throw new InvalidDataException("限制的 matchRoundingDigits 要在 0 到 15 之间。");

            RestrictionMode mode = ParseRestrictionMode(restriction.Mode);
            ParseUnit(restriction.Unit);
            ParseRounding(restriction.MatchRoundingMode);
            ParseRestrictionRuleMatch(restriction.RuleMatch);

            if (mode == RestrictionMode.TimingRange)
            {
                new NumericInterval(
                    restriction.Minimum,
                    restriction.Maximum,
                    restriction.IncludeMinimum,
                    restriction.IncludeMaximum);
            }
            else if (mode == RestrictionMode.RuleIds)
            {
                bool hasRuleId = false;
                for (int i = 0; i < restriction.RuleIds.Count; i++)
                {
                    string ruleId = restriction.RuleIds[i];
                    if (string.IsNullOrWhiteSpace(ruleId))
                        continue;

                    hasRuleId = true;
                    if (!ruleIds.Contains(ruleId))
                    {
                        throw new InvalidDataException(
                            "限制引用了找不到的规则 ID：" + ruleId + "。");
                    }
                }

                if (!hasRuleId)
                    throw new InvalidDataException("启用按规则限制时，restriction.ruleIds 至少要有一个现有规则 ID。");
            }
        }

        private static SpectrumProfile MigrateV1(SpectrumProfileV1 legacy)
        {
            if (legacy == null)
                throw new InvalidDataException("旧版配置是空的。");

            return new SpectrumProfile
            {
                SchemaVersion = CurrentSchemaVersion,
                ProfileId = legacy.ProfileId ?? string.Empty,
                Name = legacy.Name ?? string.Empty,
                Rules = legacy.Rules ?? new List<ProfileRule>(),
                Counters = new List<ProfileCounter>(),
                ResultsTemplate = string.Empty,
                Restriction = new ProfileRestriction()
            };
        }

        private static void NormalizeProfile(SpectrumProfile profile)
        {
            if (profile == null)
                return;

            if (profile.ProfileId == null) profile.ProfileId = string.Empty;
            if (profile.Name == null) profile.Name = string.Empty;
            if (profile.Rules == null) profile.Rules = new List<ProfileRule>();
            if (profile.Counters == null) profile.Counters = new List<ProfileCounter>();
            if (profile.ResultsTemplate == null) profile.ResultsTemplate = string.Empty;
            if (profile.Restriction == null) profile.Restriction = new ProfileRestriction();

            for (int i = 0; i < profile.Rules.Count; i++)
                NormalizeRule(profile.Rules[i]);
            for (int i = 0; i < profile.Counters.Count; i++)
                NormalizeCounter(profile.Counters[i]);
            NormalizeRestriction(profile.Restriction);
        }

        private static void NormalizeRule(ProfileRule rule)
        {
            if (rule == null)
                return;
            if (rule.Id == null) rule.Id = string.Empty;
            if (rule.Name == null) rule.Name = string.Empty;
            rule.Unit = NormalizeUnitToken(rule.Unit);
            if (string.IsNullOrWhiteSpace(rule.MatchRoundingMode)) rule.MatchRoundingMode = "AwayFromZero";
        }

        private static void NormalizeCounter(ProfileCounter counter)
        {
            if (counter == null)
                return;
            if (counter.Id == null) counter.Id = string.Empty;
            if (counter.Name == null) counter.Name = string.Empty;
            if (counter.RuleIds == null) counter.RuleIds = new List<string>();
        }

        private static void NormalizeRestriction(ProfileRestriction restriction)
        {
            if (restriction == null)
                return;
            if (string.IsNullOrWhiteSpace(restriction.Mode)) restriction.Mode = "range";
            restriction.Unit = NormalizeUnitToken(restriction.Unit);
            if (string.IsNullOrWhiteSpace(restriction.MatchRoundingMode)) restriction.MatchRoundingMode = "AwayFromZero";
            if (restriction.RuleIds == null) restriction.RuleIds = new List<string>();
            if (string.IsNullOrWhiteSpace(restriction.RuleMatch)) restriction.RuleMatch = "primary";
        }

        private static TimingUnit ParseUnit(string value)
        {
            TimingUnit unit;
            if (TimingUnitCodec.TryParse(value, out unit))
                return unit;

            throw new InvalidDataException("这个规则单位不支持：" + value + "。请用 angle 或 ms。");
        }

        private static string NormalizeUnitToken(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return TimingUnitCodec.AngleToken;

            TimingUnit unit;
            return TimingUnitCodec.TryParse(value, out unit)
                ? TimingUnitCodec.ToToken(unit)
                : value;
        }

        private static RuleRoundingMode ParseRounding(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return RuleRoundingMode.AwayFromZero;

            RuleRoundingMode result;
            if (Enum.TryParse(value, true, out result) &&
                Enum.IsDefined(typeof(RuleRoundingMode), result))
                return result;

            throw new InvalidDataException("这个舍入模式不支持：" + value + "。");
        }

        private static RestrictionMode ParseRestrictionMode(string value)
        {
            if (string.Equals(value, "range", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "timing", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "TimingRange", StringComparison.OrdinalIgnoreCase))
                return RestrictionMode.TimingRange;
            if (string.Equals(value, "rules", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "RuleIds", StringComparison.OrdinalIgnoreCase))
                return RestrictionMode.RuleIds;

            throw new InvalidDataException("这个限制模式不支持：" + value + "。请用 range 或 rules。");
        }

        private static RestrictionRuleMatch ParseRestrictionRuleMatch(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                string.Equals(value, "primary", StringComparison.OrdinalIgnoreCase))
                return RestrictionRuleMatch.Primary;
            if (string.Equals(value, "matched", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "any", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "AnyMatched", StringComparison.OrdinalIgnoreCase))
                return RestrictionRuleMatch.AnyMatched;

            throw new InvalidDataException("这个 restriction.ruleMatch 不支持：" + value + "。请用 primary 或 matched。");
        }

        private static void ValidateJsonInput(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException("剪贴板里的配置 JSON 是空的。请先复制完整 JSON。");
            if (Encoding.UTF8.GetByteCount(json) > MaxProfileBytes)
                throw new InvalidDataException("配置 JSON 超过 4 MiB，太大了，没法导入。");
        }

        private static string SerializeObject<T>(T value)
        {
            var serializer = new DataContractJsonSerializer(typeof(T));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, value);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        private static T DeserializeObject<T>(string json)
        {
            var serializer = new DataContractJsonSerializer(typeof(T));
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                try
                {
                    return (T)serializer.ReadObject(stream);
                }
                catch (Exception ex)
                {
                    throw new InvalidDataException("配置 JSON 看不懂。请检查语法和字段类型。", ex);
                }
            }
        }
    }
}
