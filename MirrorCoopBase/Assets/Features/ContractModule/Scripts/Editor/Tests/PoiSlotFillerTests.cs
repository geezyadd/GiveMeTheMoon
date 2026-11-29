using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using NUnit.Framework;
using UnityEditor;
using Random = System.Random;

namespace Features.ContractModule.Editor.Tests {
    // How a point's slots are filled: only slots of a rule's tag, within its count and the free slots, never one slot
    // twice, the empty chance, entities the run may not have yet left out, the same seed fills the same; and the hint
    // chooser prefers a hint the contract has not used.
    public sealed class PoiSlotFillerTests {
        private const int SEEDS = 50;

        private ContractTestAssets _assets;
        private PoiSlotFiller _filler;
        private PoiTag _trap;
        private PoiTag _hint;
        private PoiEntityDefinition _mine;
        private PoiEntityDefinition _note;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            _filler = new PoiSlotFiller(new ContractWeightedPicker());
            _trap = _assets.Create<PoiTag>("trap", ("_id", "trap"));
            _hint = _assets.Create<PoiTag>("hint", ("_id", "hint"));
            _mine = _assets.Create<PoiEntityDefinition>("mine", ("_id", "mine"));
            _note = _assets.Create<PoiEntityDefinition>("note", ("_id", "note"));
        }

        [TearDown]
        public void TearDown() =>
            _assets.DestroyAll();

        [Test]
        public void EveryFillStandsInAFreeSlotOfItsRulesTagWithinItsCount() {
            PoiVariantDefinition variant = Variant((_trap, _mine, 2, 4, 0f), (_hint, _note, 1, 1, 0f));
            List<PoiTag> slots = Slots(_trap, _trap, _hint, _trap, _hint, _trap, _trap);
            for (int seed = 0; seed < SEEDS; seed++) {
                List<PoiSlotFill> fills = _filler.Fill(slots, variant, 0, new Random(seed));
                HashSet<int> used = new();
                int traps = 0;
                int hints = 0;
                foreach (PoiSlotFill fill in fills) {
                    Assert.IsTrue(used.Add(fill.SlotIndex), $"Seed {seed}: slot {fill.SlotIndex} filled twice.");
                    PoiTag expected = fill.Entity == _mine ? _trap : _hint;
                    Assert.AreEqual(expected, slots[fill.SlotIndex], $"Seed {seed}: {fill.Entity.name} in a slot of another tag.");
                    traps += fill.Entity == _mine ? 1 : 0;
                    hints += fill.Entity == _note ? 1 : 0;
                }

                Assert.That(traps, Is.InRange(2, 4), $"Seed {seed}.");
                Assert.AreEqual(1, hints, $"Seed {seed}.");
            }
        }

        [Test]
        public void ARuleFillsAtMostTheFreeSlotsOfItsTag() {
            PoiVariantDefinition variant = Variant((_trap, _mine, 5, 5, 0f));

            Assert.AreEqual(2, _filler.Fill(Slots(_trap, _hint, _trap), variant, 0, new Random(1)).Count);
        }

        [Test]
        public void AnEmptyChanceOfOneLeavesEverySlotEmpty() {
            PoiVariantDefinition variant = Variant((_trap, _mine, 3, 3, 1f));

            Assert.AreEqual(0, _filler.Fill(Slots(_trap, _trap, _trap), variant, 0, new Random(1)).Count);
        }

        [Test]
        public void AnEntityForALaterRunIsLeftOut() {
            ContractTestAssets.SetInt(_mine, "_minLoopIndex", 3);
            PoiVariantDefinition variant = Variant((_trap, _mine, 2, 2, 0f));

            Assert.AreEqual(0, _filler.Fill(Slots(_trap, _trap), variant, 2, new Random(1)).Count);
            Assert.AreEqual(2, _filler.Fill(Slots(_trap, _trap), variant, 3, new Random(1)).Count);
        }

        [Test]
        public void TheSameSeedFillsTheSame() {
            PoiVariantDefinition variant = Variant((_trap, _mine, 1, 4, 0.3f), (_hint, _note, 1, 1, 0f));
            List<PoiTag> slots = Slots(_trap, _trap, _hint, _trap, _hint, _trap);
            List<PoiSlotFill> first = _filler.Fill(slots, variant, 0, new Random(42));
            List<PoiSlotFill> second = _filler.Fill(slots, variant, 0, new Random(42));

            Assert.AreEqual(first.Count, second.Count);
            for (int i = 0; i < first.Count; i++)
                Assert.AreEqual(first[i].SlotIndex, second[i].SlotIndex);
        }

        [Test]
        public void TheHintChooserPrefersAnUnusedHintThenAnyOfThePool() {
            HintDefinition a = _assets.Create<HintDefinition>("a", ("_id", "a"), ("_text", "A"));
            HintDefinition b = _assets.Create<HintDefinition>("b", ("_id", "b"), ("_text", "B"));
            HintPoolDefinition pool = _assets.Create<HintPoolDefinition>("pool", ("_id", "pool"));
            ContractTestAssets.SetWeightedList(pool, "_hints", new UnityEngine.Object[] { a, b }, new[] { 1f, 1f });
            PoiHintChooser chooser = new(new ContractWeightedPicker());

            for (int seed = 0; seed < SEEDS; seed++)
                Assert.AreEqual(b, chooser.Choose(pool, new List<HintDefinition> { a }, new Random(seed)), $"Seed {seed}.");

            Assert.IsNotNull(chooser.Choose(pool, new List<HintDefinition> { a, b }, new Random(1)));
        }

        private PoiVariantDefinition Variant(params (PoiTag tag, PoiEntityDefinition entity, int min, int max, float emptyChance)[] rules) {
            PoiVariantDefinition variant = _assets.Create<PoiVariantDefinition>("variant", ("_id", "variant"));
            SerializedObject serialized = new(variant);
            SerializedProperty list = serialized.FindProperty("_slotFillRules");
            list.arraySize = rules.Length;
            for (int i = 0; i < rules.Length; i++) {
                SerializedProperty rule = list.GetArrayElementAtIndex(i);
                rule.FindPropertyRelative("_slotTag").objectReferenceValue = rules[i].tag;
                SerializedProperty entities = rule.FindPropertyRelative("_entities");
                entities.arraySize = 1;
                entities.GetArrayElementAtIndex(0).objectReferenceValue = rules[i].entity;
                rule.FindPropertyRelative("_count._min").intValue = rules[i].min;
                rule.FindPropertyRelative("_count._max").intValue = rules[i].max;
                rule.FindPropertyRelative("_emptyChance").floatValue = rules[i].emptyChance;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return variant;
        }

        private static List<PoiTag> Slots(params PoiTag[] tags) =>
            new(tags);
    }
}
