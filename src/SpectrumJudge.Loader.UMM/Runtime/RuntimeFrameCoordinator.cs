namespace SpectrumJudge
{
    internal static class RuntimeFrameCoordinator
    {
        internal static void Update()
        {
            SettingsGui.DrainDeferredActions();
            VanillaMeterLifecycleService.Tick();
            GamePhaseLifecycleCoordinator.Tick();
            ReviewRuntimeService.Tick();
            DisplayRewriteService.Tick();
            StatisticsHudRuntimeService.Tick();
        }

        internal static void LateUpdate()
        {
            ProceduralMeterService.Tick();
        }

        internal static void DrawOverlay()
        {
            ReviewOverlayRenderer.Draw();
        }
    }
}
