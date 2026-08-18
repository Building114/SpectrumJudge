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
        private sealed class VisualState
        {
            internal object Instance;
            internal object MainText;
            internal string OriginalText;
            internal Color OriginalColor;
            internal bool HasText;
            internal bool HasColor;
            internal string LastWrittenText;
            internal Color LastWrittenColor;
            internal bool HasWrittenTextHistory;
            internal bool HasWrittenColorHistory;
            internal bool TextWritten;
            internal bool ColorWritten;
            internal int ConfirmAfterFrame;
            internal string VanillaHitMargin;
            internal bool Confirmed;
            internal bool CapturedOwnedText;
            internal bool CapturedOwnedColor;
            internal long SequenceId;
            internal int PlayerId;
        }

        private sealed class VanillaObservation
        {
            internal string Text;
        }

        private readonly List<VisualState> _states = new List<VisualState>();
        private readonly Dictionary<int, VanillaObservation> _latestVanillaByPlayer =
            new Dictionary<int, VanillaObservation>();
        private readonly Dictionary<Type, MemberInfo> _mainTextCache =
            new Dictionary<Type, MemberInfo>();
        private readonly Dictionary<Type, PropertyInfo> _textPropertyCache =
            new Dictionary<Type, PropertyInfo>();
        private readonly Dictionary<Type, PropertyInfo> _colorPropertyCache =
            new Dictionary<Type, PropertyInfo>();

        private readonly Action<string> _log;

        internal HitTextVisualWriter(Action<string> log)
        {
            _log = log;
        }

        internal void ObserveOriginal(
            object instance,
            long sequenceId,
            int playerId,
            string vanillaHitMargin,
            int readDelayFrames,
            bool reviewActive)
        {
            if (instance == null)
                return;

            try
            {
                object mainText = ResolveMainText(instance);
                if (mainText == null)
                    return;

                VisualState previous = FindState(instance);
                var state = new VisualState
                {
                    Instance = instance,
                    MainText = mainText,
                    ConfirmAfterFrame = Time.frameCount + Math.Max(0, readDelayFrames),
                    VanillaHitMargin = vanillaHitMargin ?? string.Empty,
                    SequenceId = sequenceId,
                    PlayerId = playerId,
                    HasWrittenTextHistory = previous != null && previous.HasWrittenTextHistory,
                    HasWrittenColorHistory = previous != null && previous.HasWrittenColorHistory,
                    LastWrittenText = previous != null ? previous.LastWrittenText : null,
                    LastWrittenColor = previous != null ? previous.LastWrittenColor : default(Color)
                };

                Type type = mainText.GetType();
                PropertyInfo text = GetTextProperty(type);
                if (text != null && text.CanRead)
                {
                    state.OriginalText = text.GetValue(mainText, null) as string;
                    if (previous != null &&
                        previous.HasWrittenTextHistory &&
                        string.Equals(state.OriginalText, previous.LastWrittenText, StringComparison.Ordinal))
                    {
                        state.OriginalText = VanillaTextRuntime.Resolve(vanillaHitMargin, null);
                        state.CapturedOwnedText = true;
                    }
                    state.HasText = !string.IsNullOrEmpty(state.OriginalText);
                }

                PropertyInfo color = GetColorProperty(type);
                if (color != null && color.CanRead && color.PropertyType == typeof(Color))
                {
                    object value = color.GetValue(mainText, null);
                    if (value is Color)
                    {
                        Color current = (Color)value;
                        if (previous != null &&
                            previous.HasWrittenColorHistory &&
                            ColorsClose(current, previous.LastWrittenColor) &&
                            previous.HasColor)
                        {
                            state.OriginalColor = previous.OriginalColor;
                            state.CapturedOwnedColor = true;
                        }
                        else
                        {
                            state.OriginalColor = current;
                        }
                        state.HasColor = true;
                    }
                }

                RemoveState(instance);
                if (_states.Count >= 32)
                    _states.RemoveAt(0);
                _states.Add(state);

                if (reviewActive)
                    RestoreCapturedOwnedVisual(state);

                if (readDelayFrames <= 0)
                    ConfirmOriginal(state);
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Display] capture original failed: " + ex.Message);
            }
        }

        internal void ConfirmPending()
        {
            int frame = Time.frameCount;
            for (int i = 0; i < _states.Count; i++)
            {
                VisualState state = _states[i];
                if (state == null || state.Confirmed || frame < state.ConfirmAfterFrame)
                    continue;
                ConfirmOriginal(state);
            }
        }

        internal bool Apply(
            DisplayWriteJob job,
            bool writeText,
            bool writeColor)
        {
            if (job == null || job.Instance == null || job.Raw == null || job.Resolved == null)
                return false;

            try
            {
                object mainText = ResolveMainText(job.Instance);
                if (mainText == null)
                {
                    return false;
                }

                bool changed = false;
                Type type = mainText.GetType();
                VisualState state = FindState(job.Instance);
                if (state == null)
                {
                    return false;
                }

                if (state.SequenceId > 0 &&
                    job.Raw.SequenceId > 0 &&
                    state.SequenceId != job.Raw.SequenceId)
                {
                    return false;
                }

                if (writeText && job.Resolved.Text.IsSet)
                {
                    PropertyInfo textProperty = GetTextProperty(type);
                    if (textProperty != null && textProperty.CanWrite)
                    {
                        string value = VanillaTextRuntime.ExpandTemplate(
                            job.Resolved.Text.Value,
                            job.Raw,
                            job.Resolved,
                            state != null && state.HasText ? state.OriginalText : null);

                        textProperty.SetValue(mainText, value ?? string.Empty, null);
                        if (state != null)
                        {
                            state.TextWritten = true;
                            state.HasWrittenTextHistory = true;
                            state.LastWrittenText = value ?? string.Empty;
                        }
                        changed = true;
                    }
                }

                if (writeColor && job.Resolved.ColorSpec.IsSet)
                {
                    Color color;
                    if (VisualColorRuntime.TryEvaluateNow(
                        job.Resolved.ColorSpec.Value,
                        job.Resolved.Facts.AngleDegrees,
                        job.Resolved.Facts.Milliseconds,
                        out color))
                    {
                        PropertyInfo colorProperty = GetColorProperty(type);
                        if (colorProperty != null &&
                            colorProperty.CanWrite &&
                            colorProperty.PropertyType == typeof(Color))
                        {
                            colorProperty.SetValue(mainText, color, null);
                            if (state != null)
                            {
                                state.ColorWritten = true;
                                state.HasWrittenColorHistory = true;
                                state.LastWrittenColor = color;
                            }
                            changed = true;
                        }
                    }
                }

                if (!changed)
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Display] write failed: " + ex);
                return false;
            }
        }

    }
}
