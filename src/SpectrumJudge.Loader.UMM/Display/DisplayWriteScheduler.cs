using System;
using System.Collections.Generic;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal sealed class DisplayWriteJob
    {
        internal object Instance;
        internal RawJudgementEvent Raw;
        internal ResolvedJudgement Resolved;
        internal int[] Frames;
        internal int NextIndex;
    }

    internal sealed class DisplayWriteScheduler
    {
        private readonly List<DisplayWriteJob> _jobs = new List<DisplayWriteJob>();

        internal int Count => _jobs.Count;
        internal long RetargetedJobs { get; private set; }

        internal void CancelForInstance(object instance)
        {
            if (instance == null)
                return;

            for (int i = _jobs.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(_jobs[i].Instance, instance))
                    continue;
                _jobs.RemoveAt(i);
                RetargetedJobs++;
            }
        }

        internal void Schedule(
            DisplayPair pair,
            int currentFrame,
            int readDelayFrames,
            DisplayWriteStrategy strategy)
        {
            if (pair == null)
                return;

            CancelForInstance(pair.Instance);

            int writeCount =
                DisplayWriteStrategyPolicy.GetWriteCount(strategy);
            var frames = new int[writeCount];
            for (int i = 0; i < writeCount; i++)
            {
                frames[i] = currentFrame +
                    DisplayWriteStrategyPolicy.GetEffectiveFrameOffset(
                        strategy,
                        i,
                        readDelayFrames);
            }

            _jobs.Add(new DisplayWriteJob
            {
                Instance = pair.Instance,
                Raw = pair.Raw,
                Resolved = pair.Resolved,
                Frames = frames,
                NextIndex = 0
            });
        }

        internal void Tick(int currentFrame, Action<DisplayWriteJob> writer)
        {
            if (writer == null)
                return;

            for (int i = _jobs.Count - 1; i >= 0; i--)
            {
                DisplayWriteJob job = _jobs[i];
                if (job.NextIndex >= job.Frames.Length)
                {
                    _jobs.RemoveAt(i);
                    continue;
                }

                if (currentFrame < job.Frames[job.NextIndex])
                    continue;

                writer(job);
                job.NextIndex++;

                if (job.NextIndex >= job.Frames.Length)
                    _jobs.RemoveAt(i);
            }
        }

        internal void Clear()
        {
            _jobs.Clear();
        }
    }
}
