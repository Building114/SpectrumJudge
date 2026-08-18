using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public sealed class ResultTemplateContext
    {
        private readonly Dictionary<string, long> _counters;

        public StatisticsSnapshot Statistics { get; }

        public ResultTemplateContext(
            StatisticsSnapshot statistics,
            IDictionary<string, long> counters = null)
        {
            Statistics = statistics ?? StatisticsSnapshot.Empty;
            _counters = counters == null
                ? new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, long>(counters, StringComparer.OrdinalIgnoreCase);
        }

        public bool TryGetCounter(string name, out long value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                value = 0;
                return false;
            }

            return _counters.TryGetValue(name, out value);
        }
    }
}
