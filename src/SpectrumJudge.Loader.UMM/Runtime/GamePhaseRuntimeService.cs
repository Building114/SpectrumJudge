using System;

namespace SpectrumJudge
{
    internal enum GamePhaseKind
    {
        Unknown = 0,
        OutsideGame = 1,
        PlayerControl = 2,
        Paused = 3,
        Results = 4,
        Dead = 5,
        Transition = 6
    }

    internal static class GamePhaseRuntimeService
    {
        private static int _cachedFrame = -1;
        private static GamePhaseKind _cachedPhase = GamePhaseKind.OutsideGame;

        internal static GamePhaseKind Current
        {
            get
            {
                RefreshIfNeeded();
                return _cachedPhase;
            }
        }


        // Gameplay HUD uses the same concrete visibility predicate as XPerfect's counter:
        // controller + conductor exist, conductor.isGameWorld is true, and the game
        // is not paused. No reflection or permissive Unknown fallback is involved.
        internal static bool AllowsGameplayVisuals
        {
            get
            {
                try
                {
                    scrController controller = scrController.instance;
                    scrConductor conductor = scrConductor.instance;
                    return controller != null &&
                        conductor != null &&
                        conductor.isGameWorld &&
                        !controller.paused;
                }
                catch
                {
                    return false;
                }
            }
        }

        // Judgement capture is stricter than HUD visibility. XPerfect guards its
        // judgement hooks with States.PlayerControl; SpectrumJudge does the same.
        internal static bool AllowsJudgementCapture
        {
            get
            {
                try
                {
                    scrController controller = scrController.instance;
                    scrConductor conductor = scrConductor.instance;
                    if (controller == null ||
                        conductor == null ||
                        !conductor.isGameWorld ||
                        controller.paused ||
                        controller.stateMachine == null)
                    {
                        return false;
                    }

                    return (States)controller.stateMachine.GetState() == States.PlayerControl;
                }
                catch
                {
                    return false;
                }
            }
        }

        internal static bool HasGameWorldContext
        {
            get
            {
                try
                {
                    scrController controller = scrController.instance;
                    scrConductor conductor = scrConductor.instance;
                    return controller != null &&
                        conductor != null &&
                        conductor.isGameWorld;
                }
                catch
                {
                    return false;
                }
            }
        }

        internal static void Invalidate()
        {
            _cachedFrame = -1;
        }

        private static void RefreshIfNeeded()
        {
            int frame = UnityEngine.Time.frameCount;
            if (_cachedFrame == frame)
                return;

            _cachedFrame = frame;
            Resolve();
        }

        private static void Resolve()
        {
            try
            {
                scrController controller = scrController.instance;
                scrConductor conductor = scrConductor.instance;
                if (controller == null || conductor == null)
                {
                    _cachedPhase = GamePhaseKind.OutsideGame;
                    return;
                }

                if (!conductor.isGameWorld)
                {
                    _cachedPhase = GamePhaseKind.OutsideGame;
                    return;
                }

                if (controller.paused)
                {
                    _cachedPhase = GamePhaseKind.Paused;
                    return;
                }

                if (controller.stateMachine == null)
                {
                    _cachedPhase = GamePhaseKind.Transition;
                    return;
                }

                States state = (States)controller.stateMachine.GetState();
                string raw = state.ToString();

                if (state == States.PlayerControl)
                {
                    _cachedPhase = GamePhaseKind.PlayerControl;
                    return;
                }

                string normalized = raw.Replace("_", string.Empty)
                    .Replace(" ", string.Empty)
                    .ToLowerInvariant();

                if (normalized.Contains("result") ||
                    normalized.Contains("complete") ||
                    normalized.Contains("finish") ||
                    normalized.Contains("win"))
                {
                    _cachedPhase = GamePhaseKind.Results;
                    return;
                }

                if (normalized.Contains("dead") ||
                    normalized.Contains("death") ||
                    normalized.Contains("fail"))
                {
                    _cachedPhase = GamePhaseKind.Dead;
                    return;
                }

                _cachedPhase = GamePhaseKind.Transition;
            }
            catch
            {
                _cachedPhase = GamePhaseKind.OutsideGame;
            }
        }
    }
}
