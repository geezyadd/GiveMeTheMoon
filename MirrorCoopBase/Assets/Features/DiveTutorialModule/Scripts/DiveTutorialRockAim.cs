using Features.DiveModule;
using Features.GrappleModule;
using UnityEngine;

namespace Features.DiveTutorialModule {
    // Whether the rope would hook the marked rock now, by the rope's own aim: it reaches rocks far off in the field the
    // player can hardly see, and those do not count. A crosshair that has just slipped off still counts for a moment, so
    // the lines do not blink.
    public sealed class DiveTutorialRockAim {
        private readonly GrappleAim _aim;
        private readonly float _lostSeconds;

        private DiveAsteroid _rock;
        private float _seenTime;

        public DiveTutorialRockAim(GrappleAim aim, float lostSeconds) {
            _aim = aim;
            _lostSeconds = lostSeconds;
        }

        public bool IsAimedAt(DiveAsteroid rock, Transform view) {
            if (_aim.TryAim(view, out RaycastHit hit) && hit.collider.GetComponentInParent<DiveAsteroid>() == rock) {
                _rock = rock;
                _seenTime = Time.time;
                return true;
            }

            return _rock == rock && Time.time - _seenTime <= _lostSeconds;
        }
    }
}
