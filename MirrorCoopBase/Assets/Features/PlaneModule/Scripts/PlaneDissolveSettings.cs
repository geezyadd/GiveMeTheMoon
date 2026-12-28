using System;
using UnityEngine;

namespace Features.PlaneModule {
    // How the plane appears and how what is left of it goes away.
    [Serializable]
    public sealed class PlaneDissolveSettings {
        // A material of the plane and the one it wears instead while it dissolves.
        [Serializable]
        private struct Pair {
            public Material Usual;
            public Material Dissolving;
        }

        [Tooltip("The called plane appears over this long, seconds. It comes into its player's view about 0.7 s after the call: shorter than that, so that they see it whole.")]
        [SerializeField, Min(0.05f)] private float _appearSeconds = 0.5f;
        [Tooltip("A torn off wing goes away over this long, seconds: the last of its Wing Seconds.")]
        [SerializeField, Min(0.05f)] private float _vanishSeconds = 1.5f;
        [Tooltip("Every material of the plane needs its own copy here with the shader Dissolve Lit; a part without one is not dissolved.")]
        [SerializeField] private Pair[] _materials = Array.Empty<Pair>();

        public float AppearSeconds => _appearSeconds;
        public float VanishSeconds => _vanishSeconds;

        // Null: this material has none.
        public Material DissolvingOf(Material usual) {
            foreach (Pair pair in _materials)
                if (pair.Usual == usual)
                    return pair.Dissolving;

            return null;
        }
    }
}
