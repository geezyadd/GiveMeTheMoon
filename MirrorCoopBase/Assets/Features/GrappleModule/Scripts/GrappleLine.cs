using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // On every peer: a line from the player to where its rope is hooked; hidden while it is not.
    public sealed class GrappleLine : MonoBehaviour {
        private const int POINT_COUNT = 2;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private LineRenderer _line;

        private void Awake() {
            _line.useWorldSpace = true;
            _line.positionCount = POINT_COUNT;
            _line.enabled = false;
        }

        private void LateUpdate() {
            bool isShown = _grapple.TryGetAnchorPoint(out Vector3 anchorPoint, out NetworkIdentity _);
            _line.enabled = isShown;
            if (isShown == false)
                return;

            _line.SetPosition(0, _grapple.Origin);
            _line.SetPosition(1, anchorPoint);
        }
    }
}
