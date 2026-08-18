using System;

namespace SpectrumJudge
{
    internal static class RuntimeBootstrap
    {
        private static bool _initialized;
        private static Action<string> _log;

        internal static void Initialize(
            string modPath,
            Action<string> log)
        {
            if (_initialized)
                return;

            _log = log;
            _initialized = true;

            RuleResolutionService.Initialize();
            StatisticsRuntimeService.Initialize();
            PlayerStateRuntimeService.Initialize();
            GameSceneLifecycleService.Initialize();
            StatisticsHudRuntimeService.Initialize(log);

            DisplayRewriteService.Initialize(log);
            ProceduralMeterService.Initialize(log);
            VanillaMeterLifecycleService.RefreshFromScene();
            RestrictionRuntimeService.Initialize(log);

            RuntimeProfileApplier.Initialize();
            ReviewRuntimeService.Initialize(log);
            ReviewVisualCoordinator.Initialize();
            ApiRuntimeBridge.Initialize();

            ProfileRuntimeService.Initialize(
                modPath,
                log);

            LocalPreferencesService.Initialize(
                modPath,
                log);
        }

        internal static void OnEnabledChanged(
            bool enabled)
        {
            if (enabled)
                RuntimeTransitionCoordinator.OnRuntimeEnabled();
            else
                RuntimeTransitionCoordinator.OnRuntimeDisabled();
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            Exception firstFailure = null;

            TryShutdown("Review ForceOff", ReviewRuntimeService.ForceOff, ref firstFailure);
            TryShutdown("API bridge", ApiRuntimeBridge.Shutdown, ref firstFailure);
            TryShutdown("Review visual coordinator", ReviewVisualCoordinator.Shutdown, ref firstFailure);
            TryShutdown("Review runtime", ReviewRuntimeService.Shutdown, ref firstFailure);
            TryShutdown("Profile applier", RuntimeProfileApplier.Shutdown, ref firstFailure);
            TryShutdown("Statistics HUD", StatisticsHudRuntimeService.Shutdown, ref firstFailure);
            TryShutdown("Detailed Results font", DetailedResultsRewriteService.ReleaseFont, ref firstFailure);
            TryShutdown("Procedural Meter", ProceduralMeterService.RestoreOriginals, ref firstFailure);
            TryShutdown(
                "Vanilla Meter lifecycle",
                () => VanillaMeterLifecycleService.Reset(),
                ref firstFailure);
            TryShutdown("Scene lifecycle", GameSceneLifecycleService.Shutdown, ref firstFailure);
            TryShutdown("Display rewrite", DisplayRewriteService.Shutdown, ref firstFailure);
            TryShutdown("Player state", PlayerStateRuntimeService.Shutdown, ref firstFailure);
            TryShutdown("Statistics runtime", StatisticsRuntimeService.Shutdown, ref firstFailure);
            TryShutdown("Rule resolution", RuleResolutionService.Shutdown, ref firstFailure);

            _initialized = false;
            _log = null;

            if (firstFailure != null)
            {
                throw new InvalidOperationException(
                    "One or more runtime shutdown steps failed.",
                    firstFailure);
            }
        }

        private static void TryShutdown(
            string name,
            Action action,
            ref Exception firstFailure)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                if (firstFailure == null)
                    firstFailure = ex;

                try
                {
                    Action<string> log = _log;
                    if (log != null)
                    {
                        log(
                            "[SpectrumJudge][Shutdown] " +
                            name + ": " + ex.Message);
                    }
                }
                catch
                {
                }
            }
        }
    }
}
