using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On every peer: a line from the player to where its rope is hooked; hidden while it is not. On the owner's peer
    // the rope the release button would let go of takes the aimed colour.
    public sealed class GrappleLine : MonoBehaviour {
        private const int POINT_COUNT = 2;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerGrappleInput _input;
        [SerializeField] private LineRenderer _line;

        private GrappleConfiguration _configuration;
        private MaterialPropertyBlock _aimedBlock;
        private bool _isShownAimed;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration) =>
            _configuration = configuration;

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
            ShowAimed(_input.IsReleaseAimed);
        }

        private void ShowAimed(bool isAimed) {
            if (isAimed == _isShownAimed)
                return;

            _isShownAimed = isAimed;
            if (isAimed == false) {
                _line.SetPropertyBlock(null);
                return;
            }

            _aimedBlock ??= new MaterialPropertyBlock();
            _aimedBlock.SetColor(BaseColorId, _configuration.AimedLineColor);
            _line.SetPropertyBlock(_aimedBlock);
        }
    }
}
