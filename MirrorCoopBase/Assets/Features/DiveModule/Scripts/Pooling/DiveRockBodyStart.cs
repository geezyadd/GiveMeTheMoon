using UnityEngine;

namespace Features.DiveModule.Pooling {
    // What a rock's body was set to when it was made: the drift, a rope, a break and the network change it later.
    public readonly struct DiveRockBodyStart {
        private readonly bool _isKinematic;
        private readonly bool _useGravity;
        private readonly bool _detectCollisions;
        private readonly float _linearDamping;
        private readonly float _angularDamping;
        private readonly float _maxAngularVelocity;
        private readonly float _maxDepenetrationVelocity;
        private readonly RigidbodyInterpolation _interpolation;
        private readonly RigidbodyConstraints _constraints;

        public DiveRockBodyStart(Rigidbody body) {
            _isKinematic = body.isKinematic;
            _useGravity = body.useGravity;
            _detectCollisions = body.detectCollisions;
            _linearDamping = body.linearDamping;
            _angularDamping = body.angularDamping;
            _maxAngularVelocity = body.maxAngularVelocity;
            _maxDepenetrationVelocity = body.maxDepenetrationVelocity;
            _interpolation = body.interpolation;
            _constraints = body.constraints;
        }

        public void PutBack(Rigidbody body) {
            body.isKinematic = _isKinematic;
            body.useGravity = _useGravity;
            body.detectCollisions = _detectCollisions;
            body.linearDamping = _linearDamping;
            body.angularDamping = _angularDamping;
            body.maxAngularVelocity = _maxAngularVelocity;
            body.maxDepenetrationVelocity = _maxDepenetrationVelocity;
            body.interpolation = _interpolation;
            body.constraints = _constraints;
            if (_isKinematic)
                return;

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
