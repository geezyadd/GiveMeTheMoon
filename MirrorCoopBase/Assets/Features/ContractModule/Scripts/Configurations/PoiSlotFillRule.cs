using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // How the slots of one tag on a POI platform are filled: the entities to pick from by their weight, how many
    // slots get one and the chance a slot stays empty.
    [Serializable]
    public sealed class PoiSlotFillRule {
        [SerializeField] private PoiTag _slotTag;
        [SerializeField] private List<PoiEntityDefinition> _entities = new();
        [SerializeField] private ContractCountRange _count = new(1, 1);
        [SerializeField, Range(0f, 1f)] private float _emptyChance;

        public PoiTag SlotTag =>
            _slotTag;

        public IReadOnlyList<PoiEntityDefinition> Entities =>
            _entities;

        public ContractCountRange Count =>
            _count;

        public float EmptyChance =>
            _emptyChance;
    }
}
