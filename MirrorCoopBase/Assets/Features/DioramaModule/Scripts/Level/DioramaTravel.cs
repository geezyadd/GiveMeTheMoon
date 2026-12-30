using System;
using Features.CameraModule.Scripts.Services;
using Features.CutsceneModule;
using Features.LoadingScreenModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Level {
    // The local player's way between the world and a level behind a television's glass. The black screen starts with the
    // press and opens when everything is in place, so no change of the view is ever seen.
    public sealed class DioramaTravel : MonoBehaviour {
        // Longer than any wait in the dark: the end of the wait uncovers the screen.
        private const float LONGEST_DARK_SECONDS = 5f;

        private enum Stage { Off, Leaving, Dark, Watching, Closing }

        [SerializeField] private DioramaSeam _seam;
        [SerializeField] private DioramaMiniature _miniature;
        [Tooltip("What is sharp in the level.")]
        [SerializeField] private Transform _focus;
        [Tooltip("Shown first to who looks into the level. Empty = none.")]
        [SerializeField] private DioramaPrizeTour _tour;
        [Tooltip("How long the whole flight to the glass would take: the black screen cuts it short.")]
        [SerializeField, Min(0.1f)] private float _leaveSeconds = 1.1f;
        [Header("Black screen")]
        [SerializeField, Min(0.05f)] private float _coverSeconds = 0.35f;
        [SerializeField, Min(0.05f)] private float _uncoverSeconds = 0.6f;

        private CutsceneStage _stage;
        private IGameCameraService _cameras;
        private ILoadingScreenService _blackScreen;
        private DioramaRoute _route;
        private DioramaGlide _glide = new();
        private Stage _current;

        public bool CanBegin => _current == Stage.Off && _stage.IsTaken == false;
        public bool IsOnTour => _tour != null && _tour.IsOn;

        [Inject]
        private void InjectDependencies(CutsceneStage stage, IGameCameraService cameras, ILoadingScreenService blackScreen) {
            _stage = stage;
            _cameras = cameras;
            _blackScreen = blackScreen;
        }

        private void LateUpdate() {
            if (_current == Stage.Off)
                return;

            Advance(Time.deltaTime);
            Show();
        }

        private void OnDisable() =>
            End();

        public void Begin(DioramaRoute route) {
            if (CanBegin == false)
                throw new InvalidOperationException($"{name} is already on a way.");

            _route = route;
            _glide = new DioramaGlide();
            _current = Stage.Leaving;
            _stage.Begin(this);
            float darkSeconds = route.WatchesLevel ? 0f : LONGEST_DARK_SECONDS;
            _blackScreen.CoverBriefly(_coverSeconds, darkSeconds, _uncoverSeconds, Arrive);
        }

        private void Advance(float deltaTime) {
            switch (_current) {
                case Stage.Leaving:
                    _glide.MoveIn(deltaTime, _leaveSeconds);
                    break;
                case Stage.Dark:
                    if (_route.IsWaitOver())
                        LeaveDark();
                    break;
                case Stage.Watching:
                    if (IsOnTour)
                        _tour.Advance(deltaTime);
                    if (_route.IsWaitOver())
                        Close();
                    break;
            }
        }

        private void Arrive() {
            if (_current != Stage.Leaving)
                return;

            _current = _route.WatchesLevel ? Stage.Watching : Stage.Dark;
            if (_route.WatchesLevel && _tour != null)
                _tour.Begin();
            _route.Arrive();
            Show();
        }

        private void LeaveDark() {
            End();
            // Ends the long hold and uncovers.
            _blackScreen.CoverBriefly(_coverSeconds, _uncoverSeconds, null);
        }

        private void Close() {
            _current = Stage.Closing;
            _blackScreen.CoverBriefly(_coverSeconds, _uncoverSeconds, () => {
                if (_current == Stage.Closing)
                    End();
            });
        }

        // A player who only moves keeps their own view behind the black screen.
        private void Show() {
            switch (_current) {
                case Stage.Leaving when _route.WatchesLevel:
                    Pose glass = _seam.GetScreenPose(_cameras.OutputCamera.aspect);
                    _stage.Show(this, new CutsceneFrame(glass, _seam.ScreenFieldOfView, _glide.Weight));
                    break;
                case Stage.Watching:
                case Stage.Closing:
                    ShowLevel();
                    break;
            }
        }

        private void ShowLevel() {
            Pose view = IsOnTour ? _tour.GetView(_seam.LevelPose) : _seam.LevelPose;
            Vector3 focus = IsOnTour ? _tour.GetFocus(_focus.position) : _focus.position;
            _stage.Show(this, new CutsceneFrame(view, _seam.LevelFieldOfView, 1f));
            _miniature.Show(1f, Vector3.Dot(focus - view.position, view.forward));
        }

        private void End() {
            if (_current == Stage.Off)
                return;

            _current = Stage.Off;
            if (_tour != null)
                _tour.End();
            _miniature.Hide();
            _stage.End(this);
        }
    }
}
