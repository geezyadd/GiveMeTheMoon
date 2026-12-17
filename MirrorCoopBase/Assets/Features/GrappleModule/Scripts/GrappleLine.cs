using Features.CameraModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On every peer: a line from the player to where its rope is hooked; hidden while it is not. It flies out to a new
    // hook, sags while slack and shakes as it bites or snaps taut (GrappleLineMotion, each peer on its own); on the
    // owner's peer a snap kicks the view and the rope the release button would let go of takes the aimed colour.
    public sealed class GrappleLine : MonoBehaviour {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerGrappleInput _input;
        [SerializeField] private LineRenderer _line;
        [Tooltip("The limb the rope is drawn from, inside the body (the chest). The rope's origin is the body's physics"
            + " step, which the frames between steps do not show; from it the line's end shook against the body.")]
        [SerializeField] private Transform _drawnBody;

        private GrappleConfiguration _configuration;
        private GrappleRope _rope;
        private ICameraKickService _cameraKick;
        private GrappleLineMotion _motion;
        private uint _shownTarget;
        private double _shownHookTime = double.NaN;
        private MaterialPropertyBlock _aimedBlock;
        private bool _isShownAimed;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, GrappleRope rope,
            [InjectOptional] ICameraKickService cameraKick) {
            _configuration = configuration;
            _rope = rope;
            _cameraKick = cameraKick;
            _motion = new GrappleLineMotion(configuration);
        }

        private void Awake() {
            _line.useWorldSpace = true;
            _line.enabled = false;
        }

        private void LateUpdate() {
            bool isShown = _grapple.TryGetAnchorPoint(out Vector3 anchorPoint, out NetworkIdentity _);
            _line.enabled = isShown;
            if (isShown == false) {
                _shownHookTime = double.NaN;
                return;
            }

            if (_motion == null)
                return;

            GrappleAnchor anchor = _grapple.Anchor;
            if (anchor.TargetNetId != _shownTarget || anchor.HookTime.Equals(_shownHookTime) == false) {
                _shownTarget = anchor.TargetNetId;
                _shownHookTime = anchor.HookTime;
                _motion.Hook(Time.time);
            }

            float gap = Vector3.Distance(_grapple.Origin, anchorPoint);
            float length = _rope.LengthAfter(anchor.Length, NetworkTime.time - anchor.HookTime);
            bool isSnap = _motion.Advance(Time.time, GrappleLineShape.Sag(gap, length - gap), gap, anchor.IsPlanted);
            if (isSnap)
                KickView();

            Draw(DrawnOrigin(), anchorPoint);
            ShowAimed(_input.IsReleaseAimed);
        }

        private void Draw(Vector3 origin, Vector3 anchorPoint) {
            int count = _configuration.LinePoints;
            if (_line.positionCount != count)
                _line.positionCount = count;

            Vector3 end = Vector3.Lerp(origin, anchorPoint, _motion.Reach);
            Vector3 along = anchorPoint - origin;
            Vector3 sagDirection = GrappleLineShape.SagDirection(along, _motion.SwayDegrees);
            Vector3 waveDirection = along.sqrMagnitude > 0.000001f
                ? Vector3.Cross(along.normalized, sagDirection)
                : Vector3.up;
            for (int i = 0; i < count; i++) {
                float share = (float)i / (count - 1);
                _line.SetPosition(i, GrappleLineShape.Point(origin, end, share, sagDirection, _motion.Sag, waveDirection,
                    _motion.Wave, _configuration.LineWaveBends, _motion.WavePhase));
            }
        }

        private void KickView() {
            if (_cameraKick == null || _grapple.isOwned == false || _configuration.LineSnapKickDegrees <= 0f)
                return;

            _cameraKick.AddKick(new Vector3(-_configuration.LineSnapKickDegrees, 0f, 0f),
                _configuration.LineSnapKickSeconds);
        }

        private Vector3 DrawnOrigin() =>
            _drawnBody != null ? _drawnBody.position : _grapple.Origin;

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
