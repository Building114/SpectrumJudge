using System;
using System.IO;
using System.Text;

namespace SpectrumJudge
{
    internal static class AtomicTextFile
    {
        internal static void WriteAllText(
            string path,
            string contents,
            bool createBackup)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("A target path is required.", nameof(path));
            if (contents == null)
                throw new ArgumentNullException(nameof(contents));

            string temp = path + ".tmp";
            string backup = path + ".bak";
            File.WriteAllText(temp, contents, new UTF8Encoding(false));

            if (!File.Exists(path))
            {
                File.Move(temp, path);
                return;
            }

            try
            {
                if (createBackup && File.Exists(backup))
                    File.Delete(backup);

                File.Replace(
                    temp,
                    path,
                    createBackup ? backup : null,
                    true);
            }
            catch
            {
                if (createBackup)
                    File.Copy(path, backup, true);

                try
                {
                    File.Delete(path);
                    File.Move(temp, path);
                }
                catch
                {
                    if (createBackup &&
                        !File.Exists(path) &&
                        File.Exists(backup))
                    {
                        try
                        {
                            File.Copy(backup, path, false);
                        }
                        catch
                        {
                        }
                    }

                    throw;
                }
            }
        }
    }
}
