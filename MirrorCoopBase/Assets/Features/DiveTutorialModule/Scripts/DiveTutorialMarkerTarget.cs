using System.Collections.Generic;
using Features.HintModule.Contracts;
using UnityEngine;

namespace Features.DiveTutorialModule {
    // A place to mark in the world and the lines next to its mark.
    public readonly struct DiveTutorialMarkerTarget {
        public DiveTutorialMarkerSource Source { get; }
        public Vector3 Point { get; }
        public IReadOnlyList<HintType> Hints { get; }

        public DiveTutorialMarkerIcon Icon => Source switch {
            DiveTutorialMarkerSource.DeathPlace => DiveTutorialMarkerIcon.Skull,
            DiveTutorialMarkerSource.Island => DiveTutorialMarkerIcon.Island,
            _ => DiveTutorialMarkerIcon.Ring
        };

        public DiveTutorialMarkerTarget(DiveTutorialMarkerSource source, Vector3 point, IReadOnlyList<HintType> hints) {
            Source = source;
            Point = point;
            Hints = hints;
        }
    }
}
