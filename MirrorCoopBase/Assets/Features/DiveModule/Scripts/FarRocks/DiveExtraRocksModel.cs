using System.Collections.Generic;

namespace Features.DiveModule.FarRocks {
    // The server's rocks the debug window has put into the field on top of its own. Each has a size no other rock has, and
    // is known by it as data and as an object; what it falls apart into is not. They are no part of a run: never saved.
    public sealed class DiveExtraRocksModel {
        private readonly HashSet<float> _sizes = new();

        public DiveExtraRocksModel(DiveFarRockModel farRocks) =>
            farRocks.Cleared += Clear;

        public bool HasAny => _sizes.Count > 0;

        // False: a rock has this size already.
        public bool Add(float size) =>
            _sizes.Add(size);

        public bool Contains(float size) =>
            _sizes.Contains(size);

        public void Clear() =>
            _sizes.Clear();
    }
}
