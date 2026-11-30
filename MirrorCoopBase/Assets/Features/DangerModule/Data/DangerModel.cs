using System;
using UnityEngine;

namespace Features.DangerModule.Data {
    // Local: how much danger there is near the local player, 0 (none) to 1 (the most). Nothing in the game raises it yet.
    public sealed class DangerModel {
        public float Danger { get; private set; }

        public event Action OnChanged;

        public void SetDanger(float danger) {
            danger = Mathf.Clamp01(danger);
            if (Mathf.Approximately(Danger, danger))
                return;

            Danger = danger;
            OnChanged?.Invoke();
        }
    }
}
