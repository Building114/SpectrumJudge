using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace SpectrumJudge
{
    [HarmonyPatch]
    internal static class EditorModeLifecyclePatch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("scnEditor");
            MethodInfo method = type == null
                ? null
                : AccessTools.Method(type, "SwitchToEditMode");

            if (method != null)
                yield return method;
        }

        private static void Postfix()
        {
            if (!RuntimeState.Enabled)
                return;

            try
            {
                RuntimeTransitionCoordinator.OnEditorEditMode();
            }
            catch
            {
            }
        }
    }
}
