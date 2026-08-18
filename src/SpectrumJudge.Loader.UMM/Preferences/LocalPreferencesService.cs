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
        private static readonly object Gate = new object();

        private static string _path;
        private static Action<string> _log;
        private static LocalPreferencesData _current = LocalPreferencesData.Defaults();

        private static string _status = I18n.T("common.not_initialized_yet");

        internal static string PathOnDisk => _path ?? string.Empty;

        internal static string ReviewHoldKeyName
        {
            get
            {
                lock (Gate)
                {
                    return _current.ReviewHoldKey ?? LocalPreferencesPolicy.DefaultReviewHoldKey.ToString();
                }
            }
        }

        internal static KeyCode ReviewHoldKeyCode
        {
            get
            {
                KeyCode value;

                return LocalPreferencesPolicy.TryParseReviewKey(ReviewHoldKeyName, out value) ? value : LocalPreferencesPolicy.DefaultReviewHoldKey;
            }
        }

        internal static string ReviewToggleKeyName
        {
            get
            {
                lock (Gate)
                {
                    return _current.ReviewToggleKey ?? LocalPreferencesPolicy.DefaultReviewToggleKey.ToString();
                }
            }
        }

        internal static KeyCode ReviewToggleKeyCode
        {
            get
            {
                KeyCode value;

                return LocalPreferencesPolicy.TryParseReviewKey(ReviewToggleKeyName, out value) ? value : LocalPreferencesPolicy.DefaultReviewToggleKey;
            }
        }

        internal static void Initialize(string modPath, Action<string> log)
        {
            _log = log;

            string dir = System.IO.Path.Combine(modPath, "Data", "Preferences");

            Directory.CreateDirectory(dir);

            _path = System.IO.Path.Combine(dir, "local.sjudge.json");

            if (!File.Exists(_path))
            {
                _current = LocalPreferencesData.Defaults();
                ApplyLanguage(_current);

                SaveInternal(createBackup: false);

                _status = I18n.T("common.local_settings_created");
            }
            else
            {
                try
                {
                    _current = Load(_path);
                    ApplyLanguage(_current);

                    _status = I18n.T("common.local_settings_loaded");
                }
                catch (Exception primaryError)
                {
                    Log("[SpectrumJudge][Preferences] primary load failed: " + primaryError);

                    string backupPath = _path + ".bak";
                    try
                    {
                        if (!File.Exists(backupPath))
                        {
                            throw new FileNotFoundException("Local preferences backup does not exist.", backupPath);
                        }

                        _current = Load(backupPath);
                        ApplyLanguage(_current);
                        _status = I18n.T("common.could_not_read_main_local_settings_file");

                        Log("[SpectrumJudge][Preferences] backup loaded after primary failure.");
                    }
                    catch (Exception backupError)
                    {
                        _current = LocalPreferencesData.Defaults();
                        ApplyLanguage(_current);

                        _status = I18n.T("common.could_not_read_local_settings_file_its");

                        Log("[SpectrumJudge][Preferences] backup load failed: " + backupError);
                    }
                }
            }

            ApplyToRuntime();
        }

        internal static void ApplyToRuntime()
        {
            LocalPreferencesData data;

            lock (Gate)
                data = _current;

            RuntimePreferencesApplier.Apply(data);
        }

        internal static void SaveFromRuntime()
        {
            lock (Gate)
            {
                _current = RuntimePreferencesApplier.Capture(_current.ReviewHoldKey ?? LocalPreferencesPolicy.DefaultReviewHoldKey.ToString(),
                        _current.ReviewToggleKey ?? LocalPreferencesPolicy.DefaultReviewToggleKey.ToString());

                SaveInternal(createBackup: true);

                _status = I18n.T("common.local_settings_saved");
            }
        }

        internal static void SetReviewHoldKey(string keyName)
        {
            SetKey(keyName, true);
        }

        internal static void SetReviewToggleKey(string keyName)
        {
            SetKey(keyName, false);
        }

        private static void ApplyLanguage(LocalPreferencesData data)
        {
            UiLanguage language = LocalPreferencesPolicy.ParseDefinedEnumOrDefault(data != null ? data.UiLanguage : null,
                LocalPreferencesPolicy.DefaultUiLanguage);
            I18n.SetLanguage(language);
        }
    }
}
