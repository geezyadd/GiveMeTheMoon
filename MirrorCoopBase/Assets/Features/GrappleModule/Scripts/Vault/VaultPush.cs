using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;

namespace Features.GrappleModule {
    // Whether the local player, adrift with no rope, pushes with the move keys against a platform right in front of the body.
    public sealed class VaultPush {
        private const float BodyRadius = 0.6f;
        private const float MinStick = 0.3f;

        private readonly CharacterInputBuffer _input;
        private readonly ILocalViewDirectionSource _view;

        public VaultPush(CharacterInputBuffer input, ILocalViewDirectionSource view) {
            _input = input;
            _view = view;
        }

        public bool TryFindPlatform(Vector3 position, float reach, LayerMask mask, out OverboardArea platform) {
            platform = null;
            Vector2 stick = _input.IsBlocked ? Vector2.zero : _input.MoveStick;
            if (stick.magnitude < MinStick)
                return false;

            Vector3 push = (_view.Forward * stick.y + _view.Right * stick.x).normalized;
            if (Physics.SphereCast(position, BodyRadius, push, out RaycastHit hit, reach, mask,
                    QueryTriggerInteraction.Ignore) == false)
                return false;

            platform = hit.collider.GetComponentInParent<OverboardArea>();
            return platform != null;
        }
    }
}
