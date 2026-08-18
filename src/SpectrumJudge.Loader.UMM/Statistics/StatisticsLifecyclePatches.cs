using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch(typeof(scrController), "Start_Rewind")]
    internal static class StatisticsLevelStartPatch
    {
        private static void Postfix()
        {
            if (!RuntimeState.Enabled)
                return;

            SessionLifecycleService.StartRun();
        }
    }

    [HarmonyPatch(typeof(scrMistakesManager), "MarkCheckpoint")]
    internal static class StatisticsCheckpointMarkPatch
    {
        private static void Postfix()
        {
            if (!RuntimeState.Enabled)
                return;

            SessionLifecycleService.MarkCheckpoint();
        }
    }

    [HarmonyPatch(typeof(scrMistakesManager), "RevertToLastCheckpoint")]
    internal static class StatisticsCheckpointRestorePatch
    {
        private static void Prefix(out bool __state)
        {
            __state = RuntimeState.Enabled;
            if (__state)
                SessionLifecycleService.BeginCheckpointRestore();
        }

        private static void Postfix(bool __state)
        {
            if (!__state)
                return;

            try
            {
                SessionLifecycleService.RestoreCheckpoint();
            }
            finally
            {
                SessionLifecycleService.EndCheckpointRestore();
            }
        }

        private static Exception Finalizer(
            Exception __exception,
            bool __state)
        {
            if (__exception != null && __state)
                SessionLifecycleService.EndCheckpointRestore();

            return __exception;
        }
    }

    [HarmonyPatch]
    internal static class StatisticsResultsPatch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("DetailedResults");
            if (type == null)
                yield break;

            const BindingFlags flags =
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic;

            MethodInfo[] methods = type.GetMethods(flags);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];
                if (string.Equals(
                    method.Name,
                    "ShowForPlayer",
                    StringComparison.Ordinal))
                {
                    yield return method;
                }
            }
        }

        private static void Postfix(
            object __instance,
            object[] __args)
        {
            SessionLifecycleService.ResultsShown();
            DetailedResultsRewriteService.Rewrite(
                __instance,
                __args);
        }
    }

}
