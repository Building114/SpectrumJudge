using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SpectrumJudge.Core;
using UnityEngine;

namespace SpectrumJudge
{
    internal static partial class DetailedResultsRewriteService
    {
        private static int? ResolvePlayerId(
            object detailedResults,
            object[] args)
        {
            int value;
            if (TryResolveFromArgs(args, out value))
                return value;
            if (TryResolveFromInstance(detailedResults, out value))
                return value;
            return null;
        }

        private static bool TryResolveFromArgs(object[] args, out int playerId)
        {
            playerId = 0;
            if (args == null)
                return false;

            for (int i = 0; i < args.Length; i++)
            {
                object value = args[i];
                if (value == null)
                    continue;

                if (TryReadPlayerIndex(value, out playerId))
                    return true;

                if (value is int)
                {
                    int numeric = (int)value;
                    if (numeric >= 0 && numeric <= 15)
                    {
                        playerId = numeric;
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool TryResolveFromInstance(object instance, out int playerId)
        {
            playerId = 0;
            if (instance == null)
                return false;

            string[] names =
            {
                "playerIndex",
                "playerId",
                "currentPlayer",
                "player",
                "planet"
            };

            for (int i = 0; i < names.Length; i++)
            {
                try
                {
                    object value = HarmonyLib.Traverse.Create(instance)
                        .Field(names[i])
                        .GetValue();
                    if (value != null && TryReadPlayerIndex(value, out playerId))
                        return true;
                }
                catch
                {
                }

                try
                {
                    object value = HarmonyLib.Traverse.Create(instance)
                        .Property(names[i])
                        .GetValue();
                    if (value != null && TryReadPlayerIndex(value, out playerId))
                        return true;
                }
                catch
                {
                }
            }

            return false;
        }

        private static bool TryReadPlayerIndex(object value, out int playerId)
        {
            playerId = 0;
            if (value == null)
                return false;

            int resolved = GameAccess.GetPlayerId(value);
            if (resolved >= 0)
            {
                playerId = resolved;
                return true;
            }

            if (value is int)
            {
                int numeric = (int)value;
                if (numeric >= 0 && numeric <= 15)
                {
                    playerId = numeric;
                    return true;
                }
            }

            string[] names =
            {
                "playerIndex",
                "playerId",
                "index"
            };

            for (int i = 0; i < names.Length; i++)
            {
                try
                {
                    object nested = HarmonyLib.Traverse.Create(value)
                        .Field(names[i])
                        .GetValue();
                    if (nested is int)
                    {
                        int numeric = (int)nested;
                        if (numeric >= 0 && numeric <= 15)
                        {
                            playerId = numeric;
                            return true;
                        }
                    }
                }
                catch
                {
                }

                try
                {
                    object nested = HarmonyLib.Traverse.Create(value)
                        .Property(names[i])
                        .GetValue();
                    if (nested is int)
                    {
                        int numeric = (int)nested;
                        if (numeric >= 0 && numeric <= 15)
                        {
                            playerId = numeric;
                            return true;
                        }
                    }
                }
                catch
                {
                }
            }

            return false;
        }
    }
}
