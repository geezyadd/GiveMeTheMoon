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
    // A press of the jump button in open space: the backpack throws the player where the move keys point (with none,
    // where the player looks) for some air of the tank. The owner's peer moves its body at once, the server takes the
    // air, every peer sees the jet and the body dive over that way. Not while the feet stand on a rock, nor on
    // the press that pushed the player off one, nor with less air than a burst burns.
    public sealed class PlayerBackpackFlight : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private CharacterDrift _drift;
        [SerializeField] private PlayerUpgrades _upgrades;
        [SerializeField] private PlayerOxygen _oxygen;
        [Tooltip("The jet on the player's back; it stands on the main bone (Hips) and lives in its space, so that it blows down along the body.")]
        [SerializeField] private ParticleSystem _jet;

        private BackpackFlightConfiguration _configuration;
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

        private float BurstSpeed => _upgrades.ValueOf(_configuration.BurstUpgrade);
        private float AirPerBurst => _configuration.AirPerBurst(Mathf.Max(1, _upgrades.LevelOf(_configuration.BurstUpgrade)));

        [Inject]
        private void InjectDependencies(BackpackFlightConfiguration configuration, CharacterInputBuffer input,
            ILocalViewDirectionSource view, BackpackHintModel hint, IRunLog runLog) {
            _configuration = configuration;
            _input = input;
            _view = view;
            _hint = hint;
            _runLog = runLog;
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
            if (isOwned == false || _configuration == null)
                return;

            bool isFlying = _drift.IsDrifting && _movable.SurfaceStance.IsStanding == false
                && _movable.IsKnockedDown == false;
            bool canBurst = isFlying && BurstSpeed > 0f;
            _hint.Set(isFlying && _drift.Settings.MoveKeysPush, canBurst);
            bool isPressed = _input.JumpHeld;
            if (isPressed && _wasPressed == false && canBurst && _grappleInput.HasJumpPressLeftRock == false
                && Time.time >= _nextBurstTime && HasAir())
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

        private bool HasAir() =>
            _oxygen.Tank != null && _oxygen.Tank.Oxygen > AirPerBurst;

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
            if (BurstSpeed <= 0f)
                return;

            _oxygen.ServerSpend(AirPerBurst);
            _runLog.Count("bursts", connectionToClient);
            _runLog.Count("burst_air_s", connectionToClient, AirPerBurst);
            RpcBurst(direction);
        }

        [ClientRpc(includeOwner = false)]
        private void RpcBurst(Vector3 direction) =>
            Show(direction);

        private void Show(Vector3 direction) {
            _jet.Play(true);
            _animation.PlayDive(direction);
        }
    }
}
