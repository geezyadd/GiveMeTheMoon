using Features.CharacterMovableModule.Scripts;
using Features.DiveModule;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer, each physics step: a player standing on a floor whose rope is hooked to a far rock hops off
    // the floor and flies from there weightless, with no walk brake and no support (CharacterMovableBase.IsLaunched), so
    // the rope does not drag the body over the platform; the rope pulls from about the top of the hop. It lasts until the open space takes the body (the drift), the
    // rope lets go or the rock is near. The copies follow the owner's packets.
    // Off a rock the player stands on it is a smaller hop, off the surface (RockHopOff).
    public sealed class GrappleLaunch : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private GrappleVault _vault;

        private readonly GrappleHop _hop = new();
        private readonly RockHopOff _rockHop = new();

        private GrappleConfiguration _configuration;

        // Standing on a floor, not on a rock.
        public bool IsOnFloor => _movable.IsSupported && _movable.SurfaceStance.IsStanding == false;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration) =>
            _configuration = configuration;

        private void OnDisable() {
            if (_movable.SimulatesSelf)
                _movable.SetLaunched(false);
        }

        private void FixedUpdate() {
            if (_configuration == null || _grapple.isOwned == false || _vault.IsVaulting)
                return;

            _rockHop.Step(_grapple, _configuration, Time.fixedDeltaTime);
            if (CanFly() == false) {
                _movable.SetLaunched(false);
                return;
            }

            if (_movable.IsLaunched)
                Fly();
            else if (_movable.IsSupported)
                HopOff();
        }

        // What the player hops off with a rope hooked there now. Asked right before the hook.
        public GrappleHopKind HopFor(RockGround rock, Vector3 point) {
            _rockHop.Cancel();
            if (HopsTo(rock.IsThere, point))
                return GrappleHopKind.Floor;

            if (HopsOffRockTo(rock, point) == false || _grapple.TryGetPlant(out _, out Vector3 normal) == false)
                return GrappleHopKind.None;

            _rockHop.Ask(normal, _grapple.Anchor.PullTime);
            return GrappleHopKind.Rock;
        }

        // Not over the same rock, and not off a flying top: it would fly away from under the hop.
        private bool HopsOffRockTo(RockGround rock, Vector3 point) =>
            _configuration.RockHopOffHeight > 0f && rock.IsThere && _movable.IsDrifting && _grapple.IsStandingOnRock && IsFar(point)
            && _grapple.TryGetRock(out RockGround stoodOn) && stoodOn.Top == null && stoodOn.Equals(rock) == false;

        // A rope hooked there now would make the player hop off the floor it stands on.
        private bool HopsTo(bool isRock, Vector3 point) =>
            _movable.IsLaunched == false && _movable.IsSupported && IsFree() && isRock && IsFar(point);

        private bool CanFly() =>
            IsFree() && _grapple.TryGetAnchorPoint(out Vector3 point, out _) && IsOnRock() && IsFar(point);

        // Nothing else moves the body.
        private bool IsFree() =>
            _movable.IsDrifting == false && _movable.IsHeld == false && _movable.IsKnockedDown == false
            && _movable.SurfaceStance.IsStanding == false && _movable.DrivenBody.IsKinematic == false;

        private bool IsOnRock() =>
            _grapple.TryGetRock(out RockGround rock) && (rock.Still != null || rock.Top != null || rock.Rock.TryGetComponent(out DiveAsteroid _));

        private bool IsFar(Vector3 point) =>
            Vector3.Distance(point, _grapple.Origin) > _configuration.LaunchMinDistance;

        private void HopOff() {
            _movable.SetLaunched(true);
            _movable.DrivenBody.PauseSupport();
            _movable.ReportPull();
            float speed = _hop.Begin(_configuration.LaunchHopHeight, _configuration.LaunchHopBraking);
            float rising = Mathf.Max(_movable.DrivenBody.Velocity.y, 0f);
            _movable.DrivenBody.AddVelocityChange(Vector3.up * Mathf.Max(speed - rising, 0f));
        }

        private void Fly() {
            _movable.DrivenBody.PauseSupport();
            _movable.ReportPull();
            float taken = _hop.Step(_configuration.LaunchHopBraking, Time.fixedDeltaTime);
            _movable.DrivenBody.AddVelocityChange(Vector3.down * taken);
        }
    }
}
