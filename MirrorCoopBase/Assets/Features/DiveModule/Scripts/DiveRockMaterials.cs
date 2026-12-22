using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Copies of the rocks' materials with one colour changed, one copy for all the rocks that look the same. A colour
    // set on a renderer (a property block) keeps that renderer out of the SRP batcher, so an untouched rock wears a shared
    // copy, and only a rock that glows by itself has a block.
    public sealed class DiveRockMaterials : IDisposable {
        private readonly Dictionary<(Material source, int property, Vector4 value), Material> _copies = new();

        // The value is what the material's inspector would show.
        public Material With(Material source, int property, Vector4 value) {
            var key = (source, property, value);
            if (_copies.TryGetValue(key, out Material copy) && copy != null)
                return copy;

            copy = new Material(source) { name = source.name + " (shared copy)" };
            copy.SetVector(property, value);
            _copies[key] = copy;
            return copy;
        }

        public void Dispose() {
            foreach (Material copy in _copies.Values)
                if (copy != null)
                    UnityEngine.Object.Destroy(copy);
            _copies.Clear();
        }
    }
}
