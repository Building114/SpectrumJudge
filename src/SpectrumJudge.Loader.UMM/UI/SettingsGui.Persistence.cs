using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Api;
using SpectrumJudge.Core;
using UnityEngine;
using UnityModManagerNet;

namespace SpectrumJudge
{
    internal static partial class SettingsGui
    {
        private static bool _preferencesDirty;
        private static float _preferencesDirtyAt;
        private static bool _meterVisualDirty;
        private static int _preferenceSaveFailures;
        private static float _preferenceRetryAt;

        private static void MarkPreferencesDirty()
        {
            _preferencesDirty = true;
            _preferencesDirtyAt = Time.realtimeSinceStartup;
            _preferenceSaveFailures = 0;
            _preferenceRetryAt = 0f;
        }

        private static void FlushPreferenceSaveIfDue(bool force)
        {
            if (!_preferencesDirty)
                return;

            float now = Time.realtimeSinceStartup;
            if (!force && _preferenceRetryAt > now)
                return;

            Event current = force ? null : Event.current;
            bool inputFinished = current != null && (current.type == EventType.MouseUp || current.type == EventType.KeyUp);
            if (!force && !inputFinished && now - _preferencesDirtyAt < 0.35f)
                return;

            try
            {
                bool recoveredFromFailure = _preferenceSaveFailures > 0;
                if (_meterVisualDirty)
                {
                    RuntimeSettingsController.InvalidateMeter();
                    _meterVisualDirty = false;
                }
                LocalPreferencesService.SaveFromRuntime();
                _preferencesDirty = false;
                _preferenceSaveFailures = 0;
                _preferenceRetryAt = 0f;
                if (recoveredFromFailure)
                    _status = I18n.T("common.settings_saved_disk_writes_working_again");
            }
            catch (Exception ex)
            {
                _preferenceSaveFailures = Math.Min(6, _preferenceSaveFailures + 1);
                float retryDelay = (float)Math.Min(30.0, Math.Pow(2.0, _preferenceSaveFailures - 1));
                _preferenceRetryAt = now + retryDelay;
                _preferencesDirtyAt = now;
                _status = I18n.T("common.failed_save_settings") + I18n.Error(ex.Message) +
                    I18n.T("common.retrying") + retryDelay.ToString("0", CultureInfo.InvariantCulture) + I18n.T("common.seconds");
            }
        }

        private static void ResetPreferencePersistenceState()
        {
            _preferencesDirty = false;
            _preferencesDirtyAt = 0f;
            _meterVisualDirty = false;
            _preferenceSaveFailures = 0;
            _preferenceRetryAt = 0f;
        }

        private static void RefreshEditorFields()
        {
            NumericFieldTexts.Clear();
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            if (profile == null)
                return;

            ProfileRestriction restriction = profile.Restriction ?? new ProfileRestriction();
            _restrictionMinText = restriction.Minimum.ToString("0.########", CultureInfo.InvariantCulture);
            _restrictionMaxText = restriction.Maximum.ToString("0.########", CultureInfo.InvariantCulture);
            _restrictionIncludeMinimum = restriction.IncludeMinimum;
            _restrictionIncludeMaximum = restriction.IncludeMaximum;
            _restrictionRangeBaselineSignature = BuildRestrictionRangeDraftSignature();
            _restrictionRuleIds = restriction.RuleIds == null ? string.Empty : string.Join(",", restriction.RuleIds.ToArray());
            _restrictionRuleSelection = FormatRuleSelection(profile, restriction.RuleIds);
            _resultsTemplateText = profile.ResultsTemplate ?? string.Empty;
            _resultsTemplateBaseline = _resultsTemplateText;
            _statisticsFontNameText = RuntimeSettingsController.StatisticsHudFontName ?? string.Empty;
            _resultsFontNameText = RuntimeSettingsController.ResultsFontName ?? string.Empty;
            _reviewHoldKeyText = LocalPreferencesService.ReviewHoldKeyName;
            _reviewToggleKeyText = LocalPreferencesService.ReviewToggleKeyName;
            RefreshRuleFields();
            _initialized = true;
        }

        private static void RunUiAction(Action action, Func<string> success, string failure, bool refreshEditor)
        {
            DeferUiAction(() =>
            {
                try
                {
                    action();
                    _status = success != null ? success() : string.Empty;
                    if (refreshEditor)
                        RefreshEditorFields();
                }
                catch (Exception ex)
                {
                    _status = (string.IsNullOrWhiteSpace(failure) ? I18n.T("common.operation_failed") : failure) + "：" + I18n.Error(ex.Message);
                }
            });
        }

        private static void RunUiAction(Action action, string success, string failure, bool refreshEditor)
        {
            RunUiAction(action, () => success, failure, refreshEditor);
        }
    }
}
