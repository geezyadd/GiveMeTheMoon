using Features.DroneModule.Flight;
using Features.DroneModule.Look;
using Mirror;
using UnityEngine;

namespace Features.DroneModule {
    // A drone's body: the server flies it round what is in its way (its network transform carries it to every peer) and says
    // what it is busy with; every peer shows that: the laser on the rock it drills, how full of crystals it is.
    public sealed class DiveDrone : NetworkBehaviour {
        [Tooltip("The highest speed, m/s.")]
        [SerializeField, Min(0.1f)] private float _speed = 16f;
        [Tooltip("How fast the velocity turns to the wanted one, per second.")]
        [SerializeField, Min(0.1f)] private float _steering = 3f;
        [Tooltip("How fast it still goes round a corner of its way, m/s.")]
        [SerializeField, Min(0.1f)] private float _cornerSpeed = 6f;
        [Tooltip("How far it leans forward at the highest speed, degrees.")]
        [SerializeField, Range(0f, 60f)] private float _lean = 20f;
        [Tooltip("A drill drone's laser; none on a collector.")]
        [SerializeField] private DroneLaserHead _laser;
        [Tooltip("A collector's body; none on a drill drone.")]
        [SerializeField] private DroneCargoLook _cargo;

        [SyncVar] private bool _isWorking;
        [SyncVar] private Vector3 _workPoint;
        [SyncVar] private DroneCargoLevel _cargoLevel;

        private DroneObstacles _obstacles;
        private DroneFlightSettings _flight;
        private DroneRoute _route;
        private Vector3 _velocity;

        public Vector3 Position => transform.position;

        // Before the spawn.
        public void ServerSetFlight(DroneObstacles obstacles, DroneFlightSettings flight) {
            _obstacles = obstacles;
            _flight = flight;
            _route = new DroneRoute(obstacles, flight);
        }

        // Server: flies to the target round what is in the way and slows down near it.
        [Server]
        public DroneFlightState FlyTo(in DroneTarget target, float deltaTime) {
            DroneFlightState state = _route.Next(transform.position, target, deltaTime, out Vector3 aim, out bool isLast);
            Vector3 toAim = aim - transform.position;
            float distance = toAim.magnitude;
            Vector3 wanted = Vector3.zero;
            if (state == DroneFlightState.Flying && distance > 0.01f)
                wanted = toAim / distance * Mathf.Min(_speed, distance * 2f + (isLast ? 0.5f : _cornerSpeed));
            Steer(wanted, deltaTime);
            return state;
        }

        // Server: hangs about the point, slowly going round it.
        [Server]
        public void Hover(Vector3 point, float radius, float deltaTime) {
            float angle = (float)NetworkTime.time * 0.3f + netId;
            Vector3 spot = point + new Vector3(Mathf.Cos(angle), 0.3f * Mathf.Sin(angle * 1.7f), Mathf.Sin(angle)) * radius;
            FlyTo(new DroneTarget(spot, 0.5f), deltaTime);
        }

        [Server]
        public void ServerShowWork(bool isWorking, Vector3 point) {
            _isWorking = isWorking;
            _workPoint = point;
        }

        [Server]
        public void ServerShowCargo(DroneCargoLevel level) =>
            _cargoLevel = level;

        private void Steer(Vector3 wanted, float deltaTime) {
            _velocity = Vector3.Lerp(_velocity, wanted, 1f - Mathf.Exp(-_steering * deltaTime));
            Vector3 position = DroneMotion.GiveWay(_obstacles, transform.position, _flight.BodyRadius, deltaTime);
            transform.position = DroneMotion.Move(_obstacles, position, ref _velocity, _flight.BodyRadius, deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, WantedRotation(), 1f - Mathf.Exp(-6f * deltaTime));
        }

        // Upright, turned to where it flies and leaning into it; at work turned to the rock and leaning only as far as the
        // laser cannot look there by itself.
        private Quaternion WantedRotation() {
            Vector3 facing = _isWorking ? _workPoint - transform.position : _velocity;
            Vector3 flat = new(facing.x, 0f, facing.z);
            float yaw = flat.magnitude > 0.5f ? Quaternion.LookRotation(flat).eulerAngles.y : transform.eulerAngles.y;
            float pitch = _lean * Mathf.Clamp01(flat.magnitude / _speed);
            if (_isWorking) {
                float down = Mathf.Atan2(-facing.y, flat.magnitude) * Mathf.Rad2Deg;
                pitch = _laser != null ? down - Mathf.Clamp(down, 0f, _laser.MaxPitch) : 0f;
            }

            return Quaternion.Euler(pitch, yaw, 0f);
        }

        private void LateUpdate() {
            if (_laser != null)
                _laser.Show(_isWorking, _workPoint, Time.deltaTime);
            if (_cargo != null)
                _cargo.Show(_cargoLevel);
        }
    }
}
