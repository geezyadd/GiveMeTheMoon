using Features.ExplosionModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // A player's plane once they have pressed the leave key: nobody steers it any more. The server flies it on as a physical
    // body until it flies into something big or its time is up, and blows it up. The other peers fly their own planes the same
    // way without collisions; after a bump they follow the server's.
    public sealed class EmptyPlane : NetworkBehaviour {
        // A peer that never hears of the explosion takes its plane away this long after it was due.
        private const float LostSeconds = 2f;
        private const float BurstRemainsSeconds = 3f;

        private PlaneConfiguration _configuration;
        private IExplosionService _explosions;
        private PlaneCopyMotion _copy;
        private byte _ride;
        private float _burstAt;
        private float _nextPoseTime;
        private bool _isBumped;

        // Null once it has blown up.
        public PlaneVehicle Vehicle { get; private set; }

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, IExplosionService explosions) {
            _configuration = configuration;
            _explosions = explosions;
        }

        private void OnDestroy() {
            if (Vehicle != null)
                Destroy(Vehicle.gameObject);
        }

        // Every peer, as the pilot begins to climb out.
        public void Take(PlaneVehicle vehicle, Vector3 velocity, byte ride) {
            if (Vehicle != null)
                Burst(Vehicle.FlyAwayVelocity);

            float seconds = _configuration.Boarding.FlyAwaySeconds;
            Vehicle = vehicle;
            _ride = ride;
            _copy = null;
            _isBumped = false;
            _burstAt = Time.time + seconds;
            if (isServer) {
                vehicle.FlyOnPhysical(velocity, _configuration.Damage);
                return;
            }

            vehicle.FlyOn(velocity, _configuration.Damage);
            Destroy(vehicle.gameObject, seconds + LostSeconds);
        }

        // It hit something and flies on: from now on the other peers need its poses.
        [Server]
        public void ServerBumped() =>
            _isBumped = true;

        [Server]
        public void ServerBurst(Vector3 point) {
            if (Vehicle == null)
                return;

            _explosions.ServerExplode(point, _configuration.Damage.CrashExplosion);
            Vector3 velocity = Vehicle.Velocity;
            RpcBurst(_ride, Vehicle.BodyPosition, Vehicle.BodyRotation, velocity);
            Burst(velocity);
        }

        private void Update() {
            if (Vehicle == null)
                return;

            Vehicle.Pops.Step(_burstAt - Time.time);
            if (isServer && Time.time >= _burstAt)
                ServerBurst(Vehicle.transform.position);
            else if (isServer == false && _copy != null)
                Vehicle.Place(_copy.Step(new Pose(Vehicle.transform.position, Vehicle.transform.rotation), NetworkTime.time, Time.deltaTime),
                    _copy.Velocity);
        }

        private void FixedUpdate() {
            if (isServer == false || Vehicle == null)
                return;

            Vehicle.StepPhysical(Time.fixedDeltaTime);
            if (_isBumped && Time.time >= _nextPoseTime) {
                _nextPoseTime = Time.time + _configuration.PoseInterval;
                RpcReceivePose(_ride, new PlanePose {
                    Time = NetworkTime.time, Position = Vehicle.BodyPosition, Rotation = Vehicle.BodyRotation, Velocity = Vehicle.Velocity
                });
            }
        }

        [ClientRpc(channel = Channels.Unreliable)]
        private void RpcReceivePose(byte ride, PlanePose pose) {
            if (isServer || Vehicle == null || ride != _ride)
                return;

            if (_copy == null) {
                _copy = new PlaneCopyMotion(_configuration.CopyCatchUpPerSecond, _configuration.CopySnapDistance);
                Vehicle.FollowPoses();
            }

            _copy.Receive(pose);
        }

        [ClientRpc]
        private void RpcBurst(byte ride, Vector3 position, Quaternion rotation, Vector3 velocity) {
            if (isServer || Vehicle == null || ride != _ride)
                return;

            Vehicle.Place(new Pose(position, rotation), Vector3.zero);
            Burst(velocity);
        }

        private void Burst(Vector3 velocity) {
            Vehicle.Burst(velocity, _configuration, BurstRemainsSeconds);
            Vehicle = null;
        }
    }
}
