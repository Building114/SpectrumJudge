namespace SpectrumJudge
{
    internal static class ReviewVisualCoordinator
    {
        private static bool _initialized;

        internal static void Initialize()
        {
            if (_initialized)
                return;

            ReviewRuntimeService.VanillaVisualStateChanged +=
                RuntimeTransitionCoordinator.OnReviewVisualStateChanged;

            _initialized = true;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            ReviewRuntimeService.VanillaVisualStateChanged -=
                RuntimeTransitionCoordinator.OnReviewVisualStateChanged;

            _initialized = false;
        }
    }
}
