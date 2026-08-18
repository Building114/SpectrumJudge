using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch]
    [HarmonyPriority(Priority.Last)]
    internal static class HitTextShowPatch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (MethodInfo method in typeof(scrHitTextMesh).GetMethods(flags))
            {
                if (string.Equals(method.Name, "Show", StringComparison.Ordinal))
                    yield return method;
            }
        }

        private static void Postfix(object __instance, object[] __args)
        {
            if (!RuntimeState.Enabled)
                return;

            try
            {
                DisplayRewriteService.ObserveShow(__instance, __args);
            }
            catch
            {
            }
        }
    }
}
