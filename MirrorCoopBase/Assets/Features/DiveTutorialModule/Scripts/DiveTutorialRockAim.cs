using Features.DiveModule;
using Features.GrappleModule;
using UnityEngine;

namespace Features.DiveTutorialModule {
    // The rock the rope would hook now, by the rope's own aim. One the crosshair has just slipped off still counts for a
    // moment, so the lines do not blink.
    public sealed class DiveTutorialRockAim {
        private readonly GrappleAim _aim;
        private readonly float _lostSeconds;

        private DiveAsteroid _rock;
        private float _seenTime;

        public DiveTutorialRockAim(GrappleAim aim, float lostSeconds) {
            _aim = aim;
            _lostSeconds = lostSeconds;
        }

        // Null while the crosshair is on no rock.
        public DiveAsteroid Find(Transform view) {
            DiveAsteroid rock = _aim.TryAim(view, out RaycastHit hit) ? hit.collider.GetComponentInParent<DiveAsteroid>() : null;
            if (rock != null) {
                _rock = rock;
                _seenTime = Time.time;
            } else if (Time.time - _seenTime > _lostSeconds) {
                _rock = null;
            }

            return _rock;
        }
    }
}
