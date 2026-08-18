using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SpectrumJudge
{
    internal enum StatisticsHudHorizontalAnchor
    {
        Left = 0, Center = 1, Right = 2
    }

    internal static partial class StatisticsHudRuntimeService
    {
        private sealed class CountItem
        {
            public long Value;
            public Color Color;
        }

        private static readonly List<Text> Rows = new List<Text>();
        private static GameObject _canvasObject;
        private static Canvas _canvas;
        private static Transform _referenceParent;
        private static Font _dynamicFont;
        private static Font _resolvedFont;
        private static string _appliedFontName = string.Empty;
        private static Action<string> _log;
        private static int _lastSortingOrder = int.MinValue;

        internal static bool Enabled { get; set; }
        internal static int FontSize { get; set; } = 18;
        internal static int MinimumFontSize { get; set; } = 8;
        internal static bool AutoFit { get; set; } = true;
        internal static int MaximumRows { get; set; } = 6;
        internal static float Spacing { get; set; } = 8f;
        internal static float OffsetX { get; set; }
        internal static float OffsetY { get; set; } = 64f;
        internal static float Alpha { get; set; } = 0.96f;
        internal static float MaxWidthRatio { get; set; } = 0.94f;
        internal static float RowSpacing { get; set; } = 3f;
        internal static bool ShowPlayerLabels { get; set; } = true;
        internal static bool ShowZeroCounts { get; set; } = true;
        internal static string FontName { get; set; } = string.Empty;
        internal static StatisticsHudHorizontalAnchor HorizontalAnchor { get; set; } = StatisticsHudHorizontalAnchor.Center;

        internal static bool ShadowEnabled { get; set; } = true;
        internal static float ShadowAlpha { get; set; } = 0.72f;
        internal static float ShadowOffsetX { get; set; } = 1.5f;
        internal static float ShadowOffsetY { get; set; } = 1.5f;
        internal static int LayerOffset { get; set; } = 1;

        internal static void Initialize(Action<string> log)
        {
            _log = log;
        }

        internal static void Tick()
        {
            if (!Enabled || !RuntimeState.Enabled || !VanillaMeterLifecycleService.IsPresentationReady || ReviewRuntimeService.IsVanillaVisualActive)
            {
                ReleasePresentation();
                return;
            }

            try
            {
                EnsureCanvas();
                if (_canvas == null)
                    return;

                ApplyLayer();
                Render();
            }
            catch (Exception ex)
            {
                ReleasePresentation();
                Log("[SpectrumJudge][StatisticsOverlay] " + ex);
            }
        }

        internal static void Hide()
        {
            for (int i = 0; i < Rows.Count; i++)
            {
                if (Rows[i] != null)
                    Rows[i].gameObject.SetActive(false);
            }
        }

        internal static void Shutdown()
        {
            ReleaseFont();
            DestroyCanvas();
        }

        internal static void Rebind()
        {
            DestroyCanvas();
        }

        internal static void ReleasePresentation()
        {
            DestroyCanvas();
        }

        private static void EnsureCanvas()
        {
            Canvas reference;
            if (!VanillaMeterLifecycleService.TryGetReferenceCanvas(out reference) || reference == null)
            {
                DestroyCanvas();
                return;
            }

            Transform desiredParent = reference.transform;
            if (_canvasObject != null && _referenceParent == desiredParent)
            {
                return;
            }

            DestroyCanvas();

            _canvasObject = new GameObject("SpectrumJudge_StatisticsOverlay");
            _canvasObject.layer = reference.gameObject.layer;

            RectTransform rect = _canvasObject.AddComponent<RectTransform>();
            rect.SetParent(desiredParent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _canvas = _canvasObject.AddComponent<Canvas>();
            _canvas.overrideSorting = true;

            _referenceParent = desiredParent;
            _lastSortingOrder = int.MinValue;
            ResolveFont(reference);
        }

        private static void DestroyCanvas()
        {
            if (_canvasObject != null)
                UnityEngine.Object.Destroy(_canvasObject);

            _canvasObject = null;
            _canvas = null;
            _referenceParent = null;
            _lastSortingOrder = int.MinValue;
            Rows.Clear();
        }

        private static void ApplyLayer()
        {
            Canvas reference;
            if (!VanillaMeterLifecycleService.TryGetReferenceCanvas(out reference) || reference == null)
            {
                DestroyCanvas();
                return;
            }

            int baseOrder = reference.sortingOrder;
            int layerId = reference.sortingLayerID;
            int order = baseOrder + Math.Max(-16, Math.Min(16, LayerOffset));

            if (_canvas.sortingLayerID != layerId)
                _canvas.sortingLayerID = layerId;

            if (_lastSortingOrder != order)
            {
                _canvas.sortingOrder = order;
                _lastSortingOrder = order;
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
