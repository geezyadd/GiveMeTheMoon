using Features.ConstellationSearchModule.Scripts.Core;
using UnityEngine;

namespace Features.ConstellationSearchModule.Editor.Tests {
    public sealed class FakeAimService : IConstellationAimService {
        public float Angle { get; set; }

        public bool TryGetDirection(string constellationId, out Vector3 direction) {
            direction = Vector3.forward;
            return true;
        }

        public bool TryGetViewAngle(string constellationId, out float degrees) {
            degrees = Angle;
            return true;
        }
    }
}
