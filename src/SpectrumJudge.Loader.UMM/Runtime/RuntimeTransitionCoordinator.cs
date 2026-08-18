
namespace SpectrumJudge
{
    /// <summary>
    /// Owns cross-cutting runtime transitions. Game state decides whether a
    /// feature can run; transitions only clear stale transient state or reset
    /// per-run data. They never act as a global runtime permission latch.
    /// </summary>
    internal static class RuntimeTransitionCoordinator
    {
        private static int _checkpointRestoreDepth;

        internal static void StartRun()
        {
            bool checkpointRestore = _checkpointRestoreDepth > 0;

            GamePhaseLifecycleCoordinator.Reset();
            if (!checkpointRestore)
            {
                StatisticsRuntimeService.BeginAttempt();
                PlayerStateRuntimeService.BeginRun();
            }
            DetailedResultsRewriteService.ClearVisualStates();
            DisplayRewriteService.OnRunStarted();
            RestrictionRuntimeService.ResetTransient();
            ReviewRuntimeService.BeginRunReview();
            GamePhaseRuntimeService.Invalidate();
            VanillaMeterLifecycleService.RefreshFromScene();

            if (RuntimeSettingsController.MeterEnabled)
                ProceduralMeterService.RefreshAll();
        }

        internal static void OnPlayerDeath()
        {
            CancelInFlightJudgement();
            GamePhaseRuntimeService.Invalidate();
        }

        internal static void OnResultsShown()
        {
            TimingCaptureService.DiscardPendingUncommitted();
            CancelInFlightJudgement();
            GamePhaseRuntimeService.Invalidate();
        }

        internal static void CancelInFlightJudgement()
        {
            TimingCaptureService.AbandonActiveContexts();
            DisplayRewriteService.CancelPendingWrites();
            RestrictionRuntimeService.ResetTransient();
        }

        internal static void RefreshBindings()
        {
            GamePhaseRuntimeService.Invalidate();
            VanillaMeterLifecycleService.RefreshFromScene();
            DisplayRewriteService.ResumeCustomVisuals();
            StatisticsHudRuntimeService.Rebind();

            if (RuntimeSettingsController.MeterEnabled)
                ProceduralMeterService.RefreshAll();
        }

        internal static void OnVanillaMeterPresentationChanged(
            bool active,
            long epoch)
        {
            DisplayRewriteService.OnPresentationHostChanged(
                active,
                epoch);

            if (!active)
            {
                ProceduralMeterService.RestoreOriginals();
                StatisticsHudRuntimeService.ReleasePresentation();
                return;
            }

            StatisticsHudRuntimeService.Rebind();

            if (RuntimeSettingsController.MeterEnabled)
                ProceduralMeterService.RefreshAll();
        }

        internal static void SuspendPresentation()
        {
            TimingCaptureService.AbandonActiveContexts();
            DisplayRewriteService.SuspendForGameOwnedVisual();
            RestrictionRuntimeService.ResetTransient();
        }

        internal static void BeginCheckpointRestore()
        {
            _checkpointRestoreDepth++;
        }

        internal static void EndCheckpointRestore()
        {
            if (_checkpointRestoreDepth > 0)
                _checkpointRestoreDepth--;
        }

        internal static void MarkCheckpoint(string checkpointId)
        {
            StatisticsRuntimeService.MarkCheckpoint(checkpointId);
            PlayerStateRuntimeService.MarkCheckpoint(checkpointId);
        }

        internal static void RestoreCheckpoint(string checkpointId)
        {
            if (!RuntimeSettingsController.PreserveJudgementsOnCheckpointRespawn)
            {
                StatisticsRuntimeService.RestoreCheckpoint(checkpointId);
                PlayerStateRuntimeService.RestoreCheckpoint(checkpointId);
            }

            DisplayRewriteService.OnCheckpointRestored();
            ReviewRuntimeService.OnCheckpointRestored();
            RestrictionRuntimeService.ResetTransient();
        }

        internal static void ResetLifetime()
        {
            StatisticsRuntimeService.ResetLifetime();
        }

        internal static void OnReviewVisualStateChanged(bool active)
        {
            DetailedResultsRewriteService.SetReviewActive(active);

            if (active)
            {
                DisplayRewriteService.CancelPendingWrites();
                DisplayRewriteService.RestoreOriginalVisualsForReview();
                ProceduralMeterService.RestoreOriginals();
                StatisticsHudRuntimeService.Hide();
                return;
            }

            DisplayRewriteService.ResumeCustomVisuals();
            ProceduralMeterService.Invalidate();
        }

        internal static void OnSceneChanged()
        {
            SuspendPresentation();
            ProceduralMeterService.RestoreOriginals();
            VanillaMeterLifecycleService.Reset();
            StatisticsHudRuntimeService.Hide();
            GamePhaseRuntimeService.Invalidate();
            GamePhaseLifecycleCoordinator.Reset();
        }

        internal static void OnEditorEditMode()
        {
            SuspendPresentation();
            ProceduralMeterService.RestoreOriginals();
            VanillaMeterLifecycleService.Reset();
            StatisticsHudRuntimeService.Hide();
            GamePhaseRuntimeService.Invalidate();
            GamePhaseLifecycleCoordinator.Reset();
        }

        internal static void OnRuntimeEnabled()
        {
            ResetObservedGameState();
            DetailedResultsRewriteService.SetReviewActive(
                ReviewRuntimeService.IsVanillaVisualActive);
            VanillaMeterLifecycleService.RefreshFromScene();

            if (RuntimeSettingsController.MeterEnabled)
                ProceduralMeterService.RefreshAll();
        }

        internal static void OnRuntimeDisabled()
        {
            ResetObservedGameState();
            ReviewRuntimeService.ForceOff();
            DetailedResultsRewriteService.SetReviewActive(true);
            DisplayRewriteService.CancelPendingWrites();
            DisplayRewriteService.RestoreOriginalVisuals();
            RestrictionRuntimeService.ResetTransient();
            ProceduralMeterService.RestoreOriginals();
            VanillaMeterLifecycleService.Reset();
            StatisticsHudRuntimeService.Hide();
        }

        private static void ResetObservedGameState()
        {
            _checkpointRestoreDepth = 0;
            GamePhaseRuntimeService.Invalidate();
            GamePhaseLifecycleCoordinator.Reset();
        }
    }
}
