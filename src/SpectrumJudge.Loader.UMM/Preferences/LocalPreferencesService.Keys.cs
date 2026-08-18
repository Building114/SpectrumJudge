using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class LocalPreferencesService
    {
        internal static UiLanguage UiLanguage
        {
            get
            {
                lock (Gate)
                {
                    return LocalPreferencesPolicy.ParseDefinedEnumOrDefault(_current.UiLanguage, LocalPreferencesPolicy.DefaultUiLanguage);
                }
            }
        }

        internal static void SetUiLanguage(UiLanguage language)
        {
            lock (Gate)
            {
                _current.UiLanguage = language.ToString();
                I18n.SetLanguage(language);
            }
        }

        private static void SetKey(string keyName, bool hold)
        {
            KeyCode parsed;

            if (!LocalPreferencesPolicy.TryParseReviewKey(keyName, out parsed))
            {
                throw new ArgumentException(I18n.T("common.unknown_key_name") + keyName, nameof(keyName));
            }

            lock (Gate)
            {
                string previousHold = _current.ReviewHoldKey;

                string previousToggle = _current.ReviewToggleKey;

                if (hold)
                    _current.ReviewHoldKey = parsed.ToString();
                else
                    _current.ReviewToggleKey = parsed.ToString();

                try
                {
                    SaveInternal(createBackup: true);
                }
                catch
                {
                    // Normalize may resolve a key conflict by changing the
                    // opposite key. A failed write must roll back the pair as
                    // one transaction, not only the field the user edited.
                    _current.ReviewHoldKey = previousHold;
                    _current.ReviewToggleKey = previousToggle;
                    throw;
                }

                _status = hold ? I18n.T("common.vanilla_comparison_hold_key_saved") : I18n.T("common.vanilla_comparison_toggle_key_saved");
            }
        }
    }
}
