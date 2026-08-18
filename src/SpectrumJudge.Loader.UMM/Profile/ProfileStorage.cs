using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SpectrumJudge.Core;

namespace SpectrumJudge
{
    internal sealed class ProfileLoadResult
    {
        internal SpectrumProfile Profile { get; }
        internal int SourceSchemaVersion { get; }

        internal ProfileLoadResult(SpectrumProfile profile, int sourceSchemaVersion)
        {
            Profile = profile;
            SourceSchemaVersion = sourceSchemaVersion;
        }
    }

    internal static class ProfileStorage
    {
        private static string _profilesDir;
        private static string _profilePath;
        private static string _recoveryDir;
        private static Action<string> _log;

        internal static string ProfilePath => _profilePath ?? string.Empty;
        internal static bool PrimaryExists => !string.IsNullOrEmpty(_profilePath) && File.Exists(_profilePath);
        internal static bool BackupExists => !string.IsNullOrEmpty(_profilePath) && File.Exists(_profilePath + ".bak");

        internal static void Initialize(string modPath, Action<string> log)
        {
            _log = log;
            _profilesDir = Path.Combine(modPath, "Data", "Profiles");
            _profilePath = Path.Combine(_profilesDir, "default.sjudge.json");
            _recoveryDir = Path.Combine(_profilesDir, "Recovery");
            Directory.CreateDirectory(_profilesDir);
            Directory.CreateDirectory(_recoveryDir);
        }

        internal static ProfileLoadResult LoadPrimary()
        {
            return LoadFile(_profilePath);
        }

        internal static ProfileLoadResult LoadBackup()
        {
            return LoadFile(_profilePath + ".bak");
        }

        internal static bool HasRecoverySnapshot
        {
            get
            {
                try
                {
                    return Directory.Exists(_recoveryDir) && Directory.GetFiles(_recoveryDir, "*.sjudge.json").Length > 0;
                }
                catch
                {
                    return false;
                }
            }
        }

        internal static ProfileLoadResult LoadLatestRecovery()
        {
            if (!Directory.Exists(_recoveryDir))
                throw new InvalidOperationException(I18n.T("profile.there_no_recovery_point"));

            string[] files = Directory.GetFiles(_recoveryDir, "*.sjudge.json");
            if (files.Length == 0)
                throw new InvalidOperationException(I18n.T("profile.there_no_recovery_point"));

            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            return LoadFile(files[files.Length - 1]);
        }

        internal static void CreateRecoverySnapshot(SpectrumProfile profile, string reason)
        {
            if (profile == null || string.IsNullOrEmpty(_recoveryDir))
                return;

            try
            {
                Directory.CreateDirectory(_recoveryDir);
                string safeReason = string.IsNullOrWhiteSpace(reason) ? "snapshot" : reason.Trim().Replace(' ', '-');
                string name = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture) + "_" + safeReason + ".sjudge.json";

                AtomicTextFile.WriteAllText(Path.Combine(_recoveryDir, name), ProfileCodec.Serialize(profile), createBackup: false);
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Profile] Recovery snapshot failed: " + ex.Message);
                throw new InvalidOperationException(I18n.T("profile.could_not_create_recovery_point_so_operation"), ex);
            }

            try
            {
                PruneRecoverySnapshots(12);
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Profile] Recovery pruning failed: " + ex.Message);
            }
        }

        internal static void Save(SpectrumProfile profile, bool createBackup)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));

            string json = ProfileCodec.Serialize(profile);
            Directory.CreateDirectory(_profilesDir);
            AtomicTextFile.WriteAllText(_profilePath, json, createBackup);
        }

        internal static string ComputeFingerprint(SpectrumProfile profile)
        {
            string json = ProfileCodec.Serialize(profile);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(bytes);
                var builder = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                }
                return builder.ToString();
            }
        }

        private static ProfileLoadResult LoadFile(string path)
        {
            var info = new FileInfo(path);
            if (info.Length > 4 * 1024 * 1024)
                throw new InvalidDataException(I18n.T("profile.profile_file_larger_than_4_mib_cannot"));

            string json = File.ReadAllText(path, Encoding.UTF8);
            int sourceSchema = ProfileCodec.ReadSchemaVersion(json);
            return new ProfileLoadResult(ProfileCodec.Deserialize(json), sourceSchema);
        }

        private static void PruneRecoverySnapshots(int keep)
        {
            string[] files = Directory.GetFiles(_recoveryDir, "*.sjudge.json");
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            int remove = files.Length - Math.Max(0, keep);
            for (int i = 0; i < remove; i++)
            {
                try
                {
                    File.Delete(files[i]);
                }
                catch (Exception ex)
                {
                    Log("[SpectrumJudge][Profile] Recovery snapshot could not be pruned: " + ex.Message);
                }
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
