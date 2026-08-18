using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class RuntimeRuleStore
    {
        private static readonly object Gate = new object();
        private static RuleSetSnapshot _current = RuleSetSnapshot.Empty;

        internal static RuleSetSnapshot GetSnapshot()
        {
            lock (Gate)
                return _current;
        }

        internal static void Replace(RuleSetSnapshot snapshot)
        {
            if (snapshot == null)
                throw new System.ArgumentNullException(nameof(snapshot));

            lock (Gate)
                _current = snapshot;
        }
    }
}
