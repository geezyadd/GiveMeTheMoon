using Features.DiveModule.Sync;
using UnityEngine;

namespace Features.DiveModule.Rest {
    // Puts one rock to rest on the server and wakes it: a resting rock stands still, its body sleeps in the physics and
    // none of its scripts runs. The body stays an ordinary loose one, so whatever pushes it (a rope, a blast, another
    // rock) wakes it in the physics by itself; DiveRockRestSystem sees that and wakes the rest of the rock.
    public sealed class DiveRockRest : MonoBehaviour {
        [SerializeField] private Rigidbody _body;
        [SerializeField] private DiveAsteroid _asteroid;
        [SerializeField] private DiveRockSync _sync;

        private RigidbodyInterpolation _interpolation;
        private RigidbodyConstraints _constraints;

        public bool IsResting { get; private set; }
        // Held in its place whatever is near or pushes it (the debug window's switch).
        public bool IsFrozen { get; private set; }

        public void ServerCheck(bool isNear, float stillSpeed) {
            if (IsFrozen)
                return;

            if (IsResting) {
                if (isNear || _body.IsSleeping() == false)
                    Wake();
                return;
            }

            // A rock in someone's hold, on its way to its place or falling is not at rest, however far off.
            if (isNear || _asteroid.IsSpinHeld || _body.isKinematic || _body.useGravity
                || _body.linearVelocity.sqrMagnitude > stillSpeed * stillSpeed)
                return;

            Rest();
        }

        public void ServerSetFrozen(bool isFrozen) {
            if (IsFrozen == isFrozen)
                return;

            IsFrozen = isFrozen;
            if (isFrozen) {
                _interpolation = _body.interpolation;
                _constraints = _body.constraints;
                _body.interpolation = RigidbodyInterpolation.None;
                _body.constraints = RigidbodyConstraints.FreezeAll;
                Rest();
                return;
            }

            _body.interpolation = _interpolation;
            _body.constraints = _constraints;
            Wake();
        }

        private void Rest() {
            IsResting = true;
            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
            _body.Sleep();
            _asteroid.enabled = false;
            _sync.ServerSend();
            _sync.enabled = false;
        }

        private void Wake() {
            IsResting = false;
            _body.WakeUp();
            _asteroid.enabled = true;
            _sync.enabled = true;
        }
    }
}
