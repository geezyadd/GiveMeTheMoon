using System;
using System.Collections.Generic;

namespace Features.CharacterMovableModule.Scripts.Models {
    // The local player only moves: the rope, attacks, abilities, grips and emotes are off while somebody asks for it. The
    // walk, the jump, the look and the interact button still work (PlayerControlBlockModel takes everything).
    public sealed class PlayerActionLockModel {
        private readonly HashSet<object> _owners = new();

        public bool IsLocked => _owners.Count > 0;

        public event Action OnChanged;

        public void Request(object owner) {
            bool wasLocked = IsLocked;
            _owners.Add(owner);
            if (wasLocked == false)
                OnChanged?.Invoke();
        }

        public void Release(object owner) {
            if (_owners.Remove(owner) && IsLocked == false)
                OnChanged?.Invoke();
        }
    }
}
