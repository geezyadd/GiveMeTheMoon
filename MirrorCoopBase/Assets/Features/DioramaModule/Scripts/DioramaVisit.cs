using Features.CutsceneModule;
using Features.InputModule.Realization.Scripts.Generated;
using Features.LoadingScreenModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule {
    // The local player's look into a diorama: the camera starts for the viewpoint while the black screen closes, and the
    // screen opens inside; the interact button leads back the same way. No controls and no HUD meanwhile. Nothing is sent:
    // other peers see the player stand.
    public sealed class DioramaVisit : MonoBehaviour {
        private enum Stage { Off, Entering, Inside, Leaving }

        [Tooltip("Where the camera stands and looks inside.")]
        [SerializeField] private Transform _viewpoint;
        [Tooltip("What is sharp.")]
        [SerializeField] private Transform _focus;
        [SerializeField] private DioramaMiniature _miniature;
        [SerializeField, Range(10f, 100f)] private float _fieldOfView = 34f;
        [Tooltip("How long the whole flight in would take: the black screen cuts it short.")]
        [SerializeField, Min(0.1f)] private float _enterSeconds = 1.3f;
        [Header("Black screen")]
        [SerializeField, Min(0.05f)] private float _coverSeconds = 0.35f;
        [SerializeField, Min(0.05f)] private float _uncoverSeconds = 0.6f;

        private DioramaGlide _glide = new();
        private CutsceneStage _stage;
        private IInputService _input;
        private ILoadingScreenService _blackScreen;
        private Stage _current;

        public bool CanEnter => _current == Stage.Off && _stage.IsTaken == false;

        [Inject]
        private void InjectDependencies(CutsceneStage stage, IInputService input, ILoadingScreenService blackScreen) {
            _stage = stage;
            _input = input;
            _blackScreen = blackScreen;
        }

        private void LateUpdate() {
            if (_current == Stage.Off)
                return;

            if (_current == Stage.Entering)
                _glide.MoveIn(Time.deltaTime, _enterSeconds);
            Show();
        }

        private void OnDisable() =>
            End();

        public void Enter() {
            if (CanEnter == false)
                return;

            _current = Stage.Entering;
            _glide = new DioramaGlide();
            _stage.Begin(this);
            _blackScreen.CoverBriefly(_coverSeconds, _uncoverSeconds, GoInside);
        }

        private void GoInside() {
            if (_current != Stage.Entering)
                return;

            _current = Stage.Inside;
            _input.Grab.Performed += Leave;
            Show();
        }

        private void Leave() {
            if (_current != Stage.Inside)
                return;

            _current = Stage.Leaving;
            _blackScreen.CoverBriefly(_coverSeconds, _uncoverSeconds, () => {
                if (_current == Stage.Leaving)
                    End();
            });
        }

        // The toy look comes only in the dark, together with the view inside.
        private void Show() {
            bool isInside = _current != Stage.Entering;
            float weight = isInside ? 1f : _glide.Weight;
            _stage.Show(this, new CutsceneFrame(new Pose(_viewpoint.position, _viewpoint.rotation), _fieldOfView, weight));
            if (isInside)
                _miniature.Show(1f, Vector3.Dot(_focus.position - _viewpoint.position, _viewpoint.forward));
        }

        private void End() {
            if (_current == Stage.Off)
                return;

            _current = Stage.Off;
            _input.Grab.Performed -= Leave;
            _miniature.Hide();
            _stage.End(this);
        }
    }
}
