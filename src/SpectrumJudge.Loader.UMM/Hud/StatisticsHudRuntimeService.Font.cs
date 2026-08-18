using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;
using UnityEngine.UI;


namespace SpectrumJudge
{
    internal static partial class StatisticsHudRuntimeService
    {
        internal static void ReleaseFont()
        {
            if (_dynamicFont != null)
                UnityEngine.Object.Destroy(_dynamicFont);
            _dynamicFont = null;
            _resolvedFont = null;
            _appliedFontName = string.Empty;
        }

        private static Font ResolveFont(Canvas reference)
        {
            string requested = (FontName ?? string.Empty).Trim();
            if (_resolvedFont != null && string.Equals(requested, _appliedFontName, StringComparison.Ordinal))
                return _resolvedFont;

            ReleaseFont();
            _appliedFontName = requested;

            if (requested.Length > 0)
            {
                try
                {
                    _dynamicFont = Font.CreateDynamicFontFromOSFont(requested, Math.Max(12, FontSize));
                    if (_dynamicFont != null)
                    {
                        _resolvedFont = _dynamicFont;
                        return _resolvedFont;
                    }
                }
                catch
                {
                }
            }

            try
            {
                if (reference != null)
                {
                    Text[] texts = reference.GetComponentsInChildren<Text>(true);
                    for (int i = 0; i < texts.Length; i++)
                    {
                        if (texts[i] != null && texts[i].font != null)
                        {
                            _resolvedFont = texts[i].font;
                            return _resolvedFont;
                        }
                    }
                }

                Font[] fonts = Resources.FindObjectsOfTypeAll<Font>();
                if (fonts != null && fonts.Length > 0)
                {
                    _resolvedFont = fonts[0];
                    return _resolvedFont;
                }

                _resolvedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            catch
            {
                _resolvedFont = null;
            }

            return _resolvedFont;
        }

    }
}
