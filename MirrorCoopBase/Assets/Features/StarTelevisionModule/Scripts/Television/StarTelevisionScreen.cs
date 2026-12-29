using Features.CameraModule.Scripts.Services;
using Features.StarTelevisionModule.Search;
using UnityEngine;
using Zenject;

namespace Features.StarTelevisionModule.Television {
    // The tube of the television: on while there is something to find, its picture filmed in the studio while a player is
    // near. The picture changes from the stars to the cartridge under a burst of static, and the glass ripples where the cartridge goes through.
    public sealed class StarTelevisionScreen : MonoBehaviour {
        private const int DEPTH_BITS = 24;

        private static readonly int PICTURE = Shader.PropertyToID("_BaseMap");
        private static readonly int POWER = Shader.PropertyToID("_Power");
        private static readonly int NOISE = Shader.PropertyToID("_Noise");
        private static readonly int RIPPLE_AGE = Shader.PropertyToID("_RippleAge");
        private static readonly int RIPPLE_FORCE = Shader.PropertyToID("_RippleForce");

        [SerializeField] private StarTelevision _television;
        [SerializeField] private StarSearch _search;
        [SerializeField] private Renderer _screen;
        [Tooltip("Films the studio; off by default.")]
        [SerializeField] private Camera _camera;
        [SerializeField] private GameObject _starsSet;
        [SerializeField] private Vector2Int _pictureSize = new(1024, 768);
        [SerializeField, Min(1f)] private float _seenDistance = 45f;
        [SerializeField, Min(0.01f)] private float _switchSeconds = 0.7f;
        [Tooltip("The static between the stars and the cartridge, seconds.")]
        [SerializeField, Min(0.01f)] private float _changeSeconds = 0.9f;
        [SerializeField, Min(0f)] private float _rippleForce = 1f;

        private IGameCameraService _cameras;
        private RenderTexture _picture;
        private MaterialPropertyBlock _block;
        private float _power;
        private float _changedSeconds;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras) =>
            _cameras = cameras;

        private void Awake() {
            // The tube's glow is read from the blurred levels.
            _picture = new RenderTexture(_pictureSize.x, _pictureSize.y, DEPTH_BITS, RenderTextureFormat.DefaultHDR) { useMipMap = true };
            _camera.targetTexture = _picture;
            _block = new MaterialPropertyBlock();
            _block.SetTexture(PICTURE, _picture);
        }

        private void OnDestroy() {
            if (_camera != null)
                _camera.targetTexture = null;
            _picture.Release();
            Destroy(_picture);
        }

        private void LateUpdate() {
            _power = Mathf.MoveTowards(_power, _search.IsOn ? 1f : 0f, Time.deltaTime / _switchSeconds);
            bool isCartridge = _television.IsCartridgeOnScreen;
            _changedSeconds = isCartridge ? _changedSeconds + Time.deltaTime : 0f;
            _starsSet.SetActive(isCartridge == false);
            _camera.enabled = _power > 0f && IsSeen();
            Show(isCartridge);
        }

        private void Show(bool isCartridge) {
            _block.SetFloat(POWER, _power);
            _block.SetFloat(NOISE, isCartridge ? 1f - Mathf.SmoothStep(0f, 1f, _changedSeconds / _changeSeconds) : 0f);
            float sinceTouch = _television.OutSeconds - _television.Motion.TouchSeconds;
            _block.SetFloat(RIPPLE_AGE, Mathf.Max(0f, sinceTouch));
            _block.SetFloat(RIPPLE_FORCE, _television.IsComingOut && sinceTouch >= 0f ? _rippleForce : 0f);
            _screen.SetPropertyBlock(_block);
        }

        private bool IsSeen() {
            Camera view = _cameras.OutputCamera;
            return view != null && (view.transform.position - _screen.transform.position).sqrMagnitude <= _seenDistance * _seenDistance;
        }
    }
}
