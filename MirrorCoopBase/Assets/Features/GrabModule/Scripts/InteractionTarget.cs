using UnityEngine;

namespace Features.GrabModule.Scripts {
    // What the local player's crosshair is on this frame.
    public readonly struct InteractionTarget {
        public InteractionTarget(Grabbable grabbable, InteractableBase usable, InteractableBase lookedAt,
                                 InteractableBase releaseUsable = null, Collider plainObject = null) {
            Grabbable = grabbable;
            Usable = usable;
            LookedAt = lookedAt;
            ReleaseUsable = releaseUsable;
            PlainObject = plainObject;
        }

        // A free item the empty hand can take.
        public Grabbable Grabbable { get; }

        // The first interactable under the crosshair that can be used right now.
        public InteractableBase Usable { get; }

        // The first interactable under the crosshair, usable or not (the hint explains why not).
        public InteractableBase LookedAt { get; }

        // The first usable interactable under the crosshair held with the release button (a module to take out), even
        // when another one comes first for the interact button (the helm's seat).
        public InteractableBase ReleaseUsable { get; }

        // An object under the crosshair that is neither an item nor an interactable: it can only show a hint.
        public Collider PlainObject { get; }
    }
}
