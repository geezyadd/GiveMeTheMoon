using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule.Planet;
using Features.MvpModule;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Opening {
    // The opening shot on this peer: one take from behind the crew while the planet blows up, then the camera glides to
    // the player's own view and the player gets the controls back. The HUD is hidden meanwhile.
    public sealed class DiveOpeningShot : MonoBehaviour {
        [Tooltip("The middle of the crew's row; its forward is toward the planet.")]
        [SerializeField] private Transform _crew;
        [SerializeField] private DivePlanetBlastStage _stage;
        [SerializeField] private DiveOpeningShotShape _shape;
        [Tooltip("The camera starts to glide to the player's view this long after the planet is gone, seconds.")]
        [SerializeField, Min(0f)] private float _watchSeconds = 5f;
        [SerializeField, Min(0.1f)] private float _glideSeconds = 3f;
        [Tooltip("How far up the player looks when the controls come back, degrees.")]
        [SerializeField] private float _endLookUpDegrees = 8f;

        private CinematicCameraModel _camera;
        private PlayerControlBlockModel _controlBlock;
        private HudVisibilityModel _hudVisibility;
        private CharacterMovableModel _characterMovable;
        private bool _isOn;
        private float _seconds;
        private float _secondsSinceGone;

        public bool IsOn => _isOn;

        [Inject]
        private void InjectDependencies(CinematicCameraModel cinematicCamera, PlayerControlBlockModel controlBlock,
                                        HudVisibilityModel hudVisibility, CharacterMovableModel characterMovable) {
            _camera = cinematicCamera;
            _controlBlock = controlBlock;
            _hudVisibility = hudVisibility;
            _characterMovable = characterMovable;
        }

        private void Update() {
            if (_isOn == false)
                return;

            _seconds += Time.deltaTime;
            if (_stage.IsPlanetGone)
                _secondsSinceGone += Time.deltaTime;

            float glide = Mathf.Clamp01((_secondsSinceGone - _watchSeconds) / _glideSeconds);
            if (glide >= 1f) {
                End();
                return;
            }

            Show(1f - Mathf.SmoothStep(0f, 1f, glide));
        }

        private void OnDisable() =>
            End();

        // The shot may join in late: the seconds are how long ago the opening began.
        public void Begin(float seconds) {
            _isOn = true;
            _seconds = seconds;
            _secondsSinceGone = 0f;
            _controlBlock.Request(this);
            _hudVisibility.SetHidden(this, true);
            Show(1f);
        }

        private void Show(float weight) {
            Pose pose = _shape.At(_crew.position, _crew.rotation, _seconds);
            _camera.Position = pose.position;
            _camera.Rotation = pose.rotation;
            _camera.FieldOfView = _shape.FieldOfView;
            _camera.Weight = weight;
            _camera.LookYaw = 0f;
            _camera.LookPitch = -_endLookUpDegrees;
            _camera.IsActive = true;
            FacePlanet();
        }

        // The blocked controls freeze the body's facing where the player looked before the shot.
        private void FacePlanet() {
            if (_characterMovable.LocalMovable != null)
                _characterMovable.LocalMovable.SetOwnerLook(_crew.eulerAngles.y);
        }

        private void End() {
            if (_isOn == false)
                return;

            _isOn = false;
            _camera.IsActive = false;
            _controlBlock.Release(this);
            _hudVisibility.SetHidden(this, false);
        }
    }
}
