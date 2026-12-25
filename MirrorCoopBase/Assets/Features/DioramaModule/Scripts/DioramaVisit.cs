using Features.CameraModule.Scripts.Services;
using Features.CutsceneModule;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule {
    // The local player's look into a diorama: the camera flies from the player's own view to the viewpoint, stays there
    // without controls and HUD, and flies back on the interact button. Nothing is sent: other peers see the player stand.
    public sealed class DioramaVisit : MonoBehaviour {
        [Tooltip("Where the camera stands and looks inside.")]
        [SerializeField] private Transform _viewpoint;
        [Tooltip("What is sharp.")]
        [SerializeField] private Transform _focus;
        [SerializeField] private DioramaMiniature _miniature;
        [SerializeField, Range(10f, 100f)] private float _fieldOfView = 34f;
        [SerializeField, Min(0.1f)] private float _enterSeconds = 1.3f;
        [SerializeField, Min(0.1f)] private float _leaveSeconds = 0.9f;

        private readonly DioramaGlide _glide = new();

        private CutsceneStage _stage;
        private IInputService _input;
        private IGameCameraService _cameras;
        private bool _isOn;
        private bool _isLeaving;
        private int _enterFrame;

        public bool CanEnter => _isOn == false && _stage.IsTaken == false;

        [Inject]
        private void InjectDependencies(CutsceneStage stage, IInputService input, IGameCameraService cameras) {
            _stage = stage;
            _input = input;
            _cameras = cameras;
        }

        private void LateUpdate() {
            if (_isOn == false)
                return;

            if (_isLeaving)
                _glide.MoveBack(Time.deltaTime, _leaveSeconds);
            else
                _glide.MoveIn(Time.deltaTime, _enterSeconds);

            if (_isLeaving && _glide.IsBack) {
                End();
                return;
            }

            Show();
        }

        private void OnDisable() =>
            End();

        public void Enter() {
            if (CanEnter == false)
                return;

            _isOn = true;
            _isLeaving = false;
            _enterFrame = Time.frameCount;
            _stage.Begin(this);
            _input.Grab.Performed += Leave;
            Show();
        }

        private void Leave() {
            // The press that let the player in is not the one that lets them out.
            if (Time.frameCount != _enterFrame)
                _isLeaving = true;
        }

        private void Show() {
            float weight = _glide.Weight;
            _stage.Show(this, new CutsceneFrame(new Pose(_viewpoint.position, _viewpoint.rotation), _fieldOfView, weight));
            Transform output = _cameras.OutputCamera.transform;
            _miniature.Show(weight, Vector3.Dot(_focus.position - output.position, output.forward));
        }

        private void End() {
            if (_isOn == false)
                return;

            _isOn = false;
            _input.Grab.Performed -= Leave;
            _miniature.Hide();
            _stage.End(this);
        }
    }
}
