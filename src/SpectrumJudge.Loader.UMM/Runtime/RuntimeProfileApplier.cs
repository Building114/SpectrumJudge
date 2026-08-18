using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class RuntimeProfileApplier
    {
        private static bool _initialized;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            ProfileRuntimeService.ProfileApplied += OnProfileApplied;
            _initialized = true;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            ProfileRuntimeService.ProfileApplied -= OnProfileApplied;
            _initialized = false;
        }

        private static void OnProfileApplied()
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null)
                return;

            RuntimeRuleStore.Replace(ProfileCodec.ToSnapshot(profile));
            RestrictionRuntimeService.ApplyProfile(profile);
            VisualColorRuntime.ApplyProfile(profile);
            ProceduralMeterService.Invalidate();
        }
    }
}
