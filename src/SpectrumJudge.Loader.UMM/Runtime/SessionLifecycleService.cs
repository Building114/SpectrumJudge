namespace SpectrumJudge
{
    internal static class SessionLifecycleService
    {
        internal static void StartRun()
        {
            RuntimeTransitionCoordinator.StartRun();
        }

        internal static void PlayerDied()
        {
            RuntimeTransitionCoordinator.OnPlayerDeath();
        }

        internal static void ResultsShown()
        {
            RuntimeTransitionCoordinator.OnResultsShown();
        }

        internal static void SuspendPresentation()
        {
            RuntimeTransitionCoordinator.SuspendPresentation();
        }

        internal static void BeginCheckpointRestore()
        {
            RuntimeTransitionCoordinator.BeginCheckpointRestore();
        }

        internal static void EndCheckpointRestore()
        {
            RuntimeTransitionCoordinator.EndCheckpointRestore();
        }

        internal static void MarkCheckpoint(
            string checkpointId = null)
        {
            RuntimeTransitionCoordinator.MarkCheckpoint(checkpointId);
        }

        internal static void RestoreCheckpoint(
            string checkpointId = null)
        {
            RuntimeTransitionCoordinator.RestoreCheckpoint(checkpointId);
        }

        internal static void ResetLifetime()
        {
            RuntimeTransitionCoordinator.ResetLifetime();
        }
    }
}
