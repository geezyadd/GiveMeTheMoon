using System;
using Features.DiveModule;
using Features.GrappleModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The plane itself, one on every peer (nothing of it is a network object). The pilot's peer flies it as a physical
    // body, so it bumps into rocks; every other peer places it where the pilot's poses say.
    public sealed class PlaneVehicle : MonoBehaviour {
        [SerializeField] private Rigidbody _body;
        [SerializeField] private PlaneArms _arms;
        private PlanePassedRocks _passed;
        [SerializeField] private RopeHandle _ropeHandle;
        [SerializeField] private PlaneWings _wings;
        [SerializeField] private PlanePops _pops;
        [SerializeField] private PlaneFlightLook _look;
        [SerializeField] private PlaneEngineSound _engineSound;
        [Tooltip("The pieces of its fuselage, once it has blown up.")]
        [SerializeField] private PlaneWreck _wreck;
        [Tooltip("The glass over its cabin. Empty = the cabin is always open.")]
        [SerializeField] private PlaneCanopy _canopy;
        [Tooltip("Where the pilot's hips are.")]
        [SerializeField] private Transform _seat;
        [Tooltip("On its back at the edge of the cabin: the feet stand here before the player hops in.")]
        [SerializeField] private Transform _standPoint;
        [Tooltip("What the pilot's camera turns around. It moves with the plane but does not turn with it.")]
        [SerializeField] private Transform _viewAnchor;
        [Tooltip("All that is seen of the plane, and the seat: as it takes off these go on smoothly while the body gets going.")]
        [SerializeField] private Transform[] _seenParts;
        [Tooltip("The propellers of all levels of detail; they spin around the plane's forward axis.")]
        [SerializeField] private Transform[] _propellers;
        [SerializeField] private float _propellerDegreesPerSecond = 1400f;
        [Tooltip("The body's limit, radians a second: a barrel roll together with a turn must fit in it.")]
        [SerializeField] private float _maxAngularSpeed = 20f;

        private PlaneFlight _flight;
        private PlaneDissolveSettings _dissolveSettings;
        private LayerMask _solid;
        private PlaneTakeOffEase _takeOff;
        private PlaneDissolve _appearing;
        private RigidbodyInterpolation _interpolation;
        private Vector3 _flyAwayVelocity;
        private int _flyAwayFrame;
        private PlaneViewHold _view = new();
        private PlaneSpiral _spiral;
        // Of an armoured plane, once it has touched something.
        private PlaneSlide _slide;
        // The same corkscrew once its pilot has left: every peer turns the empty plane by itself.
        private PlaneSpiral _emptySpiral;
        private bool _isEmpty;
        // On the server the physics moves the empty plane.
        private bool _isPhysicalEmpty;
        private bool _isPlaced;
        // The velocity it had going into the physics step: a hit has already changed the body's.
        private Vector3 _drivenVelocity;
        private Vector3 _lastVelocity;
        private float _lastBank;

        // The peer that flies it as a physical body: the pilot's, and the server once the pilot has left.
        public event Action<PlaneContact> Touched;

        public PlaneWings Wings => _wings;
        public PlanePops Pops => _pops;
        public PlaneFlightLook Look => _look;
        public PlaneEngineSound EngineSound => _engineSound;
        public PlaneWreck Wreck => _wreck;
        // Null for a plane with an open cabin.
        public PlaneCanopy Canopy => _canopy;
        public Rigidbody Body => _body;
        // The pilot's peer: a wing is gone and the plane flies by itself.
        public bool IsSpiralling => _spiral != null;
        // Every peer: its pilot is leaving it or has left, and it spins on.
        public bool IsSpirallingAway => _emptySpiral != null;
        public Vector3 FlyAwayVelocity => _isPhysicalEmpty ? _body.linearVelocity : _flyAwayVelocity;

        public PlaneArms Arms => _arms;
        // The other players' ropes hold the plane here.
        public RopeHandle RopeHandle => _ropeHandle;
        // The pilot's peer: how far it leans into its turn, degrees, plus to the left.
        public float Bank => Mathf.Lerp(_lastBank, _flight.Bank, StepShare);
        public Transform Seat => _seat;
        public Transform StandPoint => _standPoint;
        public Transform ViewAnchor => _viewAnchor;
        public Vector3 Velocity => _body.linearVelocity;
        // The pilot's peer: the velocity of the plane as it is drawn, between the last two physics steps. What the camera goes
        // by has to take it: the body's own one goes in jumps, a step at a time.
        public Vector3 ShownVelocity => Vector3.Lerp(_lastVelocity, _body.linearVelocity, StepShare);
        private static float StepShare => Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        public Vector3 BodyPosition => _body.position;
        public Quaternion BodyRotation => _body.rotation;
        // What it was last given to fly at, before anything it touched slowed it.
        public Vector3 DrivenVelocity => _drivenVelocity;

        private void Awake() =>
            _interpolation = _body.interpolation;

        private void Update() {
            if (_appearing != null) {
                _appearing.Step(Time.deltaTime);
                if (_appearing.IsOver)
                    _appearing = null;
            }

            foreach (Transform propeller in _propellers)
                propeller.Rotate(transform.forward, _propellerDegreesPerSecond * Time.deltaTime, Space.World);

            // In the frame it is let go it is already where it belongs.
            if (_isPhysicalEmpty || _isPlaced || Time.frameCount == _flyAwayFrame)
                return;

            if (_emptySpiral != null) {
                Quaternion before = transform.rotation;
                transform.rotation = _emptySpiral.Step(before, Time.deltaTime);
                _flyAwayVelocity = transform.rotation * Quaternion.Inverse(before) * _flyAwayVelocity;
            }

            transform.position += _flyAwayVelocity * Time.deltaTime;
        }

        private void OnCollisionEnter(Collision collision) =>
            Report(collision, true);

        private void OnCollisionStay(Collision collision) =>
            Report(collision, false);

        private void Report(Collision collision, bool isNew) {
            if (_body.isKinematic || collision.contactCount == 0)
                return;

            ContactPoint contact = collision.GetContact(0);
            Touched?.Invoke(new PlaneContact(isNew, contact.thisCollider, contact.otherCollider, contact.point,
                contact.normal, _drivenVelocity));
        }

        // Every peer, as it is called. A peer that sees the ride late begins later in it.
        public void Appear(PlaneDissolveSettings settings, LayerMask solid, float passed) {
            _dissolveSettings = settings;
            _solid = solid;
            _wings.Prepare(settings, solid);
            if (passed < settings.AppearSeconds)
                _appearing = new PlaneDissolve(transform, settings, true, passed);
        }

        public void HoldViewLevel(float yaw) =>
            _view.HoldLevel(yaw);

        public void TurnViewWithPlane(Quaternion onPlane, float seconds) =>
            _view.TurnWith(transform.rotation, onPlane, seconds);

        // Every peer, on its way to the player: placed by Place, it goes through things and pushes nothing.
        public void BeginApproach() {
            _body.interpolation = RigidbodyInterpolation.None;
            _body.isKinematic = true;
            _body.detectCollisions = false;
        }

        // The pilot's peer.
        public void BeginFlight(PlaneFlightSettings settings) {
            _flight = new PlaneFlight(settings);
            _ropeHandle.ReportPlaced(Vector3.zero);
            _body.position = transform.position;
            _body.rotation = transform.rotation;
            _body.interpolation = _interpolation;
            _body.detectCollisions = true;
            _body.isKinematic = false;
            _body.maxAngularVelocity = _maxAngularSpeed;
            _body.linearVelocity = transform.forward * settings.Speed;
            _lastVelocity = _body.linearVelocity;
            _look.ShowAir(true);
            _takeOff = new PlaneTakeOffEase(transform, _seenParts, _body.linearVelocity);
        }

        // Every other peer.
        public void BeginCopy() =>
            _body.detectCollisions = true;

        // The pilot is on the way out and nobody steers it. Every peer but the server: it goes on by itself, straight or in its
        // corkscrew without a wing, through everything.
        public void FlyOn(Vector3 velocity, PlaneDamageSettings damage) {
            BeginEmpty(damage);
            // Without the interpolation it would jump from where it is drawn to where its body is.
            transform.GetPositionAndRotation(out Vector3 position, out Quaternion rotation);
            BeginApproach();
            transform.SetPositionAndRotation(position, rotation);
            // The plane has turned since the last frame and took the view along; nobody levels it after this.
            LevelView();
            _flyAwayVelocity = velocity;
            _flyAwayFrame = Time.frameCount;
        }

        // The same on the server: a weightless physical body that reports what it hits. The pilot's own plane already is one.
        public void FlyOnPhysical(Vector3 velocity, PlaneDamageSettings damage) {
            BeginEmpty(damage);
            _isPhysicalEmpty = true;
            if (_body.isKinematic) {
                _body.position = transform.position;
                _body.rotation = transform.rotation;
                _body.interpolation = _interpolation;
                _body.detectCollisions = true;
                _body.isKinematic = false;
                _body.maxAngularVelocity = _maxAngularSpeed;
                _body.linearVelocity = velocity;
            }

            _drivenVelocity = _body.linearVelocity;
            _body.angularVelocity = Vector3.zero;
        }

        // A physics step of it: without a wing it still winds on, otherwise it is left to the physics.
        public void StepPhysical(float deltaTime) {
            _drivenVelocity = _body.linearVelocity;
            if (_emptySpiral == null)
                return;

            Quaternion next = _emptySpiral.Step(_body.rotation, deltaTime);
            _drivenVelocity = next * Quaternion.Inverse(_body.rotation) * _drivenVelocity;
            TurnBody(next, deltaTime);
            _body.linearVelocity = _drivenVelocity;
        }

        // From now on Place moves it.
        public void FollowPoses() {
            _flyAwayVelocity = Vector3.zero;
            _isPlaced = true;
        }

        // Every peer: the wings and the pieces of the fuselage fly on at this velocity with the fire among them.
        public void ShowBurst(Vector3 velocity, PlaneConfiguration configuration) {
            PlaneBurstSettings burst = configuration.Burst;
            _wings.Burst(velocity, configuration.Damage, burst);
            PlaneWreck wreck = Instantiate(_wreck, transform.position, transform.rotation);
            wreck.transform.localScale = transform.localScale;
            wreck.Scatter(velocity, burst, configuration.Damage, _dissolveSettings, _solid);
            Instantiate(burst.Blast, transform.position, transform.rotation).Go(velocity, burst, _solid);
        }

        // Blown up at this velocity: the plane itself is not there any more. What is left of it holds the view a little longer.
        public void Burst(Vector3 velocity, PlaneConfiguration configuration, float remainsSeconds) {
            ShowBurst(velocity, configuration);
            _engineSound.End();
            _emptySpiral = null;
            _isPhysicalEmpty = false;
            _flyAwayVelocity = Vector3.zero;
            BeginApproach();
            foreach (Renderer part in GetComponentsInChildren<Renderer>())
                part.enabled = false;
            foreach (Collider own in _arms.Colliders)
                own.enabled = false;

            Destroy(gameObject, remainsSeconds);
        }

        private void BeginEmpty(PlaneDamageSettings damage) {
            _isEmpty = true;
            _look.ShowAir(false);
            _look.BoostShare = 0f;
            if (_wings.Lost != PlaneWingSides.None)
                _emptySpiral = _spiral ?? new PlaneSpiral(damage, _wings.Lost, PlaneSpiral.RatesOf(damage, _wings.Lost));
        }

        // A physics step on the pilot's peer.
        public void Fly(Quaternion view, float rollSide, bool isBoosting, float deltaTime) {
            _lastVelocity = _body.linearVelocity;
            _lastBank = _flight.Bank;
            _flight.Boost(isBoosting && _spiral == null, deltaTime);
            if (_slide is { IsOn: true })
                StepSlide(view, deltaTime);
            else
                StepCourse(view, rollSide, deltaTime);

            _body.linearVelocity = _drivenVelocity;
        }

        private void StepCourse(Quaternion view, float rollSide, float deltaTime) {
            Quaternion next = _spiral?.Step(_body.rotation, deltaTime) ?? _flight.Turn(_body.rotation, view, rollSide, deltaTime);
            TurnBody(next, deltaTime);
            _drivenVelocity = _flight.Drive(_body.linearVelocity, next * Vector3.forward, deltaTime);
        }

        // It already goes along the surface while the nose still swings there.
        private void StepSlide(Quaternion view, float deltaTime) {
            _slide.Step(view * Vector3.forward, deltaTime);
            TurnBody(_flight.Swing(_body.rotation, _slide.Direction, view * Vector3.up, _slide.NoseDegreesPerSecond, deltaTime), deltaTime);
            _drivenVelocity = _flight.Drive(_body.linearVelocity, _slide.Direction, deltaTime);
        }

        private void TurnBody(Quaternion next, float deltaTime) {
            (next * Quaternion.Inverse(_body.rotation)).ToAngleAxis(out float degrees, out Vector3 axis);
            if (degrees > 180f)
                degrees -= 360f;

            bool isTurning = Mathf.Abs(degrees) > 0.0001f;
            _body.angularVelocity = isTurning ? axis * (degrees * Mathf.Deg2Rad / deltaTime) : Vector3.zero;
        }

        // The peer that flies it: it flies on through this rock as if it had not been there.
        public void GoThrough(DiveAsteroidHealth rock) {
            Collider[] colliders = rock.GetComponentsInChildren<Collider>();
            _passed ??= new PlanePassedRocks(this);
            _passed.Add(rock, colliders);
            GoThrough(colliders);
        }

        private void FixedUpdate() =>
            _passed?.DropGone();

        // The same for colliders the caller makes solid again itself.
        public void GoThrough(Collider[] others) {
            SetTouches(others, false);
            _body.linearVelocity = _drivenVelocity;
        }

        public void SetTouches(Collider[] others, bool isTouching) {
            foreach (Collider own in _arms.Colliders)
                foreach (Collider other in others)
                    if (own != null && other != null)
                        Physics.IgnoreCollision(own, other, isTouching == false);
        }

        // The peer that flies it: for a while it goes along the surface it touched.
        public void Slide(Vector3 normal, PlaneSlideSettings settings) {
            _slide ??= new PlaneSlide(settings);
            _drivenVelocity = _slide.Touch(_drivenVelocity, _body.rotation * Vector3.up, normal);
            _body.linearVelocity = _drivenVelocity;
        }

        // The peer that flies it: the wing is caught, the plane goes on; the wing comes off once the server says so.
        public void GoOnWithout(Collider wing) {
            wing.enabled = false;
            _body.linearVelocity = _drivenVelocity;
        }

        // Every peer. The first lost wing sets the way it spins.
        public void LoseWings(PlaneWingSides lost, Vector3 velocity, PlaneDamageSettings settings) {
            _wings.Lose(lost, velocity, settings);
            if (_isEmpty) {
                _emptySpiral ??= new PlaneSpiral(settings, lost, Vector3.zero);
                return;
            }

            if (_flight != null && _spiral == null)
                _spiral = new PlaneSpiral(settings, lost, Quaternion.Inverse(_body.rotation) * _body.angularVelocity * Mathf.Rad2Deg);
        }

        // Every frame on its way to the player, and in flight on every peer but the pilot's.
        public void Place(Pose pose, Vector3 velocity) {
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            _ropeHandle.ReportPlaced(velocity);
        }

        public void Shift(Vector3 delta) {
            _takeOff?.Shift(delta);
            _body.position += delta;
            transform.position += delta;
        }

        // Every frame, after the plane has moved.
        public void LevelView() {
            _takeOff?.Step(Time.deltaTime);
            Vector3 ahead = _takeOff?.Offset ?? Vector3.zero;
            if (_takeOff != null && _takeOff.IsOver)
                _takeOff = null;

            _viewAnchor.SetPositionAndRotation(transform.position + ahead, _view.Step(transform.rotation, Time.deltaTime));
        }
    }
}
