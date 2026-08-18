using System;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class RuleResolutionService
    {
        private static readonly JudgementResolver Resolver =
            new JudgementResolver();

        private static bool _initialized;

        internal static event Action<RawJudgementEvent, ResolvedJudgement>
            JudgementResolved;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;
            TimingCaptureService.RawTimingCaptured += OnRawTimingCaptured;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            TimingCaptureService.RawTimingCaptured -= OnRawTimingCaptured;
            _initialized = false;
        }

        private static void OnRawTimingCaptured(RawJudgementEvent raw)
        {
            try
            {
                var facts = new JudgementFacts(
                    raw.RawAngleError,
                    raw.RawMillisecondsError,
                    raw.VanillaHitMargin.ToString(),
                    raw.VanillaFailure);

                ResolvedJudgement resolved = Resolver.Resolve(
                    RuntimeRuleStore.GetSnapshot(),
                    facts);

                if (raw.VanillaFailure != VanillaFailureKind.None &&
                    !resolved.HasAnyRuleMatch)
                {
                    return;
                }

                Action<RawJudgementEvent, ResolvedJudgement> handler =
                    JudgementResolved;

                if (handler == null)
                    return;

                Delegate[] subscribers = handler.GetInvocationList();
                for (int i = 0; i < subscribers.Length; i++)
                {
                    try
                    {
                        ((Action<RawJudgementEvent, ResolvedJudgement>)subscribers[i])(
                            raw,
                            resolved);
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
                // Resolver failure must not escape into the game hook.
            }
        }
    }
}
