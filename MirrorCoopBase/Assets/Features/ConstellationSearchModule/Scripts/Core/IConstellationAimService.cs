using UnityEngine;

namespace Features.ConstellationSearchModule.Scripts.Core {
    public interface IConstellationAimService {
        // Where the constellation's middle is on the sky as it is turned now. False for an id outside the catalog.
        public bool TryGetDirection(string constellationId, out Vector3 direction);

        // Degrees between the local player's view and the constellation's middle on the sky as it is turned now. False
        // without a camera or for an id outside the catalog.
        public bool TryGetViewAngle(string constellationId, out float degrees);
    }
}
