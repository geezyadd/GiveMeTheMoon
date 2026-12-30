using UnityEngine;

namespace Features.GrappleModule {
    // Tells the moment a body flying in to its standing spot lands hard: it came in at least as fast as asked, and now
    // it has reached the spot or, near it, the rock has stopped it. Once for each flight in.
    public sealed class GrappleLandingImpact {
        // Near the spot, a body slowed to this share of its fastest approach has hit the rock.
        private const float STOPPED_SHARE = 0.4f;

        private float _fastest;

        public bool Step(float distance, float closingSpeed, float minSpeed, float touchDistance, float nearDistance) {
            _fastest = Mathf.Max(_fastest, closingSpeed);
            if (_fastest < minSpeed)
                return false;

            bool hasLanded = distance <= touchDistance
                             || (distance <= nearDistance && closingSpeed <= _fastest * STOPPED_SHARE);
            if (hasLanded)
                _fastest = 0f;
            return hasLanded;
        }

        public void Reset() =>
            _fastest = 0f;
    }
}
