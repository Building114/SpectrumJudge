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
        private static bool TryGetBatchRuleIndexes(out List<int> indexes)
        {
            SpectrumProfile profile = ProfileRuntimeService.CurrentProfile;
            string error;
            indexes = null;
            if (profile == null || profile.Rules == null || profile.Rules.Count == 0)
            {
                _status = I18n.T("rules.there_no_rules_available_batch_editing");
                return false;
            }
            if (!TryParseRuleSelection(_ruleBatchSelection, profile.Rules.Count, out indexes, out error))
            {
                _status = error;
                return false;
            }
            return indexes != null && indexes.Count > 0;
        }

        private static void ApplyBatchEnabled(bool enabled)
        {
            if (!TryCommitRuleDraft(I18n.T("rules.save_before_batch_operation")))
                return;

            List<int> indexes;
            if (!TryGetBatchRuleIndexes(out indexes))
                return;
            RunUiAction(() => ProfileRuntimeService.SetRulesEnabled(indexes, enabled),
                enabled ? I18n.T("rules.selected_rules_enabled") : I18n.T("rules.selected_rules_disabled"), I18n.T("rules.batch_edit_failed"), true);
        }

        private static void ApplyBatchDisplayPatch(bool text, bool color)
        {
            if (!TryCommitRuleDraft(I18n.T("rules.save_before_batch_operation")))
                return;

            List<int> indexes;
            if (!TryGetBatchRuleIndexes(out indexes))
                return;
            int sourceIndex = _selectedRuleIndex;
            RunUiAction(() => ProfileRuntimeService.CopyRuleDisplayPatch(sourceIndex, indexes,
                    text, color), I18n.T("rules.current_rule_text_color_was_copied_selected"), I18n.T("rules.batch_copy_failed"), true);
        }
    }
}
