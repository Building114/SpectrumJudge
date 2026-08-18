using System;
using System.Collections.Generic;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal sealed class DisplayPair
    {
        internal object Instance { get; }
        internal RawJudgementEvent Raw { get; }
        internal ResolvedJudgement Resolved { get; }
        internal bool ExactSequenceMatch { get; }

        internal DisplayPair(
            object instance,
            RawJudgementEvent raw,
            ResolvedJudgement resolved,
            bool exactSequenceMatch)
        {
            Instance = instance;
            Raw = raw;
            Resolved = resolved;
            ExactSequenceMatch = exactSequenceMatch;
        }
    }

    internal sealed class DisplayTransactionStore
    {
        private sealed class ShowObservation
        {
            internal object Instance;
            internal string Vanilla;
            internal int Frame;
            internal long SequenceId;
            internal int PlayerId;
        }

        private sealed class ResolvedObservation
        {
            internal RawJudgementEvent Raw;
            internal ResolvedJudgement Resolved;
            internal int Frame;
        }

        private readonly List<ShowObservation> _shows = new List<ShowObservation>();
        private readonly List<ResolvedObservation> _resolved = new List<ResolvedObservation>();

        internal long ExactPairs { get; private set; }
        internal long FallbackPairs { get; private set; }
        internal long RetargetedShows { get; private set; }
        internal long DroppedShows { get; private set; }
        internal long DroppedResolved { get; private set; }

        internal DisplayPair AddShow(
            object instance,
            string vanilla,
            int frame,
            long sequenceId,
            int playerId)
        {
            var show = new ShowObservation
            {
                Instance = instance,
                Vanilla = vanilla ?? string.Empty,
                Frame = frame,
                SequenceId = sequenceId,
                PlayerId = playerId
            };

            DisplayPair pair = TryPairShow(show);
            if (pair != null)
                return pair;

            _shows.Add(show);
            return null;
        }

        internal DisplayPair AddResolved(
            RawJudgementEvent raw,
            ResolvedJudgement resolved,
            int frame)
        {
            if (raw == null || resolved == null)
                return null;

            var observation = new ResolvedObservation
            {
                Raw = raw,
                Resolved = resolved,
                Frame = frame
            };

            DisplayPair pair = TryPairResolved(observation);
            if (pair != null)
                return pair;

            _resolved.Add(observation);
            return null;
        }

        internal bool HasFallbackCandidate(
            int playerId,
            string vanillaHitMargin,
            int frame)
        {
            for (int i = 0; i < _resolved.Count; i++)
            {
                ResolvedObservation candidate = _resolved[i];
                if (candidate == null || candidate.Raw == null)
                    continue;

                if (JudgementPairingScore.Score(
                    0,
                    playerId,
                    frame,
                    vanillaHitMargin,
                    candidate.Raw.SequenceId,
                    candidate.Raw.PlayerId,
                    candidate.Frame,
                    candidate.Raw.VanillaHitMargin.ToString()) != JudgementPairingScore.NoMatch)
                {
                    return true;
                }
            }

            return false;
        }

        internal void RetargetInstance(object instance)
        {
            if (instance == null)
                return;

            for (int i = _shows.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(_shows[i].Instance, instance))
                    continue;
                _shows.RemoveAt(i);
                RetargetedShows++;
            }
        }

        internal void Trim(int currentFrame, int maxAgeFrames)
        {
            int minimumFrame = currentFrame - Math.Max(1, maxAgeFrames);

            for (int i = _shows.Count - 1; i >= 0; i--)
            {
                if (_shows[i].Frame >= minimumFrame)
                    continue;
                _shows.RemoveAt(i);
                DroppedShows++;
            }

            for (int i = _resolved.Count - 1; i >= 0; i--)
            {
                if (_resolved[i].Frame >= minimumFrame)
                    continue;
                _resolved.RemoveAt(i);
                DroppedResolved++;
            }
        }

        internal void Clear()
        {
            _shows.Clear();
            _resolved.Clear();
        }

        internal int PendingShows => _shows.Count;
        internal int PendingResolved => _resolved.Count;

        private DisplayPair TryPairShow(ShowObservation show)
        {
            if (show.SequenceId > 0)
            {
                for (int i = 0; i < _resolved.Count; i++)
                {
                    ResolvedObservation candidate = _resolved[i];
                    if (candidate.Raw.SequenceId != show.SequenceId)
                        continue;

                    _resolved.RemoveAt(i);
                    ExactPairs++;
                    return new DisplayPair(show.Instance, candidate.Raw, candidate.Resolved, true);
                }

                return null;
            }

            int bestIndex = FindBestResolved(show);
            if (bestIndex < 0)
                return null;

            ResolvedObservation selected = _resolved[bestIndex];
            _resolved.RemoveAt(bestIndex);
            FallbackPairs++;
            return new DisplayPair(show.Instance, selected.Raw, selected.Resolved, false);
        }

        private DisplayPair TryPairResolved(ResolvedObservation resolved)
        {
            if (resolved.Raw.SequenceId > 0)
            {
                for (int i = 0; i < _shows.Count; i++)
                {
                    ShowObservation show = _shows[i];
                    if (show.SequenceId != resolved.Raw.SequenceId)
                        continue;

                    _shows.RemoveAt(i);
                    ExactPairs++;
                    return new DisplayPair(show.Instance, resolved.Raw, resolved.Resolved, true);
                }
            }

            int bestShow = -1;
            int bestScore = JudgementPairingScore.NoMatch;
            for (int i = 0; i < _shows.Count; i++)
            {
                ShowObservation show = _shows[i];
                if (show.SequenceId > 0)
                    continue;

                int score = JudgementPairingScore.Score(
                    0,
                    show.PlayerId,
                    show.Frame,
                    show.Vanilla,
                    resolved.Raw.SequenceId,
                    resolved.Raw.PlayerId,
                    resolved.Frame,
                    resolved.Raw.VanillaHitMargin.ToString());

                if (score <= bestScore)
                    continue;

                bestScore = score;
                bestShow = i;
            }

            if (bestShow < 0)
                return null;

            ShowObservation selected = _shows[bestShow];
            _shows.RemoveAt(bestShow);
            FallbackPairs++;
            return new DisplayPair(selected.Instance, resolved.Raw, resolved.Resolved, false);
        }

        private int FindBestResolved(ShowObservation show)
        {
            int bestIndex = -1;
            int bestScore = JudgementPairingScore.NoMatch;

            for (int i = 0; i < _resolved.Count; i++)
            {
                ResolvedObservation candidate = _resolved[i];
                int score = JudgementPairingScore.Score(
                    0,
                    show.PlayerId,
                    show.Frame,
                    show.Vanilla,
                    candidate.Raw.SequenceId,
                    candidate.Raw.PlayerId,
                    candidate.Frame,
                    candidate.Raw.VanillaHitMargin.ToString());

                if (score <= bestScore)
                    continue;

                bestScore = score;
                bestIndex = i;
            }

            return bestIndex;
        }
    }
}
