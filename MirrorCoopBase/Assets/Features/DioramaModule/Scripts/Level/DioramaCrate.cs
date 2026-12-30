using System;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // The big thing the watching player carries over the level and drops: into the moat it makes a step for whoever runs
    // inside, and whoever stands on it is carried along. The server decides who holds it and where it is; every peer
    // moves its own copy in the physics steps, before the riders (execution order). A moving crate is solid only while
    // somebody is on it, so it pushes nobody around.
    [DefaultExecutionOrder(-200)]
    public sealed class DioramaCrate : DioramaLevelPiece {
        private const float SEND_SECONDS = 0.05f;
        private const float ABOVE_SPOT_METERS = 0.2f;

        [Tooltip("Stands on its origin.")]
        [SerializeField] private DioramaPlatform _platform;
        [Tooltip("What is seen of it: squashed by a landing.")]
        [SerializeField] private Transform _look;
        [SerializeField] private BoxCollider _collider;
        [Tooltip("Half the size of its footprint, metres.")]
        [SerializeField] private Vector2 _halfSize = new(1.1f, 1.35f);
        [SerializeField] private DioramaGround _ground;
        [SerializeField] private DioramaWater _water;
        [Tooltip("Shows where it would land.")]
        [SerializeField] private Transform _mark;
        [Header("Feel")]
        [SerializeField] private float _carryHeight = 3.8f;
        [SerializeField] private DioramaCrateCarry _carry = new();
        [SerializeField, Min(1f)] private float _gravity = 32f;
        [SerializeField, Min(0.5f)] private float _sinkSpeed = 7f;

        [SyncVar(hook = nameof(OnStateSynced))] private DioramaCrateState _state;

        private readonly DioramaBounce _bounce = new();
        private DioramaCrateFall _fall;
        private NetworkConnectionToClient _holder;
        private Vector2 _home;
        private Vector2 _ownSpot;
        // Where it is in the level's axes, by the last physics step.
        private Pose _pose;
        private bool _isRidden;
        private float _nextSendTime;
        private bool _isOwnCarry;
        // Dropped here, but the server has not said so yet.
        private bool _isOwnDrop;
        private bool _isResting = true;

        public bool IsCarried => _isOwnCarry || (_state.IsHeld && _isOwnDrop == false);
        // Where its middle is shown, in the world.
        public Vector3 Middle => _collider.transform.TransformPoint(_collider.center);

        private Vector2 Spot => _isOwnCarry || _isOwnDrop ? _ownSpot : _state.Spot;

        private void Awake() {
            _fall = new DioramaCrateFall(_gravity, _sinkSpeed);
            _pose = new Pose(_platform.transform.localPosition, Quaternion.identity);
            _home = new Vector2(_pose.position.x, _pose.position.z);
            _mark.gameObject.SetActive(false);
        }

        public override void OnStartServer() =>
            _state = new DioramaCrateState { Spot = _home };

        // Who joins sees it where it is, not falling there.
        public override void OnStartClient() {
            if (_state.IsHeld)
                return;

            _pose = new Pose(new Vector3(_state.Spot.x, _ground.RestHeight(_state.Spot), _state.Spot.y), Quaternion.identity);
            _platform.Place(transform.TransformPoint(_pose.position), transform.rotation);
            _isResting = true;
        }

        private void Update() {
            if (isServer && _state.IsHeld && IsHolderGone())
                ServerDrop();

            _look.localScale = _bounce.Step(Time.deltaTime);
            ShowMark();
            ShowFoam();
        }

        private void FixedUpdate() {
            _isRidden = _platform.IsRidden();
            if (IsCarried)
                StepCarried();
            else if (_isResting == false)
                StepFalling();

            _collider.enabled = _isResting || _isRidden;
            _platform.Move(transform.TransformPoint(_pose.position), transform.rotation * _pose.rotation);
        }

        public bool IsUnder(Ray ray) =>
            IsCarried == false && _isResting && _collider.Raycast(ray, out _, Mathf.Infinity);

        // On the peer whose mouse it is: the crate follows at once, the server hears of it on the way.
        public void Take(Ray ray) {
            _isOwnCarry = true;
            _isOwnDrop = false;
            CmdTake();
            Carry(ray);
        }

        public void Carry(Ray ray) {
            var plane = new Plane(transform.up, transform.TransformPoint(Vector3.up * _carryHeight));
            if (plane.Raycast(ray, out float distance)) {
                Vector3 local = transform.InverseTransformPoint(ray.GetPoint(distance));
                _ownSpot = _ground.Fit(new Vector2(local.x, local.z), _halfSize);
            }

            if (Time.unscaledTime < _nextSendTime)
                return;

            _nextSendTime = Time.unscaledTime + SEND_SECONDS;
            CmdCarry(_ownSpot);
        }

        public void Drop() {
            // First: on the host the command runs at once and its answer clears the flag.
            _isOwnCarry = false;
            _isOwnDrop = true;
            BeginFall();
            CmdDrop(_ownSpot);
        }

        [Server]
        public override void ServerReturnHome() {
            _holder = null;
            _state = new DioramaCrateState { Spot = _home };
        }

        [Command(requiresAuthority = false)]
        private void CmdTake(NetworkConnectionToClient sender = null) {
            if (_state.IsHeld) {
                TargetRefuse(sender);
                return;
            }

            _holder = sender;
            _state = new DioramaCrateState { Spot = _state.Spot, IsHeld = true };
        }

        [Command(requiresAuthority = false)]
        private void CmdCarry(Vector2 spot, NetworkConnectionToClient sender = null) {
            if (_state.IsHeld && sender == _holder)
                _state = new DioramaCrateState { Spot = _ground.Fit(spot, _halfSize), IsHeld = true };
        }

        [Command(requiresAuthority = false)]
        private void CmdDrop(Vector2 spot, NetworkConnectionToClient sender = null) {
            if (_state.IsHeld == false || sender != _holder)
                return;

            _state = new DioramaCrateState { Spot = _ground.Fit(spot, _halfSize), IsHeld = true };
            ServerDrop();
        }

        [TargetRpc]
        private void TargetRefuse(NetworkConnectionToClient target) {
            _isOwnCarry = false;
            _isOwnDrop = false;
            BeginFall();
        }

        private void ServerDrop() {
            _holder = null;
            _state = new DioramaCrateState { Spot = _state.Spot };
        }

        private bool IsHolderGone() =>
            _holder == null || _holder.identity == null || NetworkServer.connections.ContainsKey(_holder.connectionId) == false;

        // Runs on the host too: its own state is set by the server half.
        private void OnStateSynced(DioramaCrateState previous, DioramaCrateState current) {
            if (current.IsHeld == false)
                _isOwnDrop = false;

            bool isMoved = previous.Spot != current.Spot;
            if (current.IsHeld == false && (previous.IsHeld || isMoved) && _isOwnCarry == false && isClient)
                BeginFall();
        }

        private void BeginFall() {
            if (_isResting)
                _fall.Restart();
            _isResting = false;
        }

        private void StepCarried() {
            if (_isResting)
                _carry.Restart();

            _isResting = false;
            _fall.Restart();
            Vector2 spot = _ground.Pass(Spot, _halfSize, _pose.position.y);
            _pose = _carry.Step(_pose, new Vector3(spot.x, _carryHeight, spot.y), _isRidden, Time.fixedDeltaTime);
        }

        private void StepFalling() {
            Vector2 spot = Spot;
            float rest = _ground.RestHeight(spot);
            Vector3 place = _pose.position;
            // Let go of before it was over the bank it goes to: it finishes the way up first.
            if (place.y < rest) {
                StepCarried();
                return;
            }

            float maxSpeed = _isRidden ? _carry.RiddenMaxSpeed : Mathf.Infinity;
            float height = _fall.Step(place.y, rest, _water.Height, maxSpeed, Time.fixedDeltaTime);
            float share = 1f - Mathf.Exp(-14f * Time.fixedDeltaTime);
            var from = new Vector2(place.x, place.z);
            Vector2 flat = Vector2.Lerp(from, spot, share);
            if (_isRidden) {
                flat = Vector2.MoveTowards(from, spot, _carry.RiddenMaxSpeed * Time.fixedDeltaTime);
                // First over the spot, then down: slow as it is, it would sink through the bank's edge on the way.
                if (Vector2.Distance(flat, spot) > ABOVE_SPOT_METERS) {
                    height = place.y;
                    _fall.Restart();
                }
            }

            if (_ground.IsInMoat(spot) && place.y > _water.Height && height <= _water.Height)
                _water.ShowBigSplash(new Vector3(spot.x, _water.Height, spot.y));

            _pose = new Pose(new Vector3(flat.x, height, flat.y), Quaternion.Slerp(_pose.rotation, Quaternion.identity, share));
            if (height > rest || (flat - spot).sqrMagnitude > 0.0001f)
                return;

            _pose = new Pose(new Vector3(spot.x, rest, spot.y), Quaternion.identity);
            _isResting = true;
            // Not under a player's feet: only the look is squashed, the top they stand on is not.
            if (_isRidden == false)
                _bounce.Kick();
        }

        private void ShowFoam() {
            Vector3 place = _pose.position;
            var spot = new Vector2(place.x, place.z);
            if (_ground.IsInMoat(spot) && place.y < _water.Height)
                _water.ShowStanding(spot, _halfSize);
            else
                _water.HideStanding();
        }

        private void ShowMark() {
            bool isShown = IsCarried;
            if (_mark.gameObject.activeSelf != isShown)
                _mark.gameObject.SetActive(isShown);
            if (isShown == false)
                return;

            Vector2 spot = Spot;
            float ground = _ground.IsInMoat(spot) ? _water.Height : _ground.RestHeight(spot);
            _mark.localPosition = new Vector3(spot.x, ground + 0.06f, spot.y);
        }
    }
}
