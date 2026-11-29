using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Drift {
    // Controls that also steer a drifting body (an AI's): the direction to push it in open space, world axes, at most
    // one long. A player's body is pushed by its move keys along the view instead.
    public interface IDriftSteering {
        Vector3 ReadDriftPush();

        // Multiplies the drift push's acceleration and its cap for this body (1: a player's push).
        float DriftPushScale { get; }
    }
}
