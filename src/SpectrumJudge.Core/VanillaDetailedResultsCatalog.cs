using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public enum VanillaDetailedResultSlot
    {
        EPerfect = 0,
        Perfect = 1,
        LPerfect = 2,
        TooEarly = 3,
        Early = 4,
        Late = 5
    }

    public sealed class VanillaDetailedResultDefinition
    {
        public VanillaDetailedResultSlot Slot { get; }
        public string Margin { get; }
        public bool HasFiniteRange { get; }
        public double Minimum { get; }
        public double Maximum { get; }
        public bool IncludeMinimum { get; }
        public bool IncludeMaximum { get; }

        internal VanillaDetailedResultDefinition(
            VanillaDetailedResultSlot slot,
            string margin,
            bool hasFiniteRange,
            double minimum,
            double maximum,
            bool includeMinimum,
            bool includeMaximum)
        {
            Slot = slot;
            Margin = margin ?? string.Empty;
            HasFiniteRange = hasFiniteRange;
            Minimum = minimum;
            Maximum = maximum;
            IncludeMinimum = includeMinimum;
            IncludeMaximum = includeMaximum;
        }
    }

    public static class VanillaDetailedResultsCatalog
    {
        // This order mirrors the vanilla txtResults layout:
        // row 1: EPerfect, Perfect, LPerfect
        // row 2: TooEarly, Early, Late
        private static readonly VanillaDetailedResultDefinition[] Definitions =
        {
            new VanillaDetailedResultDefinition(
                VanillaDetailedResultSlot.EPerfect,
                "EPerfect",
                true,
                -45.0,
                -30.0,
                true,
                false),
            new VanillaDetailedResultDefinition(
                VanillaDetailedResultSlot.Perfect,
                "Perfect",
                true,
                -30.0,
                30.0,
                true,
                true),
            new VanillaDetailedResultDefinition(
                VanillaDetailedResultSlot.LPerfect,
                "LPerfect",
                true,
                30.0,
                45.0,
                false,
                true),
            // TooEarly is open-ended in vanilla. Auto ownership uses the
            // finite range covered by the built-in original-like profile so
            // a finite rule set can intentionally replace this result slot.
            new VanillaDetailedResultDefinition(
                VanillaDetailedResultSlot.TooEarly,
                "TooEarly",
                true,
                -360.0,
                -60.0,
                true,
                false),
            new VanillaDetailedResultDefinition(
                VanillaDetailedResultSlot.Early,
                "Early",
                true,
                -60.0,
                -45.0,
                true,
                false),
            new VanillaDetailedResultDefinition(
                VanillaDetailedResultSlot.Late,
                "Late",
                true,
                45.0,
                60.0,
                false,
                true)
        };

        public static IReadOnlyList<VanillaDetailedResultDefinition> GetDefinitions()
        {
            return Array.AsReadOnly(Definitions);
        }

        public static VanillaDetailedResultDefinition Find(
            VanillaDetailedResultSlot slot)
        {
            for (int i = 0; i < Definitions.Length; i++)
            {
                if (Definitions[i].Slot == slot)
                    return Definitions[i];
            }

            return null;
        }

        public static bool CanAutoRemove(
            IList<ProfileRule> rules,
            VanillaDetailedResultSlot slot)
        {
            VanillaDetailedResultDefinition definition = Find(slot);
            if (definition == null || !definition.HasFiniteRange)
                return false;

            return RuleCoverageAnalyzer.CoversAngleRange(
                rules,
                definition.Minimum,
                definition.Maximum,
                definition.IncludeMinimum,
                definition.IncludeMaximum);
        }
    }
}
