using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // Fills a platform's slots rule by rule: a rule takes the still free slots with its tag in a random order, as many
    // as its count (at most the free ones), leaves each one empty by its chance, and puts an entity of its pool there,
    // picked by weight among those its run may have (MinLoopIndex). The same seed fills the same.
    public sealed class PoiSlotFiller : IPoiSlotFiller {
        private readonly IContractWeightedPicker _contractWeightedPicker;

        public PoiSlotFiller(IContractWeightedPicker contractWeightedPicker) =>
            _contractWeightedPicker = contractWeightedPicker;

        public List<PoiSlotFill> Fill(IReadOnlyList<PoiTag> slotTags, PoiVariantDefinition variant, int loopIndex, Random random) {
            List<PoiSlotFill> fills = new();
            bool[] isUsed = new bool[slotTags.Count];
            foreach (PoiSlotFillRule rule in variant.SlotFillRules)
                FillRule(rule, slotTags, isUsed, loopIndex, random, fills);

            return fills;
        }

        private void FillRule(PoiSlotFillRule rule, IReadOnlyList<PoiTag> slotTags, bool[] isUsed, int loopIndex, Random random, List<PoiSlotFill> fills) {
            List<int> free = FreeSlots(rule.SlotTag, slotTags, isUsed);
            Shuffle(free, random);
            int count = Math.Min(random.Next(rule.Count.Min, rule.Count.Max + 1), free.Count);
            bool[] isAllowed = AllowedEntities(rule.Entities, loopIndex);
            for (int i = 0; i < count; i++) {
                int slot = free[i];
                isUsed[slot] = true;
                if (random.NextDouble() < rule.EmptyChance)
                    continue;

                int entity = _contractWeightedPicker.PickIndex(rule.Entities, isAllowed, random);
                if (entity >= 0)
                    fills.Add(new PoiSlotFill(slot, rule.Entities[entity]));
            }
        }

        private static List<int> FreeSlots(PoiTag tag, IReadOnlyList<PoiTag> slotTags, bool[] isUsed) {
            List<int> free = new();
            for (int i = 0; i < slotTags.Count; i++) {
                if (isUsed[i] == false && slotTags[i] == tag)
                    free.Add(i);
            }

            return free;
        }

        private static bool[] AllowedEntities(IReadOnlyList<PoiEntityDefinition> entities, int loopIndex) {
            bool[] isAllowed = new bool[entities.Count];
            for (int i = 0; i < entities.Count; i++)
                isAllowed[i] = entities[i] != null && entities[i].MinLoopIndex <= loopIndex;

            return isAllowed;
        }

        private static void Shuffle(List<int> items, Random random) {
            for (int i = items.Count - 1; i > 0; i--) {
                int j = random.Next(i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }
    }
}
