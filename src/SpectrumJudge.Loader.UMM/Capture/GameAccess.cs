using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace SpectrumJudge
{
    internal static class GameAccess
    {
        private static readonly object CacheLock = new object();
        private static readonly Dictionary<string, MemberInfo> MemberCache =
            new Dictionary<string, MemberInfo>(StringComparer.Ordinal);

        private static readonly string[][] PlayerIdPaths =
        {
            new[] { "playerID" },
            new[] { "playerId" },
            new[] { "playerIndex" },
            new[] { "player", "playerID" },
            new[] { "player", "playerId" },
            new[] { "planetarySystem", "playerID" },
            new[] { "planetarySystem", "playerId" },
            new[] { "planetarySystem", "player", "playerID" },
            new[] { "planetarySystem", "player", "playerId" }
        };

        private static readonly string[][] TileIndexPaths =
        {
            new[] { "targetFloor", "seqID" },
            new[] { "targetFloor", "seqId" },
            new[] { "targetFloor", "sequence" },
            new[] { "targetFloor", "index" },
            new[] { "floor", "seqID" },
            new[] { "floor", "seqId" },
            new[] { "floor", "sequence" },
            new[] { "floor", "index" },
            new[] { "currentFloor", "seqID" },
            new[] { "currentFloor", "seqId" },
            new[] { "currentFloor", "sequence" },
            new[] { "currentFloor", "index" }
        };

        private static readonly string[][] AutoTilePaths =
        {
            new[] { "auto" },
            new[] { "targetFloor", "auto" },
            new[] { "floor", "auto" },
            new[] { "currentFloor", "auto" }
        };

        private static readonly string[] PlayerListNames =
        {
            "players",
            "listPlayers",
            "playerList"
        };

        private static readonly string[] PlanetarySystemNames =
        {
            "planetarySystem",
            "planetSystem"
        };

        internal static int GetPlayerId(object source)
        {
            int playerManagerIndex = ResolvePlayerManagerIndex(source);
            if (playerManagerIndex >= 0)
                return playerManagerIndex;

            return TryReadIntFromPaths(source, PlayerIdPaths, out int value)
                ? value
                : -1;
        }

        internal static int GetMarginTrackerPlayerId(object tracker)
        {
            if (tracker == null)
                return -1;

            object trackers = ResolveMarginTrackers();
            int index = IndexOfReference(trackers, tracker);
            return index >= 0 ? index : GetPlayerId(tracker);
        }

        internal static bool TryGetPlayer(
            int playerId,
            out scrPlayer player)
        {
            player = null;
            if (playerId < 0 ||
                !TryResolvePlayers(out object players) ||
                !(players is IEnumerable enumerable))
            {
                return false;
            }

            int index = 0;
            foreach (object value in enumerable)
            {
                if (index == playerId)
                {
                    player = value as scrPlayer;
                    return player != null;
                }

                index++;
            }

            return false;
        }

        internal static int GetTileIndex(object planet)
        {
            return TryReadIntFromPaths(planet, TileIndexPaths, out int value)
                ? value
                : -1;
        }

        internal static bool IsAutoTile(object source)
        {
            return TryReadBoolFromPaths(source, AutoTilePaths, out bool value) && value;
        }

        private static int ResolvePlayerManagerIndex(object source)
        {
            if (source == null ||
                !TryResolvePlayers(out object players))
            {
                return -1;
            }

            object sourcePlayer = null;
            TryReadMember(source, "player", out sourcePlayer);

            object sourceSystem = null;
            TryReadFirstMember(source, PlanetarySystemNames, out sourceSystem);

            if (!(players is IEnumerable enumerable))
                return -1;

            int index = 0;
            foreach (object player in enumerable)
            {
                if (ReferenceEquals(source, player) ||
                    ReferenceEquals(sourcePlayer, player))
                {
                    return index;
                }

                object playerSystem = null;
                TryReadFirstMember(player, PlanetarySystemNames, out playerSystem);
                if (ReferenceEquals(source, playerSystem) ||
                    ReferenceEquals(sourceSystem, playerSystem))
                {
                    return index;
                }

                index++;
            }

            return -1;
        }

        private static bool TryResolvePlayers(out object players)
        {
            players = null;

            Type managerType = AccessTools.TypeByName("scrPlayerManager");
            if (managerType == null ||
                !TryReadStaticMember(managerType, "instance", out object manager) ||
                manager == null)
            {
                return false;
            }

            return TryReadFirstMember(manager, PlayerListNames, out players) &&
                players != null;
        }

        private static object ResolveMarginTrackers()
        {
            Type mistakesType = typeof(scrMistakesManager);
            if (TryReadStaticMember(mistakesType, "marginTrackers", out object trackers) &&
                trackers != null)
            {
                return trackers;
            }

            object mistakesManager = null;
            Type playerManagerType = AccessTools.TypeByName("scrPlayerManager");
            if (playerManagerType != null &&
                TryReadStaticMember(playerManagerType, "instance", out object playerManager) &&
                playerManager != null)
            {
                TryReadMember(playerManager, "mistakesManager", out mistakesManager);
            }

            if (mistakesManager == null)
            {
                object controller = scrController.instance;
                if (controller != null)
                    TryReadMember(controller, "mistakesManager", out mistakesManager);
            }

            if (mistakesManager != null &&
                TryReadMember(mistakesManager, "marginTrackers", out trackers))
            {
                return trackers;
            }

            return null;
        }

        private static int IndexOfReference(object values, object target)
        {
            if (values == null || target == null)
                return -1;

            if (values is IList list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (ReferenceEquals(list[i], target))
                        return i;
                }

                return -1;
            }

            if (values is IEnumerable enumerable)
            {
                int index = 0;
                foreach (object value in enumerable)
                {
                    if (ReferenceEquals(value, target))
                        return index;
                    index++;
                }
            }

            return -1;
        }

        private static bool TryReadFirstMember(
            object instance,
            string[] names,
            out object value)
        {
            for (int i = 0; i < names.Length; i++)
            {
                if (TryReadMember(instance, names[i], out value))
                    return true;
            }

            value = null;
            return false;
        }

        private static bool TryReadStaticMember(
            Type type,
            string memberName,
            out object value)
        {
            value = null;
            if (type == null)
                return false;

            string key = "S|" + type.AssemblyQualifiedName + "|" + memberName;
            MemberInfo member;

            lock (CacheLock)
            {
                if (!MemberCache.TryGetValue(key, out member))
                {
                    const BindingFlags flags =
                        BindingFlags.Static |
                        BindingFlags.Public |
                        BindingFlags.NonPublic |
                        BindingFlags.FlattenHierarchy;

                    member =
                        (MemberInfo)type.GetField(memberName, flags) ??
                        type.GetProperty(memberName, flags);

                    MemberCache[key] = member;
                }
            }

            if (member == null)
                return false;

            try
            {
                if (member is FieldInfo field)
                {
                    value = field.GetValue(null);
                    return true;
                }

                if (member is PropertyInfo property &&
                    property.GetIndexParameters().Length == 0)
                {
                    value = property.GetValue(null, null);
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }

        private static bool TryReadIntFromPaths(
            object root,
            string[][] paths,
            out int value)
        {
            foreach (string[] path in paths)
            {
                object current = root;
                bool failed = false;

                foreach (string member in path)
                {
                    if (!TryReadMember(current, member, out current))
                    {
                        failed = true;
                        break;
                    }
                }

                if (!failed && TryConvertInt(current, out value))
                    return true;
            }

            value = -1;
            return false;
        }

        private static bool TryReadBoolFromPaths(
            object root,
            string[][] paths,
            out bool value)
        {
            foreach (string[] path in paths)
            {
                object current = root;
                bool failed = false;

                foreach (string member in path)
                {
                    if (!TryReadMember(current, member, out current))
                    {
                        failed = true;
                        break;
                    }
                }

                if (!failed && TryConvertBool(current, out value))
                    return true;
            }

            value = false;
            return false;
        }

        private static bool TryReadMember(
            object instance,
            string memberName,
            out object value)
        {
            value = null;
            if (instance == null)
                return false;

            Type type = instance.GetType();
            string key = "I|" + type.AssemblyQualifiedName + "|" + memberName;
            MemberInfo member;

            lock (CacheLock)
            {
                if (!MemberCache.TryGetValue(key, out member))
                {
                    const BindingFlags flags =
                        BindingFlags.Instance |
                        BindingFlags.Public |
                        BindingFlags.NonPublic;

                    member =
                        (MemberInfo)type.GetField(memberName, flags) ??
                        type.GetProperty(memberName, flags);

                    MemberCache[key] = member;
                }
            }

            if (member == null)
                return false;

            try
            {
                if (member is FieldInfo field)
                {
                    value = field.GetValue(instance);
                    return true;
                }

                if (member is PropertyInfo property &&
                    property.GetIndexParameters().Length == 0)
                {
                    value = property.GetValue(instance, null);
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }

        private static bool TryConvertInt(object input, out int value)
        {
            if (input == null)
            {
                value = -1;
                return false;
            }

            try
            {
                value = Convert.ToInt32(input);
                return true;
            }
            catch
            {
                value = -1;
                return false;
            }
        }

        private static bool TryConvertBool(object input, out bool value)
        {
            if (input == null)
            {
                value = false;
                return false;
            }

            try
            {
                value = Convert.ToBoolean(input);
                return true;
            }
            catch
            {
                value = false;
                return false;
            }
        }
    }
}
