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
        private static readonly string[] Pages =
        {
            "ui.start", "ui.rules", "ui.visuals", "ui.stats_results", "ui.restrictions", "ui.comparison_advanced"
        };

        private static int _page;
        private static bool _initialized;
        private static string _status = string.Empty;

        internal static void Draw(UnityModManager.ModEntry modEntry)
        {
            if (!_initialized)
                RefreshEditorFields();

            GUILayout.Label(ProfileRuntimeService.BuildContextSummary());

            int nextPage = DrawChoiceGrid(_page, Pages, 3);
            if (nextPage != _page)
            {
                int requestedPage = nextPage;
                DeferUiAction(() =>
                {
                    if (_page != 1 || TryCommitRuleDraft(I18n.T("ui.switch_page")))
                    {
                        CancelPendingDeleteConfirmation();
                        _status = string.Empty;
                        _page = requestedPage;
                    }
                });
            }
            GUILayout.Space(6f);

            bool preferencesChanged = false;
            switch (_page)
            {
                case 1: DrawRulesPage();
                    break;
                case 2: DrawDisplayPage(ref preferencesChanged);
                    break;
                case 3: DrawStatisticsPage(ref preferencesChanged);
                    break;
                case 4: DrawRestrictionEditor();
                    break;
                case 5: DrawAdvancedPage(ref preferencesChanged);
                    break;
                default: DrawQuickPage(ref preferencesChanged);
                    break;
            }

            if (preferencesChanged)
                MarkPreferencesDirty();
            FlushPreferenceSaveIfDue(false);

            if (!string.IsNullOrEmpty(_status))
            {
                GUILayout.Space(6f);
                GUILayout.Label(_status);
            }
        }
    }
}
