using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    internal sealed class StatisticsAccumulator
    {
        private long _judgementCount;
        private double _sumMilliseconds;
        private double _sumAbsoluteMilliseconds;
        private double? _maxEarlyMilliseconds;
        private double? _maxLateMilliseconds;

        private readonly Dictionary<string, long> _primaryRuleCounts =
            new Dictionary<string, long>(StringComparer.Ordinal);

        private readonly Dictionary<string, long> _matchedRuleCounts =
            new Dictionary<string, long>(StringComparer.Ordinal);

        private readonly Dictionary<string, long> _vanillaHitMarginCounts =
            new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<int, StatisticsAccumulator> _players =
            new Dictionary<int, StatisticsAccumulator>();

        internal void Record(StatisticsRecord record)
        {
            Record(record, true);
        }

        private void Record(StatisticsRecord record, bool includePlayer)
        {
            if (record == null)
                throw new ArgumentNullException(nameof(record));

            _judgementCount++;
            _sumMilliseconds += record.Milliseconds;
            _sumAbsoluteMilliseconds += Math.Abs(record.Milliseconds);

            if (record.Milliseconds < 0.0)
            {
                if (!_maxEarlyMilliseconds.HasValue ||
                    record.Milliseconds < _maxEarlyMilliseconds.Value)
                {
                    _maxEarlyMilliseconds = record.Milliseconds;
                }
            }
            else if (record.Milliseconds > 0.0)
            {
                if (!_maxLateMilliseconds.HasValue ||
                    record.Milliseconds > _maxLateMilliseconds.Value)
                {
                    _maxLateMilliseconds = record.Milliseconds;
                }
            }

            Increment(_vanillaHitMarginCounts, record.VanillaHitMargin);

            if (!string.IsNullOrWhiteSpace(record.PrimaryRuleId))
                Increment(_primaryRuleCounts, record.PrimaryRuleId);

            for (int i = 0; i < record.MatchedRuleIds.Count; i++)
                Increment(_matchedRuleCounts, record.MatchedRuleIds[i]);

            if (includePlayer)
            {
                StatisticsAccumulator player;
                if (!_players.TryGetValue(record.PlayerId, out player))
                {
                    player = new StatisticsAccumulator();
                    _players.Add(record.PlayerId, player);
                }

                player.Record(record, false);
            }
        }

        internal StatisticsSnapshot Snapshot(int? playerId)
        {
            if (playerId.HasValue)
            {
                StatisticsAccumulator player;
                if (!_players.TryGetValue(playerId.Value, out player))
                    return StatisticsSnapshot.Empty;

                return player.Snapshot(null);
            }

            return new StatisticsSnapshot(
                _judgementCount,
                _sumMilliseconds,
                _sumAbsoluteMilliseconds,
                _maxEarlyMilliseconds,
                _maxLateMilliseconds,
                _primaryRuleCounts,
                _matchedRuleCounts,
                _vanillaHitMarginCounts);
        }

        internal static StatisticsAccumulator Rebuild(IEnumerable<StatisticsRecord> records)
        {
            var result = new StatisticsAccumulator();

            if (records == null)
                return result;

            foreach (StatisticsRecord record in records)
                result.Record(record);

            return result;
        }

        private static void Increment(Dictionary<string, long> dictionary, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return;

            long value;
            dictionary.TryGetValue(key, out value);
            dictionary[key] = value + 1;
        }
    }
}
