using UnityEngine.SceneManagement;

namespace SpectrumJudge
{
    internal static class GameSceneLifecycleService
    {
        private static bool _initialized;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            _initialized = true;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            _initialized = false;
        }

        private static void OnActiveSceneChanged(Scene previous, Scene current)
        {
            RuntimeTransitionCoordinator.OnSceneChanged();
        }
    }
}
