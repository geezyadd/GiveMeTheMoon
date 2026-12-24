using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Copies of the rocks' materials with one colour changed, one copy for all the rocks that look the same. A colour
    // set on a renderer (a property block) keeps that renderer out of the SRP batcher, so an untouched rock wears a shared
    // copy, and only a rock that glows by itself has a block.
    public sealed class DiveRockMaterials : IDisposable {
        private readonly Dictionary<(Material source, int property, Vector4 value), Material> _copies = new();
        private readonly Dictionary<(Material source, Vector4 firstVein, int count), Material> _veinCopies = new();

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

        // The same with a rock's untouched veins, a property each. A layout is known by its first vein and their number:
        // DiveRockVeinRule lays the others out from it.
        public Material WithVeins(Material source, int[] properties, Vector4[] veins) {
            if (veins.Length == 0)
                return source;

            var key = (source, veins[0], veins.Length);
            if (_veinCopies.TryGetValue(key, out Material copy) && copy != null)
                return copy;

            copy = new Material(source) { name = source.name + " (shared copy)" };
            for (int i = 0; i < veins.Length; i++)
                copy.SetVector(properties[i], veins[i]);
            _veinCopies[key] = copy;
            return copy;
        }

        public void Dispose() {
            foreach (Material copy in _veinCopies.Values)
                if (copy != null)
                    UnityEngine.Object.Destroy(copy);
            _veinCopies.Clear();
            foreach (Material copy in _copies.Values)
                if (copy != null)
                    UnityEngine.Object.Destroy(copy);
            _copies.Clear();
        }
    }
}
