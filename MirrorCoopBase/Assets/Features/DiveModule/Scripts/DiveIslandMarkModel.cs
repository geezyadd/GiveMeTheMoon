using UnityEngine;

namespace Features.DiveModule {
    // Local: the far island the crew is called to, marked on the screen for a player who is not there.
    public sealed class DiveIslandMarkModel {
        // Null: nothing to mark now.
        public Vector3? Place { get; set; }
    }
}
