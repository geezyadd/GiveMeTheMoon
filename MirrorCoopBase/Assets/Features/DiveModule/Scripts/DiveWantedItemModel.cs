using UnityEngine;

namespace Features.DiveModule {
    // Local: a thing of the dive the crew is meant to go and get, marked on the screen while it has a place here.
    public sealed class DiveWantedItemModel {
        // Null: nothing to mark now.
        public Vector3? Place { get; private set; }

        private object _owner;

        // Each thing sets its own place every frame; one with no place does not take away another's.
        public void Set(object owner, Vector3? place) {
            if (place == null && _owner != owner)
                return;

            _owner = place == null ? null : owner;
            Place = place;
        }
    }
}
