using System.Collections.Generic;
using Features.DiveModule.Pooling;
using Mirror;
using UnityEngine;

namespace Features.DiveModule.Sync {
    // A rock's place on the clients. The field has hundreds of rocks and nearly all of them only turn slowly, so a rock
    // is not sent all the time: every peer carries its last known motion on by itself, and the server sends a new one
    // only when the real rock has left it (a rope, a hit, a blast). A client shows the rock at the network timeline,
    // like every other body, and slides over the small step between two motions. A late joiner gets the motion with
    // the spawn. A rock that stands still costs a client nothing until the next motion comes.
    public sealed class DiveRockSync : NetworkBehaviour, IDiveRockPart {
        [SerializeField] private Rigidbody _body;
        [Tooltip("How far the rock's surface may be from where the clients see it before a new motion is sent, metres.")]
        [SerializeField, Min(0.001f)] private float _tolerance = 0.03f;
        [Tooltip("The least time between two checks of one rock, seconds.")]
        [SerializeField, Min(0f)] private float _checkSeconds = 0.03f;
        [Tooltip("How fast a client slides over the step to a new motion, seconds.")]
        [SerializeField, Min(0.001f)] private float _smoothSeconds = 0.08f;
        [Tooltip("A step longer than this is a jump, not slid over, metres.")]
        [SerializeField, Min(0f)] private float _jumpDistance = 8f;

        // What is left of a step is not seen any more below this, metres and degrees.
        private const float STEP_LEFT = 0.001f;

        private readonly Queue<DiveRockMotion> _coming = new();
        private DiveRockMotion _motion;
        private Vector3 _positionStep;
        private Quaternion _rotationStep = Quaternion.identity;
        private float _nextCheckTime;

        public void ResetToNew() {
            _coming.Clear();
            _positionStep = Vector3.zero;
            _rotationStep = Quaternion.identity;
            enabled = true;
        }

        public override void OnStartServer() {
            _motion = ReadBody();
            // The rocks of one frame are not all checked in the same frame later on.
            _nextCheckTime = Time.time + Random.value * _checkSeconds;
        }

        public override void OnStartClient() {
            if (isServer == false)
                _body.isKinematic = true;
        }

        public override void OnSerialize(NetworkWriter writer, bool initialState) {
            if (initialState == false)
                return;

            writer.WriteDouble(_motion.Time);
            writer.WriteVector3(_motion.Position);
            writer.WriteQuaternion(_motion.Rotation);
            writer.WriteVector3(_motion.Velocity);
            writer.WriteVector3(_motion.Spin);
        }

        public override void OnDeserialize(NetworkReader reader, bool initialState) {
            if (initialState)
                _motion = new DiveRockMotion(reader.ReadDouble(), reader.ReadVector3(), reader.ReadQuaternion(),
                    reader.ReadVector3(), reader.ReadVector3());
        }

        private void LateUpdate() {
            if (isServer)
                ServerCheck();
            else if (isClient)
                Show(NetworkTime.time);
        }

        private void ServerCheck() {
            if (Time.time < _nextCheckTime)
                return;

            _nextCheckTime = Time.time + _checkSeconds;
            DiveRockMotion real = ReadBody();
            var realPose = new Pose(real.Position, real.Rotation);
            float radius = transform.localScale.x * 0.5f;
            if (DiveRockMotion.SurfaceError(_motion.At(real.Time), realPose, radius) <= _tolerance)
                return;

            ServerSend();
        }

        // Tells the clients where the rock is and how it moves now.
        [Server]
        public void ServerSend() {
            _motion = ReadBody();
            RpcMove(_motion.Time, _motion.Position, _motion.Rotation, _motion.Velocity, _motion.Spin);
        }

        // The body stands where the last physics step left it, a part of a step away from the frame's time.
        private DiveRockMotion ReadBody() =>
            new(NetworkTime.localTime - (Time.timeAsDouble - Time.fixedTimeAsDouble), _body.position, _body.rotation,
                _body.linearVelocity, _body.angularVelocity);

        [ClientRpc]
        private void RpcMove(double time, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 spin) {
            if (isServer)
                return;

            _coming.Enqueue(new DiveRockMotion(time, position, rotation, velocity, spin));
            enabled = true;
        }

        // A client that pushed the rock sees it fly off at once; the server's own motion comes a little later.
        public void ShowPushed(Vector3 velocity, Vector3 spin) {
            _coming.Clear();
            _positionStep = Vector3.zero;
            _rotationStep = Quaternion.identity;
            _motion = new DiveRockMotion(NetworkTime.time, transform.position, transform.rotation, velocity, spin);
            enabled = true;
        }

        private void Show(double time) {
            while (_coming.Count > 0 && _coming.Peek().Time <= time)
                TurnTo(_coming.Dequeue(), time);

            float left = Mathf.Exp(-Time.deltaTime / _smoothSeconds);
            _positionStep *= left;
            _rotationStep = Quaternion.Slerp(Quaternion.identity, _rotationStep, left);
            Pose pose = _motion.At(time);
            transform.SetPositionAndRotation(pose.position + _positionStep, _rotationStep * pose.rotation);
            enabled = _coming.Count > 0 || _motion.IsStill == false || time < _motion.Time || HasStepLeft();
        }

        private bool HasStepLeft() =>
            _positionStep.sqrMagnitude > STEP_LEFT * STEP_LEFT
            || Quaternion.Angle(_rotationStep, Quaternion.identity) > STEP_LEFT;

        // The rock is shown where it was; what is between there and the new motion fades away.
        private void TurnTo(in DiveRockMotion next, double time) {
            Pose from = _motion.At(time);
            Pose to = next.At(time);
            _motion = next;
            _positionStep += from.position - to.position;
            _rotationStep = _rotationStep * from.rotation * Quaternion.Inverse(to.rotation);
            if (_positionStep.magnitude <= _jumpDistance)
                return;

            _positionStep = Vector3.zero;
            _rotationStep = Quaternion.identity;
        }
    }
}
