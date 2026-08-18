using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class VanillaMeterLifecycleService
    {
        private sealed class HostRecord
        {
            internal scrHitErrorMeter Meter;
            internal VanillaMeterHostProbe Probe;
        }

        private const float DiscoveryIntervalSeconds = 0.15f;

        private static readonly Dictionary<int, HostRecord> Hosts =
            new Dictionary<int, HostRecord>();

        private static long _presentationEpoch;
        private static int _presentationHostId;
        private static Canvas _presentationCanvas;
        private static bool _presentationReady;
        private static int _lastVisibleCount;
        private static float _nextDiscoveryAt;

        internal static bool ShouldDrawOverlay =>
            RuntimeState.Enabled &&
            !ReviewRuntimeService.IsVanillaVisualActive &&
            _presentationReady;

        internal static bool IsPresentationReady =>
            RuntimeState.Enabled &&
            _presentationReady &&
            _presentationCanvas != null;

        internal static long PresentationEpoch => _presentationEpoch;

        internal static bool HasLiveHost
        {
            get
            {
                CleanupStaleHosts();
                return Hosts.Count > 0;
            }
        }

        internal static bool HasVisibleHost
        {
            get
            {
                CountVisibleHosts();
                return _lastVisibleCount > 0;
            }
        }

        internal static void Tick()
        {
            CleanupStaleHosts();

            if (RuntimeState.Enabled &&
                Hosts.Count == 0 &&
                Time.unscaledTime >= _nextDiscoveryAt)
            {
                _nextDiscoveryAt =
                    Time.unscaledTime + DiscoveryIntervalSeconds;
                RefreshFromScene();
                return;
            }

            RecomputePresentationState();
        }

        internal static void Observe(
            scrHitErrorMeter meter)
        {
            if (meter == null)
                return;

            VanillaMeterHostProbe probe = EnsureProbe(meter);
            RegisterHost(
                meter,
                probe);
        }

        internal static void ObserveFromProbe(
            scrHitErrorMeter meter,
            VanillaMeterHostProbe probe)
        {
            if (meter == null || probe == null)
                return;

            RegisterHost(
                meter,
                probe);
        }

        internal static void ReleaseFromProbe(
            scrHitErrorMeter meter,
            VanillaMeterHostProbe probe)
        {
            if (meter == null)
                return;

            try
            {
                int id = meter.GetInstanceID();
                HostRecord record;
                if (!Hosts.TryGetValue(id, out record))
                    return;

                if (probe != null &&
                    record.Probe != null &&
                    !ReferenceEquals(record.Probe, probe))
                {
                    return;
                }

                ProceduralMeterService.ReleaseHost(meter);
                Hosts.Remove(id);
                RecomputePresentationState();
            }
            catch
            {
            }
        }

        internal static bool TryGetReferenceCanvas(out Canvas canvas)
        {
            canvas = null;
            if (!IsPresentationReady || _presentationCanvas == null)
                return false;

            canvas = _presentationCanvas;
            return true;
        }

        internal static void Reset()
        {
            bool hadPresentation = _presentationReady;

            Hosts.Clear();
            _presentationHostId = 0;
            _presentationCanvas = null;
            _presentationReady = false;
            _lastVisibleCount = 0;
            _nextDiscoveryAt = 0f;

            if (!hadPresentation)
                return;

            _presentationEpoch++;
            RuntimeTransitionCoordinator.OnVanillaMeterPresentationChanged(
                false,
                _presentationEpoch);
        }

        private static void RecomputePresentationState()
        {
            CleanupStaleHosts();

            int nextHostId = 0;
            Canvas nextCanvas = null;
            int visibleCount = 0;

            foreach (KeyValuePair<int, HostRecord> pair in Hosts)
            {
                HostRecord record = pair.Value;
                scrHitErrorMeter meter =
                    record == null ? null : record.Meter;
                if (meter == null || !IsVisible(meter))
                    continue;

                visibleCount++;

                Canvas canvas = null;
                try
                {
                    canvas = meter.GetComponentInParent<Canvas>();
                }
                catch
                {
                }

                if (canvas == null)
                    continue;

                if (nextCanvas == null || pair.Key < nextHostId)
                {
                    nextHostId = pair.Key;
                    nextCanvas = canvas;
                }
            }

            _lastVisibleCount = visibleCount;

            bool nextReady =
                RuntimeState.Enabled &&
                nextHostId != 0 &&
                nextCanvas != null;

            bool changed =
                nextReady != _presentationReady ||
                nextHostId != _presentationHostId ||
                !ReferenceEquals(nextCanvas, _presentationCanvas);

            if (!changed)
                return;

            _presentationReady = nextReady;
            _presentationHostId = nextHostId;
            _presentationCanvas = nextCanvas;
            _presentationEpoch++;

            RuntimeTransitionCoordinator.OnVanillaMeterPresentationChanged(
                _presentationReady,
                _presentationEpoch);
        }
    }
}
