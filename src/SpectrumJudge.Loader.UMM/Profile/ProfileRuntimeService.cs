using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal static class ProfileRuntimeService
    {
        private static readonly object Gate = new object();
        private static Action<string> _log;
        private static SpectrumProfile _currentProfile;
        private static string _lastStatus = I18n.T("common.not_initialized_yet");
        private static string _fingerprint = string.Empty;

        internal static event Action ProfileApplied;

        internal static string ProfilePath => ProfileStorage.ProfilePath;
        internal static string LastStatus
        {
            get { lock (Gate) return _lastStatus ?? string.Empty; }
        }
        internal static string Fingerprint
        {
            get { lock (Gate) return _fingerprint ?? string.Empty; }
        }

        internal static string ShortFingerprint
        {
            get
            {
                string value = Fingerprint;
                return value.Length <= 12 ? value : value.Substring(0, 12);
            }
        }

        internal static SpectrumProfile CurrentProfile
        {
            get { lock (Gate) return _currentProfile; }
        }

        internal static string BuildContextSummary()
        {
            lock (Gate)
            {
                int count = _currentProfile != null && _currentProfile.Rules != null ? _currentProfile.Rules.Count : 0;
                string name = _currentProfile != null ? I18n.ProfileDisplayName(_currentProfile.ProfileId, _currentProfile.Name) : I18n.T("common.none");
                return string.Format(CultureInfo.InvariantCulture, I18n.T("profile.current_profile_value_value_rules"), name, count);
            }
        }

        internal static void Initialize(string modPath, Action<string> log)
        {
            _log = log;
            ProfileStorage.Initialize(modPath, log);

            if (!ProfileStorage.PrimaryExists)
            {
                SpectrumProfile builtin = BuiltinPresetCatalog.CreateEditableCopy(Builtin121Preset.ProfileId);
                SaveProfileInternal(builtin, createBackup: false);
                ApplyProfile(builtin, I18n.T("profile.created_built_121_chinese_profile"));
                return;
            }

            ReloadFromDisk(startup: true);
        }

        internal static void ReloadFromDisk(bool startup = false)
        {
            if (!startup)
                CreateRecoverySnapshot("reload");

            try
            {
                ProfileLoadResult loaded = ProfileStorage.LoadPrimary();
                string status = loaded.SourceSchemaVersion == 1 ? I18n.T("profile.loaded_v1_profile_converted_v2_memory_file")
                    : I18n.T("profile.profile_reloaded");
                ApplyProfile(loaded.Profile, status);
            }
            catch (Exception primary)
            {
                try
                {
                    if (ProfileStorage.BackupExists)
                    {
                        ProfileLoadResult loaded = ProfileStorage.LoadBackup();
                        ApplyProfile(loaded.Profile, I18n.T("profile.could_not_read_main_profile_loaded_backup"));
                        Log("[SpectrumJudge][Profile] Primary profile failed, backup loaded: " + primary.Message);
                        return;
                    }
                }
                catch (Exception backupError)
                {
                    Log("[SpectrumJudge][Profile] Backup also failed: " + backupError.Message);
                }

                SpectrumProfile safe = BuiltinPresetCatalog.CreateEditableCopy(Builtin121Preset.ProfileId);
                ApplyProfile(safe, startup ? I18n.T("profile.profile_file_has_problem_using_built_121")
                    : I18n.T("profile.reload_failed_using_built_121_chinese_profile"));
                Log("[SpectrumJudge][Profile] Profile load failed: " + primary);
            }
        }

        internal static void UseBuiltin121()
        {
            UseBuiltinPreset(Builtin121Preset.ProfileId);
        }

        internal static void UseBuiltinPreset(string presetId)
        {
            SpectrumProfile profile = BuiltinPresetCatalog.CreateEditableCopy(presetId);
            CreateRecoverySnapshot("preset");
            SaveProfileInternal(profile, createBackup: true);
            ApplyProfile(profile, I18n.T("profile.switched_preset") + I18n.ProfileDisplayName(profile.ProfileId, profile.Name));
        }

        internal static void SaveCurrent()
        {
            SpectrumProfile profile;
            lock (Gate) profile = _currentProfile;
            if (profile == null)
                throw new InvalidOperationException(I18n.T("profile.there_no_profile_save"));

            SaveProfileInternal(profile, createBackup: true);
            lock (Gate) _lastStatus = I18n.T("profile.profile_saved");
        }

        internal static string ExportCurrentJson()
        {
            SpectrumProfile profile;
            lock (Gate) profile = _currentProfile;
            if (profile == null)
                throw new InvalidOperationException(I18n.T("profile.there_no_profile_export"));
            return ProfileCodec.Serialize(profile);
        }

        internal static void ImportJson(string json)
        {
            int sourceSchema = ProfileCodec.ReadSchemaVersion(json);
            SpectrumProfile profile = ProfileCodec.Deserialize(json);
            CreateRecoverySnapshot("import");
            SaveProfileInternal(profile, createBackup: true);
            ApplyProfile(profile, sourceSchema == 1 ? I18n.T("profile.legacy_json_imported_converted_current_format")
                    : I18n.T("profile.profile_json_imported"));
        }

        internal static void UpdateRule(int index, ProfileRule rule)
        {
            SpectrumProfile updated = SpectrumProfileEditor.UpdateRule(GetCurrentOrThrow(), index, rule);
            PersistAndApply(updated, I18n.T("profile.rule_saved"));
        }

        internal static void SetRulesEnabled(IReadOnlyList<int> indexes, bool enabled)
        {
            SpectrumProfile updated = SpectrumProfileEditor.SetRulesEnabled(GetCurrentOrThrow(), indexes, enabled);
            CreateRecoverySnapshot("batch-rules");
            PersistAndApply(updated, enabled ? I18n.T("profile.rules_enabled_batch") : I18n.T("profile.rules_disabled_batch"));
        }

        internal static void CopyRuleDisplayPatch(int sourceIndex, IReadOnlyList<int> indexes, bool copyText, bool copyColor)
        {
            SpectrumProfile updated = SpectrumProfileEditor.CopyRuleDisplayPatch(GetCurrentOrThrow(), sourceIndex, indexes, copyText, copyColor);
            CreateRecoverySnapshot("batch-display");
            PersistAndApply(updated, I18n.T("profile.display_overrides_copied_batch"));
        }

        internal static int DuplicateRule(int index)
        {
            ProfileRuleEditResult result = SpectrumProfileEditor.DuplicateRule(GetCurrentOrThrow(), index);
            PersistAndApply(result.Profile, I18n.T("profile.rule_copied_continue_editing"));
            return result.SelectedIndex;
        }

        internal static int DeleteRule(int index)
        {
            ProfileRuleEditResult result = SpectrumProfileEditor.DeleteRule(GetCurrentOrThrow(), index);
            CreateRecoverySnapshot("delete-rule");
            PersistAndApply(result.Profile, I18n.T("profile.rule_deleted_related_references_cleaned_up"));
            return result.SelectedIndex;
        }

        internal static void UpdateRestriction(ProfileRestriction restriction)
        {
            SpectrumProfile updated = SpectrumProfileEditor.UpdateRestriction(GetCurrentOrThrow(), restriction);
            PersistAndApply(updated, I18n.T("profile.judgement_restrictions_saved"));
        }

        internal static bool RuleHasReferences(int index)
        {
            SpectrumProfile profile;
            lock (Gate) profile = _currentProfile;
            return SpectrumProfileEditor.RuleHasReferences(profile, index);
        }

        internal static bool HasRecoverySnapshot => ProfileStorage.HasRecoverySnapshot;

        internal static void RestoreLatestRecovery()
        {
            ProfileLoadResult loaded = ProfileStorage.LoadLatestRecovery();
            CreateRecoverySnapshot("before-restore");
            SaveProfileInternal(loaded.Profile, createBackup: true);
            ApplyProfile(loaded.Profile, I18n.T("profile.restored_previous_recovery_point_state_before_restoration"));
        }

        internal static void UpdateResultsTemplate(string template)
        {
            SpectrumProfile updated = SpectrumProfileEditor.UpdateResultsTemplate(GetCurrentOrThrow(), template);
            PersistAndApply(updated, I18n.T("profile.results_template_saved"));
        }

        private static SpectrumProfile GetCurrentOrThrow()
        {
            SpectrumProfile current;
            lock (Gate) current = _currentProfile;
            if (current == null)
                throw new InvalidOperationException(I18n.T("profile.there_no_editable_profile"));
            return current;
        }

        private static void PersistAndApply(SpectrumProfile profile, string status)
        {
            SaveProfileInternal(profile, createBackup: true);
            ApplyProfile(profile, status);
        }

        private static void CreateRecoverySnapshot(string reason)
        {
            SpectrumProfile profile;
            lock (Gate) profile = _currentProfile;
            ProfileStorage.CreateRecoverySnapshot(profile, reason);
        }

        private static void SaveProfileInternal(SpectrumProfile profile, bool createBackup)
        {
            ProfileStorage.Save(profile, createBackup);
        }

        private static void ApplyProfile(SpectrumProfile profile, string status)
        {
            string fingerprint = ComputeFingerprint(profile);

            lock (Gate)
            {
                _currentProfile = profile;
                _fingerprint = fingerprint;
                _lastStatus = status;
            }

            Action handler = ProfileApplied;
            if (handler == null)
                return;

            Delegate[] subscribers = handler.GetInvocationList();
            for (int i = 0; i < subscribers.Length; i++)
            {
                try
                {
                    ((Action)subscribers[i])();
                }
                catch (Exception ex)
                {
                    Log("[SpectrumJudge][Profile] ProfileApplied subscriber failed: " + ex.Message);
                }
            }
        }

        private static string ComputeFingerprint(SpectrumProfile profile)
        {
            return ProfileStorage.ComputeFingerprint(profile);
        }

        private static void Log(string message)
        {
            Action<string> log = _log;
            if (log != null)
                log(message);
        }
    }
}
