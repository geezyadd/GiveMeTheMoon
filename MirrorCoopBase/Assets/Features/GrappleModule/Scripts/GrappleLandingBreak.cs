using Features.CharacterMovableModule.Scripts.Body;
using Features.DiveModule;
using Features.NetworkModelModule.Scripts;
using Features.WeaponModule.Scripts.Core;
using Features.WeaponModule.Scripts.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // A weapon with a landing break speed (the impact drill) breaks the rock its holder lands on: flown in on the rope
    // with the feet planted there, at least that fast and with the trigger held (the drill boring) as it lands; a landing
    // without it is spent, so pressing the trigger afterwards only bores. The owner's peer, which simulates the body, sees the
    // landing (GrappleLandingImpact) and asks; the server checks the plant, the weapon, its trigger and that the body is there, and
    // breaks the rock, or opens the nearest vein of one that has them. The speed itself is the owner's word.
    public sealed class GrappleLandingBreak : NetworkBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private WeaponHolderSync _weaponHolder;

        private readonly GrappleLandingImpact _impact = new();

        private GrappleConfiguration _configuration;
        private IPlayerIdentityService _playerIdentityService;
        private double _hookTime;

        // How fast the holder must land for the held weapon to break the rock; 0 for a weapon that does not.
        private float BreakSpeed {
            get {
                IWeapon weapon = _weaponHolder.Weapon;
                return weapon != null ? weapon.Definition.LandingBreakSpeed : 0f;
            }
        }

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, IPlayerIdentityService playerIdentityService) {
            _configuration = configuration;
            _playerIdentityService = playerIdentityService;
        }

        private void FixedUpdate() {
            if (_configuration == null || isOwned == false)
                return;

            IMovableBody body = _grapple.Body;
            float breakSpeed = BreakSpeed;
            if (breakSpeed <= 0f || body == null
                || _grapple.TryGetPlant(out Vector3 point, out Vector3 normal) == false
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity rock) == false) {
                _impact.Reset();
                return;
            }

            // A new hook is a new flight.
            double hookTime = _grapple.Anchor.HookTime;
            if (hookTime.Equals(_hookTime) == false)
                _impact.Reset();
            _hookTime = hookTime;

            Vector3 toSpot = point + normal * _configuration.PlantStandHeight - body.Position;
            Vector3 rockVelocity = rock.TryGetComponent(out Rigidbody rockBody)
                ? rockBody.GetPointVelocity(point)
                : Vector3.zero;
            float closing = Vector3.Dot(body.Velocity - rockVelocity, toSpot.normalized);
            if (_impact.Step(toSpot.magnitude, closing, breakSpeed, _configuration.LandingTouchDistance,
                    _configuration.LandingNearDistance) && _weaponHolder.OwnerIsTriggerHeld)
                CmdBreak(rock.netId);
        }

        [Command]
        private void CmdBreak(uint rockNetId) {
            if (BreakSpeed <= 0f || _weaponHolder.IsTriggerHeld == false || _grapple.Anchor.TargetNetId != rockNetId
                || _grapple.TryGetPlant(out Vector3 point, out _) == false
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity rock) == false
                || Vector3.Distance(_grapple.Body.Position, point) > _configuration.LandingServerDistance
                || rock.TryGetComponent(out DiveAsteroidHealth health) == false)
                return;

            health.ServerBreakByLanding(point, _playerIdentityService.GetKey(connectionToClient), _weaponHolder.Weapon.Definition.Id);
        }
    }
}
