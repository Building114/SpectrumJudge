using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class DisplayRewriteService
    {
        internal static void OnPresentationHostChanged(
            bool active,
            long epoch)
        {
            EnsureWriter();
            CancelPendingWrites();
            _presentationEpoch = epoch;

            if (!active)
            {
                _writer.Restore(false);
                _writer.ClearObservedState();
                return;
            }

            _writer.ClearObservedState();
        }

        internal static bool TryParseColor(
            string spec,
            out Color color)
        {
            return VisualColorRuntime.TryParseSolid(spec, out color);
        }
    }
}
