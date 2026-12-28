using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Continuation {
    // The field as a run left it: every rock and the islands with air.
    public sealed class DiveSavedField {
        public readonly List<DiveSavedRock> Rocks = new();
        public readonly List<Vector3> Islands = new();
    }
}
