using UnityEngine;

namespace Features.VoiceModule.Passages {
    // A place far away that is looked into and entered from here (a television with a level inside): voices pass between
    // the two as if they were side by side.
    public readonly struct VoicePassageRule {
        private readonly Vector3 _entrance;
        private readonly float _entranceReach;
        private readonly Vector3 _placeEntrance;
        private readonly Vector3 _placeCenter;
        private readonly float _placeRadius;

        // placeEntrance: where in the far place those at the entrance are heard from.
        public VoicePassageRule(
            Vector3 entrance,
            float entranceReach,
            Vector3 placeEntrance,
            Vector3 placeCenter,
            float placeRadius) {
            _entrance = entrance;
            _entranceReach = entranceReach;
            _placeEntrance = placeEntrance;
            _placeCenter = placeCenter;
            _placeRadius = placeRadius;
        }

        // False: the passage has nothing to do with these two. True: the voice is not lost on the way, and heardFrom is
        // where it comes from for this listener.
        public bool TryCarry(Vector3 mouth, Vector3 listener, out Vector3 heardFrom) {
            heardFrom = mouth;
            bool isMouthInPlace = IsInPlace(mouth);
            bool isListenerInPlace = IsInPlace(listener);
            // Who looks into the place listens from there, far over the one inside.
            if (isMouthInPlace && isListenerInPlace)
                return true;

            if (isListenerInPlace && IsAtEntrance(mouth)) {
                heardFrom = _placeEntrance;
                return true;
            }

            if (isMouthInPlace && IsAtEntrance(listener)) {
                heardFrom = _entrance;
                return true;
            }

            return false;
        }

        // Who looks in has their ears in the place and their body outside; the one inside has both there.
        public VoiceSize GetSize(Vector3 mouth, Vector3 listener, Vector3 listenerBody) {
            if (IsInPlace(listener) == false)
                return VoiceSize.Same;

            if (IsInPlace(listenerBody))
                return IsAtEntrance(mouth) ? VoiceSize.Big : VoiceSize.Same;

            return IsInPlace(mouth) ? VoiceSize.Small : VoiceSize.Same;
        }

        private bool IsInPlace(Vector3 point) =>
            Vector3.Distance(point, _placeCenter) <= _placeRadius;

        private bool IsAtEntrance(Vector3 point) =>
            Vector3.Distance(point, _entrance) <= _entranceReach;
    }
}
