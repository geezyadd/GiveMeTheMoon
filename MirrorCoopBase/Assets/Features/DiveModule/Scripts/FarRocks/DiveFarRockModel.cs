using System;
using System.Collections.Generic;

namespace Features.DiveModule.FarRocks {
    // The rocks that are data only on this peer. Each has a slot, the same on every peer; a freed slot is used again.
    // Only DiveFarRocks writes it.
    public sealed class DiveFarRockModel {
        private readonly List<DiveFarRock> _rocks = new();
        private readonly Stack<int> _free = new();

        // A slot has another rock now, or none.
        public event Action<int> SlotChanged;
        public event Action Cleared;

        public int SlotCount => _rocks.Count;
        public int RockCount { get; private set; }

        public bool TryGet(int slot, out DiveFarRock rock) {
            rock = slot >= 0 && slot < _rocks.Count ? _rocks[slot] : default;
            return rock.IsEmpty == false;
        }

        // The server's: puts the rock into a free slot.
        public int Add(in DiveFarRock rock) {
            int slot = _free.Count > 0 ? _free.Pop() : _rocks.Count;
            Set(slot, rock);
            return slot;
        }

        // The server's: empties the slot for another rock.
        public void Remove(int slot) {
            Set(slot, default);
            _free.Push(slot);
        }

        public void Set(int slot, in DiveFarRock rock) {
            while (_rocks.Count <= slot)
                _rocks.Add(default);

            RockCount += (rock.IsEmpty ? 0 : 1) - (_rocks[slot].IsEmpty ? 0 : 1);
            _rocks[slot] = rock;
            SlotChanged?.Invoke(slot);
        }

        public void Clear() {
            _rocks.Clear();
            _free.Clear();
            RockCount = 0;
            Cleared?.Invoke();
        }
    }
}
