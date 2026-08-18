using System;
using System.Reflection;
using UnityEngine;

namespace SpectrumJudge
{
    internal static class ReviewInputReader
    {
        private static Action<string> _log;
        private static bool _resolved;
        private static MethodInfo _getKeyMethod;
        private static MethodInfo _getKeyDownMethod;
        private static bool _unavailableLogged;

        internal static void Initialize(Action<string> log)
        {
            _log = log;
        }

        internal static bool IsHeld(KeyCode key)
        {
            return InvokeBoolean(ResolveGetKey(), key);
        }

        internal static bool WasPressed(KeyCode key)
        {
            return InvokeBoolean(ResolveGetKeyDown(), key);
        }

        private static bool InvokeBoolean(MethodInfo method, KeyCode key)
        {
            if (method == null)
            {
                LogUnavailableOnce();
                return false;
            }

            object value = method.Invoke(null, new object[] { key });
            return value is bool && (bool)value;
        }

        private static MethodInfo ResolveGetKey()
        {
            Resolve();
            return _getKeyMethod;
        }

        private static MethodInfo ResolveGetKeyDown()
        {
            Resolve();
            return _getKeyDownMethod;
        }

        private static void Resolve()
        {
            if (_resolved)
                return;

            _resolved = true;
            Type inputType = FindInputType();
            if (inputType == null)
                return;

            Type[] parameters = { typeof(KeyCode) };
            _getKeyMethod = inputType.GetMethod(
                "GetKey",
                BindingFlags.Public | BindingFlags.Static,
                null,
                parameters,
                null);
            _getKeyDownMethod = inputType.GetMethod(
                "GetKeyDown",
                BindingFlags.Public | BindingFlags.Static,
                null,
                parameters,
                null);
        }

        private static Type FindInputType()
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                try
                {
                    Type candidate = assemblies[i].GetType(
                        "UnityEngine.Input",
                        false);
                    if (candidate != null)
                        return candidate;
                }
                catch
                {
                }
            }

            try
            {
                return Type.GetType(
                    "UnityEngine.Input, UnityEngine.InputLegacyModule",
                    false);
            }
            catch
            {
                return null;
            }
        }

        private static void LogUnavailableOnce()
        {
            if (_unavailableLogged)
                return;

            _unavailableLogged = true;
            Action<string> log = _log;
            if (log != null)
            {
                log(
                    "[SpectrumJudge][Review] Unity input hotkey API unavailable; review hotkeys disabled.");
            }
        }
    }
}
