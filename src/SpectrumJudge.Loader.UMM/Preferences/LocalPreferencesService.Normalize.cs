namespace SpectrumJudge
{
    internal static partial class LocalPreferencesService
    {
        private static void Normalize(LocalPreferencesData data)
        {
            LocalPreferencesPolicy.Normalize(data);
        }
    }
}
