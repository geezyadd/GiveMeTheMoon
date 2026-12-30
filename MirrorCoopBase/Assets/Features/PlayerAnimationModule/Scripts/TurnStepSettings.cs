using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How the feet of a standing body step round when it turns.
    [Serializable]
    public struct TurnStepSettings {
        [Tooltip("A foot stays on its place until the body has turned this far from it, degrees.")]
        [Min(1f)] public float StepDegrees;
        [Tooltip("A foot left behind further than this is dragged along (a very fast spin), degrees.")]
        [Min(1f)] public float MaxBehindDegrees;
        [Tooltip("How far past the body a foot may be put down, the way the body turns, degrees.")]
        [Min(0f)] public float MaxAheadDegrees;
        [Tooltip("How high a stepping foot rises, meters.")]
        [Min(0f)] public float LiftMeters;
        [Tooltip("How long a step takes in a slow turn, seconds.")]
        [Min(0.02f)] public float SlowStepSeconds;
        [Tooltip("How long a step takes in a fast turn, seconds.")]
        [Min(0.02f)] public float FastStepSeconds;
        [Tooltip("The turn whose steps are the fastest, degrees per second.")]
        [Min(1f)] public float FastTurnDegreesPerSecond;
        [Tooltip("The turn is over this long: the feet step back under the body, seconds.")]
        [Min(0f)] public float RestSeconds;
        [Tooltip("At rest a foot nearer to its place than this stays where it is, degrees. Small: the feet shuffle after every turn.")]
        [Min(0f)] public float RestDegrees;
        [Tooltip("Feet whose distances differ less than this count as equally far behind: the one on the turn's side goes, degrees.")]
        [Min(0f)] public float AlikeDegrees;
    }
}
