using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal sealed partial class HitTextVisualWriter
    {
        internal void RestoreTextOnly()
        {
            for (int i = _states.Count - 1; i >= 0; i--)
            {
                VisualState state = _states[i];
                if (state == null || state.MainText == null || !state.TextWritten || !state.HasText)
                    continue;

                try
                {
                    PropertyInfo text = GetTextProperty(state.MainText.GetType());
                    if (text != null && text.CanRead && text.CanWrite)
                    {
                        string current = text.GetValue(state.MainText, null) as string;
                        if (string.Equals(current, state.LastWrittenText, StringComparison.Ordinal))
                        {
                            text.SetValue(state.MainText, state.OriginalText ?? string.Empty, null);
                        }
                    }
                    state.TextWritten = false;
                }
                catch (Exception ex)
                {
                    Log("[SpectrumJudge][Display] text restore failed: " + ex.Message);
                }
            }
        }

        internal void RestoreColorOnly()
        {
            for (int i = _states.Count - 1; i >= 0; i--)
            {
                VisualState state = _states[i];
                if (state == null || state.MainText == null || !state.ColorWritten || !state.HasColor)
                    continue;

                try
                {
                    PropertyInfo color = GetColorProperty(state.MainText.GetType());
                    if (color != null && color.CanRead && color.CanWrite && color.PropertyType == typeof(Color))
                    {
                        object currentValue = color.GetValue(state.MainText, null);
                        if (currentValue is Color && ColorsClose((Color)currentValue, state.LastWrittenColor))
                        {
                            color.SetValue(state.MainText, state.OriginalColor, null);
                        }
                    }
                    state.ColorWritten = false;
                }
                catch (Exception ex)
                {
                    Log("[SpectrumJudge][Display] color restore failed: " + ex.Message);
                }
            }
        }

        internal void Restore(bool force)
        {
            if (force)
                ConfirmPendingForReview();

            for (int i = _states.Count - 1; i >= 0; i--)
            {
                VisualState state = _states[i];
                if (state == null || state.MainText == null)
                {
                    _states.RemoveAt(i);
                    continue;
                }

                try
                {
                    Type type = state.MainText.GetType();
                    if ((state.TextWritten || (force && state.HasWrittenTextHistory)) && state.HasText)
                    {
                        PropertyInfo text = GetTextProperty(type);
                        if (text != null && text.CanRead && text.CanWrite)
                        {
                            string current = text.GetValue(state.MainText, null) as string;
                            if (force || string.Equals(current, state.LastWrittenText, StringComparison.Ordinal))
                            {
                                text.SetValue(state.MainText, state.OriginalText ?? string.Empty, null);
                            }
                        }
                    }

                    if ((state.ColorWritten || (force && state.HasWrittenColorHistory)) && state.HasColor)
                    {
                        PropertyInfo color = GetColorProperty(type);
                        if (color != null && color.CanRead && color.CanWrite && color.PropertyType == typeof(Color))
                        {
                            object currentValue = color.GetValue(state.MainText, null);
                            if (currentValue is Color &&
                                (force || ColorsClose((Color)currentValue, state.LastWrittenColor)))
                            {
                                color.SetValue(state.MainText, state.OriginalColor, null);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log("[SpectrumJudge][Display] restore failed: " + ex.Message);
                }

                if (force && ReviewRuntimeService.IsVanillaVisualActive)
                {
                    state.TextWritten = false;
                    state.ColorWritten = false;
                }
                else
                {
                    _states.RemoveAt(i);
                }
            }

        }

        internal void ClearObservedState()
        {
            _states.Clear();
            _latestVanillaByPlayer.Clear();
        }

        internal string GetLatestVanillaText(int playerId)
        {
            VanillaObservation value;
            return _latestVanillaByPlayer.TryGetValue(playerId, out value) && value != null
                ? value.Text ?? string.Empty
                : string.Empty;
        }

        private void ConfirmPendingForReview()
        {
            for (int i = 0; i < _states.Count; i++)
            {
                VisualState state = _states[i];
                if (state == null || state.Confirmed)
                    continue;

                string fallback = VanillaTextRuntime.Resolve(state.VanillaHitMargin, null);
                if (!string.IsNullOrEmpty(fallback))
                {
                    state.OriginalText = fallback;
                    state.HasText = true;
                }
                state.Confirmed = true;
            }
        }

        private void ConfirmOriginal(VisualState state)
        {
            if (state == null || state.MainText == null || state.Confirmed)
                return;

            try
            {
                Type type = state.MainText.GetType();
                PropertyInfo text = GetTextProperty(type);
                if (text != null && text.CanRead)
                {
                    string current = text.GetValue(state.MainText, null) as string;
                    if (state.HasWrittenTextHistory &&
                        string.Equals(current, state.LastWrittenText, StringComparison.Ordinal))
                    {
                        current = null;
                    }

                    string resolved = VanillaTextRuntime.Resolve(state.VanillaHitMargin, current);
                    if (!string.IsNullOrEmpty(resolved))
                    {
                        state.OriginalText = resolved;
                        state.HasText = true;
                    }
                }

                PropertyInfo color = GetColorProperty(type);
                if (color != null && color.CanRead && color.PropertyType == typeof(Color))
                {
                    object value = color.GetValue(state.MainText, null);
                    if (value is Color)
                    {
                        Color current = (Color)value;
                        if (!(state.HasWrittenColorHistory && ColorsClose(current, state.LastWrittenColor)))
                        {
                            state.OriginalColor = current;
                            state.HasColor = true;
                        }
                    }
                }

                state.Confirmed = true;
                if (state.PlayerId >= 0 && state.HasText)
                {
                    _latestVanillaByPlayer[state.PlayerId] = new VanillaObservation
                    {
                        Text = state.OriginalText ?? string.Empty
                    };
                }
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Display] confirm original failed: " + ex.Message);
            }
        }

        private void RestoreCapturedOwnedVisual(VisualState state)
        {
            if (state == null || state.MainText == null)
                return;

            try
            {
                Type type = state.MainText.GetType();
                if (state.CapturedOwnedText && state.HasText)
                {
                    PropertyInfo text = GetTextProperty(type);
                    if (text != null && text.CanWrite)
                    {
                        text.SetValue(state.MainText, state.OriginalText ?? string.Empty, null);
                    }
                }

                if (state.CapturedOwnedColor && state.HasColor)
                {
                    PropertyInfo color = GetColorProperty(type);
                    if (color != null && color.CanWrite && color.PropertyType == typeof(Color))
                    {
                        color.SetValue(state.MainText, state.OriginalColor, null);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Display] review restore failed: " + ex.Message);
            }
        }

    }
}
