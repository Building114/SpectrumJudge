using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace SpectrumJudge
{
    internal static partial class LocalPreferencesService
    {
        private static LocalPreferencesData Load(
            string path)
        {
            var info =
                new FileInfo(path);

            if (info.Length > 1024 * 1024)
            {
                throw new InvalidDataException(
                    "Local preferences exceeds 1 MiB.");
            }

            string json =
                File.ReadAllText(
                    path,
                    Encoding.UTF8);

            var serializer =
                new DataContractJsonSerializer(
                    typeof(LocalPreferencesData));

            LocalPreferencesData data;

            using (var stream =
                new MemoryStream(
                    Encoding.UTF8.GetBytes(json)))
            {
                data =
                    (LocalPreferencesData)
                    serializer.ReadObject(stream);
            }

            if (data == null ||
                data.SchemaVersion != LocalPreferencesPolicy.SchemaVersion)
            {
                throw new InvalidDataException(
                    "Unsupported local preferences schema.");
            }

            Normalize(data);
            return data;
        }

    }
}
