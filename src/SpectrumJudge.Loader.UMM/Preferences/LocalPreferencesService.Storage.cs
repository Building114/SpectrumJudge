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
        private static void SaveInternal(
            bool createBackup)
        {
            if (string.IsNullOrWhiteSpace(_path))
                return;

            Normalize(_current);

            var serializer =
                new DataContractJsonSerializer(
                    typeof(LocalPreferencesData));

            string json;

            using (var stream =
                new MemoryStream())
            {
                serializer.WriteObject(
                    stream,
                    _current);

                json =
                    Encoding.UTF8.GetString(
                        stream.ToArray());
            }

            AtomicTextFile.WriteAllText(
                _path,
                json,
                createBackup);
        }

        private static void Log(
            string message)
        {
            Action<string> log = _log;

            if (log != null)
                log(message);
        }
    }
}
