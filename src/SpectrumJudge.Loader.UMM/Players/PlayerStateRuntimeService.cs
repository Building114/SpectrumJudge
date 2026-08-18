using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal sealed class PlayerJudgementSnapshot
    {
        private readonly ReadOnlyCollection<string> _matchedRuleIds;

        public long SequenceId { get; }
        public int PlayerId { get; }
        public int TileIndex { get; }
        public DateTime TimestampUtc { get; }
        public double RawAngleError { get; }
        public double RawMillisecondsError { get; }
        public string VanillaHitMargin { get; }
        public string PrimaryRuleId { get; }
        public string PrimaryRuleName { get; }
        public string CustomText { get; }
        public string ColorSpec { get; }
        public IReadOnlyList<string> MatchedRuleIds => _matchedRuleIds;

        internal PlayerJudgementSnapshot(
            RawJudgementEvent raw,
            ResolvedJudgement resolved)
        {
            SequenceId = raw.SequenceId;
            PlayerId = raw.PlayerId;
            TileIndex = raw.TileIndex;
            TimestampUtc = raw.TimestampUtc;
            RawAngleError = raw.RawAngleError;
            RawMillisecondsError = raw.RawMillisecondsError;
            VanillaHitMargin = raw.VanillaHitMargin.ToString();
            PrimaryRuleId = resolved.PrimaryRuleId ?? string.Empty;
            PrimaryRuleName = resolved.PrimaryRuleName ?? string.Empty;
            CustomText = resolved.Text.IsSet ? resolved.Text.Value ?? string.Empty : string.Empty;
            ColorSpec = resolved.ColorSpec.IsSet ? resolved.ColorSpec.Value ?? string.Empty : string.Empty;
            _matchedRuleIds = new ReadOnlyCollection<string>(
                new List<string>(resolved.MatchedRuleIds));
        }
    }

    internal static class PlayerStateRuntimeService
    {
        private static readonly object Gate = new object();
        private static readonly Dictionary<int, PlayerJudgementSnapshot> States =
            new Dictionary<int, PlayerJudgementSnapshot>();
        private static readonly List<PlayerJudgementSnapshot> History =
            new List<PlayerJudgementSnapshot>();
        private static readonly Dictionary<string, int> Checkpoints =
            new Dictionary<string, int>(StringComparer.Ordinal);

        private static bool _initialized;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            RuleResolutionService.JudgementResolved += OnResolved;
            _initialized = true;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            RuleResolutionService.JudgementResolved -= OnResolved;
            _initialized = false;
        }

        internal static void BeginRun()
        {
            lock (Gate)
            {
                States.Clear();
                History.Clear();
                Checkpoints.Clear();
            }
        }

        internal static void MarkCheckpoint(string checkpointId = null)
        {
            lock (Gate)
                Checkpoints[NormalizeCheckpointId(checkpointId)] = History.Count;
        }

        internal static bool RestoreCheckpoint(string checkpointId = null)
        {
            lock (Gate)
            {
                string key = NormalizeCheckpointId(checkpointId);
                int index;
                if (!Checkpoints.TryGetValue(key, out index))
                    return false;
                if (index < 0 || index > History.Count)
                    return false;

                if (History.Count > index)
                    History.RemoveRange(index, History.Count - index);

                RebuildStates();

                var invalid = new List<string>();
                foreach (KeyValuePair<string, int> pair in Checkpoints)
                {
                    if (pair.Value > index)
                        invalid.Add(pair.Key);
                }

                for (int i = 0; i < invalid.Count; i++)
                    Checkpoints.Remove(invalid[i]);

                    return true;
            }
        }

        internal static PlayerJudgementSnapshot GetPlayerState(int playerId)
        {
            lock (Gate)
            {
                PlayerJudgementSnapshot value;
                return States.TryGetValue(playerId, out value) ? value : null;
            }
        }

        internal static IReadOnlyList<PlayerJudgementSnapshot> GetAllPlayerStates()
        {
            lock (Gate)
            {
                var values = new List<PlayerJudgementSnapshot>(States.Values);
                values.Sort((left, right) =>
                {
                    int seq = right.SequenceId.CompareTo(left.SequenceId);
                    return seq != 0 ? seq : left.PlayerId.CompareTo(right.PlayerId);
                });
                return new ReadOnlyCollection<PlayerJudgementSnapshot>(values);
            }
        }

        private static void OnResolved(
            RawJudgementEvent raw,
            ResolvedJudgement resolved)
        {
            if (raw == null || resolved == null)
                return;

            var snapshot = new PlayerJudgementSnapshot(raw, resolved);

            lock (Gate)
            {
                History.Add(snapshot);
                States[raw.PlayerId] = snapshot;
                }
        }

        private static void RebuildStates()
        {
            States.Clear();

            for (int i = 0; i < History.Count; i++)
            {
                PlayerJudgementSnapshot snapshot = History[i];
                if (snapshot != null)
                    States[snapshot.PlayerId] = snapshot;
            }
        }

        private static string NormalizeCheckpointId(string checkpointId)
        {
            return string.IsNullOrWhiteSpace(checkpointId)
                ? "default"
                : checkpointId;
        }
    }
}
