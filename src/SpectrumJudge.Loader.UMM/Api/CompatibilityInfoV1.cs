using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SpectrumJudge.Api
{
    public sealed class CompatibilityInfoV1
    {
        private readonly ReadOnlyCollection<string> _detectedMods;

        public IReadOnlyList<string> DetectedMods => _detectedMods;
        public bool HasJudgementTextPeer { get; }
        public string TextOwnershipMode { get; }
        public string EffectiveTextOwner { get; }
        public string EffectiveDisplayStrategy { get; }

        internal CompatibilityInfoV1(
            IEnumerable<string> detectedMods,
            bool hasJudgementTextPeer,
            string textOwnershipMode,
            string effectiveTextOwner,
            string effectiveDisplayStrategy)
        {
            var list = new List<string>();
            if (detectedMods != null)
            {
                foreach (string name in detectedMods)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                        list.Add(name);
                }
            }

            _detectedMods = new ReadOnlyCollection<string>(list);
            HasJudgementTextPeer = hasJudgementTextPeer;
            TextOwnershipMode = textOwnershipMode ?? string.Empty;
            EffectiveTextOwner = effectiveTextOwner ?? string.Empty;
            EffectiveDisplayStrategy = effectiveDisplayStrategy ?? string.Empty;
        }
    }
}
