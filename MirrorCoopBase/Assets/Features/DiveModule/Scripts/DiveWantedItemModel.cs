using UnityEngine;

namespace Features.DiveModule {
    // Local: a thing of the dive the crew is meant to go and get, marked on the screen while it has a place here.
    public sealed class DiveWantedItemModel {
        // Null: nothing to mark now.
        public Vector3? Place { get; private set; }

        public void Set(Vector3? place) =>
            Place = place;
    }
}
