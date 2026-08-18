using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityModManagerNet;

namespace SpectrumJudge
{
    public static class Main
    {
        private static Harmony _harmony;
        private static GameObject _driverObject;

        internal static bool Enabled => RuntimeState.Enabled;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            try
            {
                Action<string> log = message => modEntry.Logger.Log(message);
                SettingsGui.InitializeLifecycle();
                RuntimeBootstrap.Initialize(modEntry.Path, log);

                _harmony = new Harmony(modEntry.Info.Id);
                _harmony.PatchAll(Assembly.GetExecutingAssembly());

                _driverObject = new GameObject("SpectrumJudge.RuntimeDriver");
                UnityEngine.Object.DontDestroyOnLoad(_driverObject);
                _driverObject.AddComponent<RuntimeDriver>();

                RuntimeState.Enabled = true;
                modEntry.OnToggle = OnToggle;
                modEntry.OnGUI = SettingsGui.Draw;
                modEntry.OnUnload = OnUnload;

                SafeLogInfo(
                    modEntry,
                    "[SpectrumJudge] 1.0.0 loaded.");
                return true;
            }
            catch (Exception ex)
            {
                SafeLogError(modEntry, "[SpectrumJudge] Load failed: " + ex);
                CleanupFailedLoad(modEntry);
                return false;
            }
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            bool previous = RuntimeState.Enabled;
            RuntimeState.Enabled = value;

            try
            {
                RuntimeBootstrap.OnEnabledChanged(value);
            }
            catch (Exception ex)
            {
                SafeLogError(
                    modEntry,
                    "[SpectrumJudge] toggle failed: " + ex);

                RuntimeState.Enabled = previous;
                TryLifecycleStep(
                    modEntry,
                    "rollback failed toggle",
                    () => RuntimeBootstrap.OnEnabledChanged(previous));
                return false;
            }

            SafeLogInfo(
                modEntry,
                "[SpectrumJudge] " +
                (value ? "Enabled" : "Disabled"));
            return true;
        }

        private static bool OnUnload(UnityModManager.ModEntry modEntry)
        {
            bool succeeded = true;

            if (!TryLifecycleStep(
                modEntry,
                "flush pending settings",
                SettingsGui.FlushPendingWork))
            {
                // Do not tear down a live runtime while a forced preference
                // flush is still dirty.  Returning false lets UMM keep the
                // mod loaded so the user can fix the directory and retry.
                return false;
            }

            RuntimeState.Enabled = false;

            if (!TryLifecycleStep(
                modEntry,
                "disable runtime",
                () => RuntimeBootstrap.OnEnabledChanged(false)))
            {
                succeeded = false;
            }

            if (!TryLifecycleStep(
                modEntry,
                "remove Harmony patches",
                () => Unpatch(modEntry)))
            {
                succeeded = false;
            }

            if (!TryLifecycleStep(
                modEntry,
                "destroy runtime driver",
                DestroyDriver))
            {
                succeeded = false;
            }

            if (!TryLifecycleStep(
                modEntry,
                "shutdown runtime services",
                RuntimeBootstrap.Shutdown))
            {
                succeeded = false;
            }

            return succeeded;
        }

        private static void CleanupFailedLoad(
            UnityModManager.ModEntry modEntry)
        {
            bool wasEnabled = RuntimeState.Enabled;
            RuntimeState.Enabled = false;
            ClearCallbacks(modEntry);

            if (wasEnabled)
            {
                TryLifecycleStep(
                    modEntry,
                    "disable partially loaded runtime",
                    () => RuntimeBootstrap.OnEnabledChanged(false));
            }

            TryLifecycleStep(
                modEntry,
                "remove partial Harmony patches",
                () => Unpatch(modEntry));
            TryLifecycleStep(
                modEntry,
                "destroy partial runtime driver",
                DestroyDriver);
            TryLifecycleStep(
                modEntry,
                "shutdown partially loaded services",
                RuntimeBootstrap.Shutdown);
        }

        private static void Unpatch(
            UnityModManager.ModEntry modEntry)
        {
            if (_harmony == null)
                return;

            _harmony.UnpatchAll(modEntry.Info.Id);
            _harmony = null;
        }

        private static void DestroyDriver()
        {
            GameObject driver = _driverObject;
            _driverObject = null;
            if (driver != null)
                UnityEngine.Object.Destroy(driver);
        }

        private static void ClearCallbacks(
            UnityModManager.ModEntry modEntry)
        {
            if (modEntry == null)
                return;

            modEntry.OnToggle = null;
            modEntry.OnGUI = null;
            modEntry.OnUnload = null;
        }

        private static bool TryLifecycleStep(
            UnityModManager.ModEntry modEntry,
            string step,
            Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                SafeLogError(
                    modEntry,
                    "[SpectrumJudge] " + step + " failed: " + ex);
                return false;
            }
        }

        private static void SafeLogError(
            UnityModManager.ModEntry modEntry,
            string message)
        {
            try
            {
                if (modEntry != null && modEntry.Logger != null)
                    modEntry.Logger.Error(message);
            }
            catch
            {
            }
        }

        private static void SafeLogInfo(
            UnityModManager.ModEntry modEntry,
            string message)
        {
            try
            {
                if (modEntry != null && modEntry.Logger != null)
                    modEntry.Logger.Log(message);
            }
            catch
            {
            }
        }
    }
}
