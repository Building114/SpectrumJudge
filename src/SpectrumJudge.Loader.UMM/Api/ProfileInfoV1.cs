namespace SpectrumJudge.Api
{
    public sealed class ProfileInfoV1
    {
        public int SchemaVersion { get; }
        public string ProfileId { get; }
        public string Name { get; }
        public string Fingerprint { get; }
        public bool RestrictionEnabled { get; }
        public bool VanillaVisualHoldActive { get; }

        internal ProfileInfoV1(
            int schemaVersion,
            string profileId,
            string name,
            string fingerprint,
            bool restrictionEnabled,
            bool vanillaVisualHoldActive)
        {
            SchemaVersion = schemaVersion;
            ProfileId = profileId ?? string.Empty;
            Name = name ?? string.Empty;
            Fingerprint = fingerprint ?? string.Empty;
            RestrictionEnabled = restrictionEnabled;
            VanillaVisualHoldActive = vanillaVisualHoldActive;
        }
    }
}
