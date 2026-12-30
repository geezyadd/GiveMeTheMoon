using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.DioramaModule.Level;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Features.DioramaModule.Cube {
    // The mouse of the player who looks at the cube: the side nearest to the pointer is picked, a click sends the raft
    // there or, where the raft is, rolls the cube.
    public sealed class DioramaCubeHand : DioramaWatchHand {
        [SerializeField] private DioramaCube _cube;
        [Tooltip("Shown only to who looks: the arrows and the marks over the runners.")]
        [SerializeField] private GameObject _signs;
        [Tooltip("One for each side, in the sides' order: the raft would come here.")]
        [SerializeField] private Transform[] _callArrows;
        [Tooltip("At the raft's side, pointing over the cube: it would roll.")]
        [SerializeField] private Transform _rollArrow;
        [SerializeField, Min(1f)] private float _pickedScale = 1.5f;
        [SerializeField, Range(0f, 1f)] private float _refusedScale = 0.45f;
        [SerializeField, Min(0.01f)] private float _scaleSeconds = 0.08f;

        private IGameCameraService _cameras;
        private IInputService _input;
        private CursorModel _cursor;
        private bool _isOn;
        private DioramaCubeSide _picked;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras, IInputService input, CursorModel cursor) {
            _cameras = cameras;
            _input = input;
            _cursor = cursor;
        }

        private void Awake() =>
            _signs.SetActive(false);

        private void Update() {
            if (_isOn == false)
                return;

            _picked = FindNearest(Mouse.current.position.ReadValue());
            for (int i = 0; i < _callArrows.Length; i++) {
                var side = (DioramaCubeSide)i;
                bool isShown = _cube.IsMoving == false && side != _cube.RaftSide;
                Scale(_callArrows[i], isShown ? GetScale(side, _cube.CanCall) : 0f);
            }

            Vector3 spot = _cube.GetSpot(_cube.RaftSide);
            Vector3 inward = Vector3.ProjectOnPlane(_cube.transform.position - spot, Vector3.up);
            _rollArrow.SetPositionAndRotation(new Vector3(spot.x, _rollArrow.position.y, spot.z), Quaternion.LookRotation(inward));
            Scale(_rollArrow, _cube.IsMoving ? 0f : GetScale(_cube.RaftSide, _cube.CanRoll));
        }

        private void OnDisable() =>
            End();

        public override void Begin() {
            _isOn = true;
            _signs.SetActive(true);
            _cursor.RequestFreeCursor();
            _input.Fire.Started += Choose;
        }

        public override void End() {
            if (_isOn == false)
                return;

            _isOn = false;
            _signs.SetActive(false);
            _cursor.ReleaseFreeCursor();
            _input.Fire.Started -= Choose;
        }

        private void Choose() =>
            _cube.Choose(FindNearest(Mouse.current.position.ReadValue()));

        private float GetScale(DioramaCubeSide side, bool canChoose) {
            if (canChoose == false)
                return _refusedScale;

            return side == _picked ? _pickedScale : 1f;
        }

        private void Scale(Transform sign, float scale) {
            float share = 1f - Mathf.Exp(-Time.deltaTime / _scaleSeconds);
            sign.localScale = Vector3.Lerp(sign.localScale, Vector3.one * scale, share);
        }

        private DioramaCubeSide FindNearest(Vector2 pointer) {
            var nearest = DioramaCubeSide.East;
            float least = float.PositiveInfinity;
            for (int i = 0; i < DioramaCubeSides.COUNT; i++) {
                var side = (DioramaCubeSide)i;
                Vector2 spot = _cameras.OutputCamera.WorldToScreenPoint(_cube.GetSpot(side));
                float distance = (spot - pointer).sqrMagnitude;
                if (distance >= least)
                    continue;

                least = distance;
                nearest = side;
            }

            return nearest;
        }
    }
}
