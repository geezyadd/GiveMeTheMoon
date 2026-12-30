using System;
using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Drift;
using Features.GrappleModule;
using Features.OxygenModule.Scripts;
using Features.PlayerAnimationModule;
using Features.RunLogModule.Contracts;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.BackpackFlightModule {
    // A press of the jump button in open space: the jetpack throws the player where the move keys point (with none,
    // where the player looks) for one burst of its fuel. The owner's peer moves its body at once, the server takes the
    // fuel and gives it back near the shop, every peer sees the jet and the body dive over that way. Not while the feet
    // stand on a rock, nor on the press that pushed the player off one, nor with no fuel for a burst.
    public sealed class PlayerBackpackFlight : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private CharacterDrift _drift;
        [SerializeField] private PlayerUpgrades _upgrades;
        [Tooltip("The jet on the player's back; it stands on the main bone (Hips) and lives in its space, so that it blows down along the body.")]
        [SerializeField] private ParticleSystem _jet;

        [SyncVar(hook = nameof(OnFuelSynced))] private float _fuel;
        [SyncVar(hook = nameof(OnJumpsSynced))] private int _jumps;
        [SyncVar(hook = nameof(OnNearShopSynced))] private bool _isNearShop;

        private BackpackFlightConfiguration _configuration;
        private AirZones _airZones;
        private CharacterInputBuffer _input;
        private ILocalViewDirectionSource _view;
        private BackpackHintModel _hint;
        private IRunLog _runLog;
        private PlayerGrappleInput _grappleInput;
        private PlayerAnimationDriver _animation;
        private bool _wasPressed;
        private Vector3 _direction;
        private float _burstLeft;
        private float _nextBurstTime;

        public event Action OnFuelChanged;

        // The fuel left and how much a full jetpack holds, in bursts; it holds none with no jetpack bought.
        public float Fuel => _fuel;
        public int Jumps => _jumps;
        // Inside the shop's bubble, where the fuel comes back.
        public bool IsNearShop => _isNearShop;

        private float BurstSpeed => _upgrades.ValueOf(_configuration.BurstUpgrade);

        [Inject]
        private void InjectDependencies(BackpackFlightConfiguration configuration, CharacterInputBuffer input,
            ILocalViewDirectionSource view, BackpackHintModel hint, IRunLog runLog, AirZones airZones) {
            _configuration = configuration;
            _input = input;
            _view = view;
            _hint = hint;
            _runLog = runLog;
            _airZones = airZones;
        }

        private void Awake() {
            _grappleInput = GetComponent<PlayerGrappleInput>();
            _animation = GetComponent<PlayerAnimationDriver>();
        }

        public override void OnStopClient() {
            if (isOwned)
                _hint?.Set(false, false);
        }

        private void Update() {
            if (_configuration == null)
                return;

            if (isServer)
                ServerStepFuel();

            if (isOwned == false)
                return;

            bool isFlying = _drift.IsDrifting && _movable.SurfaceStance.IsStanding == false
                && _movable.IsKnockedDown == false;
            bool canBurst = isFlying && BurstSpeed > 0f && JetpackFuel.HasJump(_fuel);
            _hint.Set(isFlying && _drift.Settings.MoveKeysPush, canBurst);
            bool isPressed = _input.JumpHeld;
            if (isPressed && _wasPressed == false && canBurst && _grappleInput.HasJumpPressLeftRock == false
                && Time.time >= _nextBurstTime)
                Burst();

            _wasPressed = isPressed;
        }

        private void FixedUpdate() {
            if (_burstLeft <= 0f)
                return;

            _burstLeft -= Time.fixedDeltaTime;
            if (_drift.IsDrifting == false || _drift.Body.IsKinematic)
                return;

            _drift.Body.AddAcceleration(BackpackBurst.Acceleration(_drift.Body.Velocity, _direction, BurstSpeed,
                BurstSpeed * _configuration.MostSpeedShare, _configuration.BurstSeconds, Time.fixedDeltaTime));
        }

        [Server]
        private void ServerStepFuel() {
            // A speed set by hand in the debug window with nothing bought flies like the first level.
            int jumps = BurstSpeed > 0f
                ? _configuration.Jumps(Mathf.Max(1, _upgrades.LevelOf(_configuration.BurstUpgrade)))
                : 0;
            if (_jumps != jumps)
                _jumps = jumps;

            bool isNearShop = _airZones.IsNearShop(transform.position);
            if (_isNearShop != isNearShop)
                _isNearShop = isNearShop;

            float fuel = JetpackFuel.Step(_fuel, jumps, isNearShop,
                _configuration.RefillSecondsPerJump, Time.deltaTime);
            if (_fuel != fuel)
                _fuel = fuel;
        }

        private void Burst() {
            Vector2 stick = _input.MoveStick;
            Vector3 keys = _view.Forward * stick.y + _view.Right * stick.x;
            _direction = keys.sqrMagnitude > 0.01f ? keys.normalized : _view.Forward;
            _burstLeft = _configuration.BurstSeconds;
            _nextBurstTime = Time.time + _configuration.BurstGapSeconds;
            Show(_direction);
            CmdBurst(_direction);
        }

        [Command]
        private void CmdBurst(Vector3 direction) {
            if (BurstSpeed <= 0f || JetpackFuel.HasJump(_fuel) == false)
                return;

            _fuel = JetpackFuel.Spend(_fuel);
            _runLog.Count("bursts", connectionToClient);
            RpcBurst(direction);
        }

        [ClientRpc(includeOwner = false)]
        private void RpcBurst(Vector3 direction) =>
            Show(direction);

        private void OnFuelSynced(float previous, float current) =>
            OnFuelChanged?.Invoke();

        private void OnJumpsSynced(int previous, int current) =>
            OnFuelChanged?.Invoke();

        private void OnNearShopSynced(bool previous, bool current) =>
            OnFuelChanged?.Invoke();

        private void Show(Vector3 direction) {
            _jet.Play(true);
            _animation.PlayDive(direction);
        }
    }
}
