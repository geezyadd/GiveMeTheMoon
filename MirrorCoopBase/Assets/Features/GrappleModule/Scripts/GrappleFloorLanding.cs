using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Landing;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // The rope of a player coming down on a floor. On every peer: a rope hooked to something that moves (a rock, another
    // player) or to a huge still rock or a flying top, where the feet are planted, carries the player there, so no floor on
    // its way is a landing (FloorLanding.IsBoundElsewhere). On the owner's
    // peer a rope hooked to still ground lets go as soon as the player comes down on the floor, or it would drag the
    // landed body along it; and while the player flies to a hook on a floor, the rope pulls to a standing height over it.
    public sealed class GrappleFloorLanding : MonoBehaviour {
        private const float FloorRayLift = 0.5f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;

        private GrappleConfiguration _configuration;
        private FloorLandingConfiguration _landingConfiguration;
        private GrappleAnchor _checkedAnchor;
        private bool _isOnFloor;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, FloorLandingConfiguration landingConfiguration) {
            _configuration = configuration;
            _landingConfiguration = landingConfiguration;
        }

        private void OnDisable() =>
            _movable.FloorLanding.IsBoundElsewhere = false;

        private void FixedUpdate() {
            bool isHooked = _grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) && _grapple.IsLetGo == false;
            bool isOnMoving = isHooked && target != null
                              && (target.TryGetComponent(out Rigidbody _) || target.TryGetComponent(out PlayerGrapple _));
            bool isBound = isOnMoving || (isHooked && _grapple.TryGetRock(out RockGround rock) && (target == null || rock.Top != null));
            _movable.FloorLanding.IsBoundElsewhere = isBound;
            if (isHooked && isBound == false && _grapple.isOwned && _movable.FloorLanding.IsActive)
                _grapple.LetGo();
        }

        // Where the rope pulls the player to: the hook, or above it while the player flies to a hook on a floor.
        public Vector3 PullPoint(Vector3 anchorPoint) =>
            _landingConfiguration != null && _movable.IsSupported == false && IsOnFloor(anchorPoint)
                ? anchorPoint + Vector3.up * (_landingConfiguration.StandHeight + _configuration.OriginHeight)
                : anchorPoint;

        // Looked up once a hook: whether it is on ground a body can stand on.
        private bool IsOnFloor(Vector3 anchorPoint) {
            GrappleAnchor anchor = _grapple.Anchor;
            if (anchor.Equals(_checkedAnchor))
                return _isOnFloor;

            _checkedAnchor = anchor;
            _isOnFloor = Physics.Raycast(anchorPoint + Vector3.up * FloorRayLift, Vector3.down, out RaycastHit hit,
                             FloorRayLift * 2f, _landingConfiguration.FloorMask, QueryTriggerInteraction.Ignore)
                         && hit.rigidbody == null
                         && Vector3.Angle(hit.normal, Vector3.up) <= _landingConfiguration.MaxSlopeDegrees;
            return _isOnFloor;
        }
    }
}
