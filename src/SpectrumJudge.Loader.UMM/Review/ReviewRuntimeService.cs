using System;

namespace SpectrumJudge
{
    internal static class ReviewRuntimeService
    {
        private static readonly object Gate = new object();
        private static Action<string> _log;
        private static bool _initialized;
        private static bool _holdActive;
        private static bool _modeEnabled;
        private static bool _lastVisualActive;
        private static bool _lastKeyState;
        private static RawJudgementEvent _lastRaw;

        internal static bool IsVanillaVisualActive =>
            _holdActive || _modeEnabled;

        internal static bool ModeEnabled => _modeEnabled;

        internal static event Action<bool> VanillaVisualStateChanged;

        internal static void Initialize(Action<string> log)
        {
            _log = log;
            ReviewInputReader.Initialize(log);
            if (_initialized)
                return;

            TimingCaptureService.RawTimingCaptured += OnRawTimingCaptured;
            _initialized = true;
            BeginRunReview();
            _lastVisualActive = IsVanillaVisualActive;
        }

        internal static void Shutdown()
        {
            if (!_initialized)
                return;

            SetModeEnabled(false);
            ForceOff();
            TimingCaptureService.RawTimingCaptured -= OnRawTimingCaptured;
            _initialized = false;
        }

        internal static void BeginRunReview()
        {
            lock (Gate)
                _lastRaw = null;
        }

        internal static void Tick()
        {
            bool pressed = false;

            if (RuntimeState.Enabled)
            {
                try
                {
                    pressed = ReviewInputReader.IsHeld(
                        LocalPreferencesService.ReviewHoldKeyCode);

                    if (ReviewInputReader.WasPressed(
                        LocalPreferencesService.ReviewToggleKeyCode))
                    {
                        SetModeEnabled(!_modeEnabled);
                    }
                }
                catch (Exception ex)
                {
                    Log(
                        "[SpectrumJudge][Review] hotkey read failed: " +
                        ex.Message);
                }
            }

            if (pressed != _lastKeyState)
            {
                _lastKeyState = pressed;
                _holdActive = pressed;
                PublishVisualStateIfChanged();
            }
        }

        internal static void SetModeEnabled(bool value)
        {
            if (_modeEnabled == value)
                return;

            _modeEnabled = value;
            PublishVisualStateIfChanged();
        }

        internal static void OnCheckpointRestored()
        {
            lock (Gate)
                _lastRaw = null;
        }

        internal static void ForceOff()
        {
            _lastKeyState = false;

            if (!_holdActive)
                return;

            _holdActive = false;
            PublishVisualStateIfChanged();
        }

        internal static ReviewSnapshot GetSnapshot()
        {
            lock (Gate)
            {
                RawJudgementEvent raw = _lastRaw;
                return new ReviewSnapshot(
                    _holdActive,
                    _modeEnabled,
                    IsVanillaVisualActive,
                    raw != null,
                    raw != null ? raw.SequenceId : 0,
                    raw != null ? raw.PlayerId : -1,
                    raw != null ? raw.TileIndex : -1,
                    raw != null ? raw.RawAngleError : 0.0,
                    raw != null ? raw.RawMillisecondsError : 0.0,
                    raw != null ? raw.VanillaHitMargin.ToString() : string.Empty);
            }
        }

        private static void OnRawTimingCaptured(RawJudgementEvent raw)
        {
            if (raw == null)
                return;

            lock (Gate)
                _lastRaw = raw;
        }


        private static void PublishVisualStateIfChanged()
        {
            bool active = IsVanillaVisualActive;
            if (_lastVisualActive == active)
                return;

            _lastVisualActive = active;

            Action<bool> handler =
                VanillaVisualStateChanged;

            if (handler == null)
                return;

            Delegate[] subscribers =
                handler.GetInvocationList();

            for (int i = 0; i < subscribers.Length; i++)
            {
                try
                {
                    ((Action<bool>)subscribers[i])(active);
                }
                catch (Exception ex)
                {
                    Log(
                        "[SpectrumJudge][Review] visual-state subscriber failed: " +
                        ex.Message);
                }
            }
        }


        private static void Log(string message)
        {
            Action<string> log = _log;
            if (log != null)
                log(message);
        }
    }
}
