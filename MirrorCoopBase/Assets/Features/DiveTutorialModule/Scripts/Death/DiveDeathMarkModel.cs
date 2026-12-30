using UnityEngine;

namespace Features.DiveTutorialModule.Death {
    // Local: where this peer's player died last and has not been back to since.
    public sealed class DiveDeathMarkModel {
        // Null: nothing to go back to.
        public Vector3? Place { get; private set; }
        // Not while the player is dead or a window has the controls.
        public bool IsShown { get; private set; }

        public void Set(Vector3? place, bool isShown) {
            Place = place;
            IsShown = isShown && place.HasValue;
        }
    }
}
