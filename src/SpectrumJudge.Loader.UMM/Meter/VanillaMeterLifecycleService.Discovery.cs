using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class VanillaMeterLifecycleService
    {
        internal static void RefreshFromScene()
        {

            try
            {
                scrHitErrorMeter[] meters =
                    UnityEngine.Object.FindObjectsByType<scrHitErrorMeter>(
                        FindObjectsSortMode.None);

                if (meters != null)
                {
                    for (int i = 0; i < meters.Length; i++)
                        Observe(meters[i]);
                }

                RecomputePresentationState();
            }
            catch
            {
            }
        }

        internal static scrHitErrorMeter[] SnapshotHosts(bool visibleOnly)
        {
            CleanupStaleHosts();

            var result = new List<scrHitErrorMeter>();
            foreach (KeyValuePair<int, HostRecord> pair in Hosts)
            {
                HostRecord record = pair.Value;
                scrHitErrorMeter meter =
                    record == null ? null : record.Meter;
                if (meter == null)
                    continue;

                if (!visibleOnly || IsVisible(meter))
                    result.Add(meter);
            }

            return result.ToArray();
        }

        internal static bool IsVisible(scrHitErrorMeter meter)
        {
            if (meter == null)
                return false;

            try
            {
                GameObject root = meter.gameObject;
                if (root == null || !root.activeInHierarchy)
                    return false;

                bool hasKnownShape = false;

                if (meter.straightMeter != null)
                {
                    hasKnownShape = true;
                    if (meter.straightMeter.activeInHierarchy)
                        return true;
                }

                if (meter.curvedMeter != null)
                {
                    hasKnownShape = true;
                    if (meter.curvedMeter.activeInHierarchy)
                        return true;
                }

                return !hasKnownShape;
            }
            catch
            {
                return false;
            }
        }

        private static VanillaMeterHostProbe EnsureProbe(
            scrHitErrorMeter meter)
        {
            try
            {
                VanillaMeterHostProbe probe =
                    meter.GetComponent<VanillaMeterHostProbe>();
                if (probe == null)
                    probe =
                        meter.gameObject.AddComponent<VanillaMeterHostProbe>();

                probe.Bind(meter);
                return probe;
            }
            catch
            {
                return null;
            }
        }

        private static void RegisterHost(
            scrHitErrorMeter meter,
            VanillaMeterHostProbe probe)
        {
            try
            {
                int id = meter.GetInstanceID();
                HostRecord current;
                bool isNew =
                    !Hosts.TryGetValue(id, out current) ||
                    current == null ||
                    !ReferenceEquals(current.Meter, meter);

                if (isNew)
                {
                    Hosts[id] = new HostRecord
                    {
                        Meter = meter,
                        Probe = probe
                    };
                }
                else if (probe != null)
                {
                    current.Probe = probe;
                }

                RecomputePresentationState();
            }
            catch
            {
            }
        }

        private static void CleanupStaleHosts()
        {
            if (Hosts.Count == 0)
                return;

            var stale = new List<int>();
            foreach (KeyValuePair<int, HostRecord> pair in Hosts)
            {
                HostRecord record = pair.Value;
                if (record == null || record.Meter == null)
                    stale.Add(pair.Key);
            }

            for (int i = 0; i < stale.Count; i++)
            {
                Hosts.Remove(stale[i]);
            }
        }

        private static int CountVisibleHosts()
        {
            CleanupStaleHosts();

            int visible = 0;
            foreach (KeyValuePair<int, HostRecord> pair in Hosts)
            {
                HostRecord record = pair.Value;
                if (record != null && IsVisible(record.Meter))
                    visible++;
            }

            _lastVisibleCount = visible;
            return visible;
        }
    }
}
