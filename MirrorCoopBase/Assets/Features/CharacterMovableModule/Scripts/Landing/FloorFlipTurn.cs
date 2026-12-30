using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // The turn a body shows through a somersault: on forward, head over heels, from however it was flying (head first as a
    // rule) until it is upright again, facing where it goes. A world rotation, laid over that facing. When the animation
    // goes over by itself, it alone turns the body: it is joined where the body already is.
    public sealed class FloorFlipTurn {
        // Upright by this share of the somersault: the feet wait for the floor, not the other way round.
        public const float UprightShare = 0.8f;
        private const float FullTurn = 360f;

        private Vector3 _side;
        private Quaternion _leftOver;
        private float _startAngle;
        private float _endAngle = FullTurn;

        // From this tilt over the facing shown until now to the facing the body lands with. On a floor it
        // goes on to the next upright. minDegrees above 0: with less than this to go it goes over once more, if that takes
        // no more than maxDegrees.
        public void Begin(Quaternion tilt, float shownYaw, float landingYaw, float minDegrees = 0f, float maxDegrees = 0f) {
            Quaternion landingFacing = Quaternion.Euler(0f, landingYaw, 0f);
            Quaternion start = tilt * Quaternion.Euler(0f, shownYaw, 0f) * Quaternion.Inverse(landingFacing);
            _side = landingFacing * Vector3.right;
            Vector3 up = Vector3.ProjectOnPlane(start * Vector3.up, _side);
            _startAngle = up.sqrMagnitude > 0.01f ? Vector3.SignedAngle(Vector3.up, up, _side) : 0f;
            _endAngle = minDegrees > 0f ? _startAngle + Turn(minDegrees, maxDegrees) : FullTurn;
            _leftOver = Quaternion.Inverse(Quaternion.AngleAxis(_startAngle, _side)) * start;
        }

        private float Turn(float minDegrees, float maxDegrees) {
            float toUpright = Mathf.Repeat(-_startAngle, FullTurn);
            return toUpright < minDegrees && toUpright + FullTurn <= maxDegrees ? toUpright + FullTurn : toUpright;
        }

        public Quaternion Rotation(float share, bool isTurnedByClip) {
            if (isTurnedByClip)
                return Quaternion.identity;

            float turned = Mathf.Clamp01(share / UprightShare);
            float eased = Mathf.Lerp(turned, Mathf.SmoothStep(0f, 1f, turned), 0.5f);
            return Quaternion.AngleAxis(Mathf.Lerp(_startAngle, _endAngle, eased), _side)
                   * Quaternion.Slerp(_leftOver, Quaternion.identity, eased);
        }
    }
}
