using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SpectrumJudge
{
    internal enum MeterShapeMode
    {
        Auto = 0,
        Straight = 1,
        Curved = 2
    }

    internal enum MeterAnimationQuality
    {
        Performance = 0,
        Balanced = 1,
        HighQuality = 2
    }


    internal enum CurvedAntialiasingMode
    {
        Off = 1,
        TwoX = 2,
        FourX = 4
    }

    internal static partial class ProceduralMeterService
    {
        private sealed class GeneratedMeter
        {
            public Texture2D Texture;
            public Sprite Sprite;
            public int Version;
        }

        private sealed class Binding
        {
            public scrHitErrorMeter Meter;
            public Image StraightImage;
            public Image CurvedImage;
            public Sprite OriginalStraight;
            public Sprite OriginalCurved;
            public Sprite AssignedStraight;
            public Sprite AssignedCurved;
            public int VerifyAtFrame;
            public int RemainingReapply;
            public bool PendingVerify;
        }

        private const int Width = 400;
        private const int Height = 200;
        private const int MaxReapplyCount = 3;

        private static readonly JudgementResolver Resolver = new JudgementResolver();
        private static readonly Dictionary<int, Binding> Bindings = new Dictionary<int, Binding>();

        private static GeneratedMeter _straight;
        private static GeneratedMeter _curved;
        private static int _version = 1;
        private static Action<string> _log;
        private static double _bpmTimesSpeed;
        private static double _conductorPitch;
        private static double _lastTimingScale;
        private static double _generationTime;
        private static float _nextAnimatedRefreshTime;
        private static bool _timingRefreshPending;

        internal static bool Enabled { get; set; }
        internal static MeterShapeMode ShapeMode { get; set; } = MeterShapeMode.Auto;
        internal static MeterAnimationQuality AnimationQuality { get; set; } =
            MeterAnimationQuality.Balanced;
        internal static CurvedAntialiasingMode CurvedAntialiasing { get; set; } =
            CurvedAntialiasingMode.TwoX;
        internal static float CenterMarkerWidth { get; set; } = 6f;
        internal static float CenterMarkerLength { get; set; } = 23f;
        internal static float CenterMarkerRadius { get; set; } = 2f;
        internal static float CenterMarkerAlpha { get; set; } = 1f;
        internal static bool EdgeCapsEnabled { get; set; } = true;
        internal static string EdgeCapsFallbackColor { get; set; } = "#FF0000";
        internal static bool OwnershipProofMode { get; set; }

        internal static void Initialize(Action<string> log)
        {
            _log = log;
        }

        internal static void Invalidate()
        {
            _version++;
            if (Enabled && RuntimeState.Enabled && !ReviewRuntimeService.IsVanillaVisualActive)
                RefreshAll();
        }

        internal static void ObserveTiming(
            float bpmTimesSpeed,
            float conductorPitch,
            float marginScale)
        {
            if (bpmTimesSpeed <= 0f || conductorPitch <= 0f ||
                double.IsNaN(bpmTimesSpeed) || double.IsInfinity(bpmTimesSpeed) ||
                double.IsNaN(conductorPitch) || double.IsInfinity(conductorPitch))
                return;

            double newScale = bpmTimesSpeed * conductorPitch;
            double oldScale = _lastTimingScale;
            _bpmTimesSpeed = bpmTimesSpeed;
            _conductorPitch = conductorPitch;
            _lastTimingScale = newScale;

            bool timingScaleChanged =
                oldScale <= 0.0 ||
                Math.Abs(newScale - oldScale) / oldScale > 0.002;

            if (VisualColorRuntime.HasMillisecondsDependentSpecs && timingScaleChanged)
            {
                _version++;
                _timingRefreshPending = true;
            }
        }

        internal static void OnLayout(scrHitErrorMeter meter)
        {
            if (meter == null)
                return;

            VanillaMeterLifecycleService.Observe(meter);

            if (!Enabled ||
                !RuntimeState.Enabled ||
                ReviewRuntimeService.IsVanillaVisualActive)
            {
                return;
            }

            Apply(meter);
        }

        internal static void RefreshAll()
        {
            if (!Enabled || !RuntimeState.Enabled || ReviewRuntimeService.IsVanillaVisualActive)
                return;

            try
            {
                scrHitErrorMeter[] meters = VanillaMeterLifecycleService.SnapshotHosts(false);
                if (meters.Length == 0)
                {
                    VanillaMeterLifecycleService.RefreshFromScene();
                    meters = VanillaMeterLifecycleService.SnapshotHosts(false);
                }

                if (meters.Length == 0)
                {
                    return;
                }

                for (int i = 0; i < meters.Length; i++)
                    Apply(meters[i]);
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Meter] refresh failed: " + ex);
            }
        }

        private static void RefreshVisibleBindings()
        {
            scrHitErrorMeter[] meters = VanillaMeterLifecycleService.SnapshotHosts(true);
            for (int i = 0; i < meters.Length; i++)
                Apply(meters[i]);
        }

        internal static void Tick()
        {
            if (!Enabled ||
                !RuntimeState.Enabled ||
                ReviewRuntimeService.IsVanillaVisualActive ||
                Bindings.Count == 0 ||
                !VanillaMeterLifecycleService.HasVisibleHost)
            {
                return;
            }

            if (_timingRefreshPending)
            {
                _timingRefreshPending = false;
                RefreshVisibleBindings();
            }

            if (VisualColorRuntime.HasAnimatedSpecs && Time.unscaledTime >= _nextAnimatedRefreshTime)
            {
                _nextAnimatedRefreshTime =
                    Time.unscaledTime + AnimationRefreshInterval();
                _version++;
                RefreshVisibleBindings();
            }

            var dead = new List<int>();

            foreach (KeyValuePair<int, Binding> pair in Bindings)
            {
                Binding binding = pair.Value;
                if (binding == null || binding.Meter == null)
                {
                    dead.Add(pair.Key);
                    continue;
                }

                if (!VanillaMeterLifecycleService.IsVisible(binding.Meter) ||
                    !binding.PendingVerify ||
                    Time.frameCount < binding.VerifyAtFrame)
                {
                    continue;
                }

                Sprite expectedStraight = ExpectedStraightSprite();
                Sprite expectedCurved = ExpectedCurvedSprite();

                bool straightOk =
                    binding.StraightImage == null ||
                    expectedStraight == null ||
                    ReferenceEquals(binding.StraightImage.sprite, expectedStraight);

                bool curvedOk =
                    binding.CurvedImage == null ||
                    expectedCurved == null ||
                    ReferenceEquals(binding.CurvedImage.sprite, expectedCurved);

                if (straightOk && curvedOk)
                {
                    binding.PendingVerify = false;
                    continue;
                }


                if (binding.RemainingReapply <= 0)
                {
                    binding.PendingVerify = false;
                    continue;
                }

                bool wrote = false;

                if (binding.StraightImage != null &&
                    expectedStraight != null &&
                    !ReferenceEquals(binding.StraightImage.sprite, expectedStraight))
                {
                    binding.StraightImage.sprite = expectedStraight;
                    binding.AssignedStraight = expectedStraight;
                    wrote = true;
                }

                if (binding.CurvedImage != null &&
                    expectedCurved != null &&
                    !ReferenceEquals(binding.CurvedImage.sprite, expectedCurved))
                {
                    binding.CurvedImage.sprite = expectedCurved;
                    binding.AssignedCurved = expectedCurved;
                    wrote = true;
                }

                if (wrote)
                {
                    binding.RemainingReapply--;
                    binding.VerifyAtFrame = Time.frameCount + 1;
                }
                else
                {
                    binding.PendingVerify = false;
                }
            }

            for (int i = 0; i < dead.Count; i++)
                Bindings.Remove(dead[i]);
        }

    }
}
