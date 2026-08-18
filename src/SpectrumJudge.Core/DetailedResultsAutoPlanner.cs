using System;
using System.Collections.Generic;

namespace SpectrumJudge.Core
{
    public static class DetailedResultsAutoPlanner
    {
        public static IReadOnlyList<VanillaDetailedResultSlot> GetRemovableSlots(
            IList<ProfileRule> rules)
        {
            var result = new List<VanillaDetailedResultSlot>();
            IReadOnlyList<VanillaDetailedResultDefinition> definitions =
                VanillaDetailedResultsCatalog.GetDefinitions();

            for (int i = 0; i < definitions.Count; i++)
            {
                VanillaDetailedResultDefinition definition = definitions[i];
                if (VanillaDetailedResultsCatalog.CanAutoRemove(
                    rules,
                    definition.Slot))
                {
                    result.Add(definition.Slot);
                }
            }

            return result.AsReadOnly();
        }

        public static IReadOnlyList<string> GetInferredRemovalLabels(
            IList<ProfileRule> rules,
            string originalResultsText)
        {
            var result = new List<string>();
            IDictionary<VanillaDetailedResultSlot, string> inferred =
                DetailedResultsNativeMerge.InferVanillaTimingLabels(
                    originalResultsText);
            IReadOnlyList<VanillaDetailedResultSlot> slots =
                GetRemovableSlots(rules);

            for (int i = 0; i < slots.Count; i++)
            {
                string label;
                if (!inferred.TryGetValue(slots[i], out label) ||
                    string.IsNullOrWhiteSpace(label))
                {
                    continue;
                }

                if (!result.Contains(label))
                    result.Add(label);
            }

            return result.AsReadOnly();
        }
    }
}
