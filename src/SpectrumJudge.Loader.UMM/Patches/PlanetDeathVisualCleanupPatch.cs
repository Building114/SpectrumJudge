using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch]
    internal static class PlanetDeathVisualCleanupPatch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            const BindingFlags flags =
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly;

            MethodInfo[] methods = typeof(scrPlanet).GetMethods(flags);
            for (int i = 0; i < methods.Length; i++)
            {
                if (string.Equals(methods[i].Name, "Die", StringComparison.Ordinal))
                    yield return methods[i];
            }
        }

        private static void Prefix(scrPlanet __instance)
        {
            if (!RuntimeState.Enabled)
                return;

            try
            {
                SessionLifecycleService.PlayerDied();
            }
            catch
            {
            }
        }
    }
}
