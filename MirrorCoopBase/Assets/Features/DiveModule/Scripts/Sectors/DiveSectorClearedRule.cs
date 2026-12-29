using UnityEngine;

namespace Features.DiveModule.Sectors {
    // How much of a sector is cleared, by what its rocks pay, not by how many there are (pure).
    public static class DiveSectorClearedRule {
        public static float ShareCleared(float left, float whole) =>
            whole <= 0f ? 0f : Mathf.Clamp01(1f - left / whole);
    }
}
