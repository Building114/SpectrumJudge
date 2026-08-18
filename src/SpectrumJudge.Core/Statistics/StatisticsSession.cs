using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public sealed class StatisticsSession
    {
        private readonly List<StatisticsRecord> _runHistory =
            new List<StatisticsRecord>();

        private readonly List<StatisticsRecord> _attemptHistory =
            new List<StatisticsRecord>();

        private readonly List<StatisticsRecord> _revertedHistory =
            new List<StatisticsRecord>();

        private readonly List<StatisticsRecord> _lifetimeHistory =
            new List<StatisticsRecord>();

        private readonly Dictionary<string, int> _checkpoints =
            new Dictionary<string, int>(StringComparer.Ordinal);

        private StatisticsAccumulator _run =
            new StatisticsAccumulator();

        private StatisticsAccumulator _attempt =
            new StatisticsAccumulator();

        private StatisticsAccumulator _reverted =
            new StatisticsAccumulator();

        private StatisticsAccumulator _lifetime =
            new StatisticsAccumulator();

        public void Record(StatisticsRecord record)
        {
            if (record == null)
                throw new ArgumentNullException(nameof(record));

            _runHistory.Add(record);
            _attemptHistory.Add(record);
            _lifetimeHistory.Add(record);

            _run.Record(record);
            _attempt.Record(record);
            _lifetime.Record(record);
        }

        public void BeginAttempt()
        {
            _runHistory.Clear();
            _attemptHistory.Clear();
            _revertedHistory.Clear();

            _run = new StatisticsAccumulator();
            _attempt = new StatisticsAccumulator();
            _reverted = new StatisticsAccumulator();

            _checkpoints.Clear();
        }

        public void ResetLifetime()
        {
            _lifetimeHistory.Clear();
            _lifetime = new StatisticsAccumulator();
        }

        public void MarkCheckpoint(string checkpointId)
        {
            checkpointId = NormalizeCheckpointId(checkpointId);
            _checkpoints[checkpointId] = _runHistory.Count;
        }

        public bool RestoreCheckpoint(string checkpointId)
        {
            checkpointId = NormalizeCheckpointId(checkpointId);

            int checkpointIndex;
            if (!_checkpoints.TryGetValue(checkpointId, out checkpointIndex))
                return false;

            if (checkpointIndex < 0 || checkpointIndex > _runHistory.Count)
                return false;

            for (int i = checkpointIndex; i < _runHistory.Count; i++)
            {
                StatisticsRecord removed = _runHistory[i];
                _revertedHistory.Add(removed);
                _reverted.Record(removed);
            }

            if (_runHistory.Count > checkpointIndex)
                _runHistory.RemoveRange(checkpointIndex, _runHistory.Count - checkpointIndex);

            // Rebuild rather than "subtract" aggregate values. This is required
            // for extrema: a reverted hit may have been the max Early/Late.
            _run = StatisticsAccumulator.Rebuild(_runHistory);

            // Checkpoints created after the restored point are no longer valid.
            var invalid = new List<string>();
            foreach (KeyValuePair<string, int> pair in _checkpoints)
            {
                if (pair.Value > checkpointIndex)
                    invalid.Add(pair.Key);
            }

            for (int i = 0; i < invalid.Count; i++)
                _checkpoints.Remove(invalid[i]);

            return true;
        }

        public StatisticsSnapshot GetSnapshot(
            StatisticsScope scope,
            int? playerId = null)
        {
            switch (scope)
            {
                case StatisticsScope.Run:
                    return _run.Snapshot(playerId);

                case StatisticsScope.Attempt:
                    return _attempt.Snapshot(playerId);

                case StatisticsScope.Reverted:
                    return _reverted.Snapshot(playerId);

                case StatisticsScope.Lifetime:
                    return _lifetime.Snapshot(playerId);

                default:
                    throw new ArgumentOutOfRangeException(nameof(scope));
            }
        }

        public long EvaluateCounter(
            CounterDefinition counter,
            StatisticsScope scope,
            int? playerId = null)
        {
            if (counter == null)
                throw new ArgumentNullException(nameof(counter));

            return counter.Evaluate(GetSnapshot(scope, playerId));
        }

        public IReadOnlyList<int> GetPlayerIds(
            StatisticsScope scope)
        {
            List<StatisticsRecord> history;

            switch (scope)
            {
                case StatisticsScope.Run:
                    history = _runHistory;
                    break;

                case StatisticsScope.Attempt:
                    history = _attemptHistory;
                    break;

                case StatisticsScope.Reverted:
                    history = _revertedHistory;
                    break;

                case StatisticsScope.Lifetime:
                    history = _lifetimeHistory;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(scope));
            }

            var ids = new List<int>();

            for (int i = 0; i < history.Count; i++)
            {
                StatisticsRecord record = history[i];
                if (record == null || ids.Contains(record.PlayerId))
                    continue;

                ids.Add(record.PlayerId);
            }

            ids.Sort();
            return ids.AsReadOnly();
        }

        private static string NormalizeCheckpointId(string checkpointId)
        {
            return string.IsNullOrWhiteSpace(checkpointId)
                ? "default"
                : checkpointId;
        }
    }
}
