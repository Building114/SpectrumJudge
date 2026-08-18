
namespace SpectrumJudge
{
    internal static class GamePhaseLifecycleCoordinator
    {
        private static GamePhaseKind _lastPhase = GamePhaseKind.Unknown;
        private static bool _hasPhase;

        internal static void Tick()
        {
            GamePhaseKind phase = GamePhaseRuntimeService.Current;
            if (_hasPhase && phase == _lastPhase)
                return;

            GamePhaseKind previous = _lastPhase;
            _lastPhase = phase;
            _hasPhase = true;

            if (!RuntimeState.Enabled)
                return;

            if (phase == GamePhaseKind.Dead)
            {
                SessionLifecycleService.PlayerDied();
                return;
            }

            if (phase == GamePhaseKind.Results)
            {
                SessionLifecycleService.ResultsShown();
                return;
            }

            if (phase == GamePhaseKind.Paused ||
                phase == GamePhaseKind.OutsideGame)
            {
                RuntimeTransitionCoordinator.CancelInFlightJudgement();
                return;
            }

            if (phase == GamePhaseKind.PlayerControl &&
                previous != GamePhaseKind.PlayerControl)
            {
                RuntimeTransitionCoordinator.RefreshBindings();
            }
        }

        internal static void Reset()
        {
            _hasPhase = false;
            _lastPhase = GamePhaseKind.Unknown;
        }

    }
}
