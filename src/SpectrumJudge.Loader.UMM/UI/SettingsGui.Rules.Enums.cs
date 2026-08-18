using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Api;
using SpectrumJudge.Core;
using UnityEngine;
using UnityModManagerNet;

namespace SpectrumJudge
{
    internal static partial class SettingsGui
    {
        private static int RoundingModeIndex(string current)
        {
            if (string.Equals(current, "ToEven", StringComparison.OrdinalIgnoreCase))
                return 1;
            if (string.Equals(current, "Truncate", StringComparison.OrdinalIgnoreCase))
                return 2;
            return 0;
        }

        private static string RoundingModeValue(int index)
        {
            if (index == 1)
                return "ToEven";
            if (index == 2)
                return "Truncate";
            return "AwayFromZero";
        }

        private static int CurvedAaIndex(CurvedAntialiasingMode mode)
        {
            if (mode == CurvedAntialiasingMode.TwoX)
                return 1;
            if (mode == CurvedAntialiasingMode.FourX)
                return 2;
            return 0;
        }

        private static CurvedAntialiasingMode CurvedAaValue(int index)
        {
            if (index == 1)
                return CurvedAntialiasingMode.TwoX;
            if (index == 2)
                return CurvedAntialiasingMode.FourX;
            return CurvedAntialiasingMode.Off;
        }
    }
}
