using System.Collections.Generic;
using UnityEngine;

namespace Features.HintModule.Contracts {
    // The hints of an object, one line each: under the crosshair and, for an item, in the player's hand. Goes on any object with a collider on the Interactable
    // layer, an interactable or not.
    public sealed class InteractionHint : MonoBehaviour {
        [Tooltip("Shown while the object can be used, or when there is nothing to use on it.")]
        [SerializeField] private HintType[] _hints = { };

        [Tooltip("Shown while the object cannot be used: what is missing. Empty = nothing is shown.")]
        [SerializeField] private HintType[] _unusableHints = { };

        [Tooltip("For an item: shown while the player holds it in the hand, e.g. how to shoot.")]
        [SerializeField] private HintType[] _heldHints = { };

        [Tooltip("The interactable these hints belong to, when the object has several. Empty = any.")]
        [SerializeField] private Component _source;

        [Tooltip("Where in the world its hints are shown that the catalog has by the object. Empty = in the corner like the rest.")]
        [SerializeField] private Transform _place;

        public Transform Place => _place;
        public IReadOnlyList<HintType> HeldHints => _heldHints;

        public IReadOnlyList<HintType> Select(bool isUsable) =>
            isUsable ? _hints : _unusableHints;

        // The hints made for this very source win over those for any source.
        public static InteractionHint FindFor(Component source) {
            if (source == null)
                return null;

            if (source is Collider)
                return source.GetComponentInParent<InteractionHint>();

            InteractionHint fallback = null;
            foreach (InteractionHint hint in source.GetComponents<InteractionHint>()) {
                if (hint._source == source)
                    return hint;

                if (hint._source == null && fallback == null)
                    fallback = hint;
            }

            return fallback;
        }
    }
}
