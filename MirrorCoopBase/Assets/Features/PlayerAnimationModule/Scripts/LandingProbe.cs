using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Looks along a flying body's way for something it reaches within the given time at its speed now.
    public sealed class LandingProbe {
        private const int MAX_HITS = 16;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
        private readonly Transform _player;
        private readonly Transform _ragdoll;

        // The player and the ragdoll (a root of its own while awake) are not something to land on.
        public LandingProbe(Transform player, Transform ragdoll) {
            _player = player;
            _ragdoll = ragdoll;
        }

        public bool IsLandingSoon(Vector3 position, Vector3 velocity, float seconds, float radius, LayerMask mask) {
            float speed = velocity.magnitude;
            if (speed * seconds <= 0f)
                return false;

            int count = Physics.SphereCastNonAlloc(position, radius, velocity / speed, _hits, speed * seconds, mask,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) {
                Transform hit = _hits[i].transform;
                if (hit.IsChildOf(_player) == false && hit.IsChildOf(_ragdoll) == false)
                    return true;
            }

            return false;
        }
    }
}
