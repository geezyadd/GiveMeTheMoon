using Features.CustomizationModule.Scripts.Steam;
using Features.NetworkModelModule.Scripts;
using Game.Connection;
using UnityEngine;
using Zenject;

namespace Features.CustomizationModule.Scripts.Network {
    // Puts the player's Steam avatar on the hero's chest picture. Every peer reads the Steam id from the player's
    // synced key and loads the avatar from its own Steam client; without Steam (or for a direct-IP key) the authored
    // picture stays.
    public sealed class PlayerSteamPortrait : MonoBehaviour {
        private const string BASE_MAP_PROPERTY = "_BaseMap";
        private const string BASE_MAP_TRANSFORM_PROPERTY = "_BaseMap_ST";

        private static readonly int _baseMapId = Shader.PropertyToID(BASE_MAP_PROPERTY);
        private static readonly int _baseMapTransformId = Shader.PropertyToID(BASE_MAP_TRANSFORM_PROPERTY);

        [SerializeField] private Renderer _renderer;
        [SerializeField] private Material _pictureMaterial;
        // The part of the picture texture the chest plate's UVs cover: the avatar is stretched over it.
        [SerializeField] private Rect _pictureUvRect = new(0.008f, 0.069f, 0.985f, 0.87f);

        private MaterialPropertyBlock _block;
        private ISteamAvatarService _steamAvatarService;
        private ulong _steamId;

        [Inject]
        private void InjectDependencies(ISteamAvatarService steamAvatarService) =>
            _steamAvatarService = steamAvatarService;

        // Unity refuses a property block made in a field initializer (the component's constructor).
        private void Awake() =>
            _block = new MaterialPropertyBlock();

        private void OnDestroy() =>
            Hide();

        public void Show(PlayerKey key) {
            Hide();
            if (ConnectionPlayerIdentityService.TryGetSteamId(key, out ulong steamId) == false)
                return;

            if (_steamAvatarService.Request(steamId, ApplyAvatar))
                _steamId = steamId;
        }

        public void Hide() {
            if (_steamId == 0)
                return;

            _steamAvatarService.Cancel(_steamId, ApplyAvatar);
            _steamId = 0;
            int slot = FindPictureSlot();
            if (slot < 0)
                return;

            _renderer.GetPropertyBlock(_block, slot);
            _block.Clear();
            _renderer.SetPropertyBlock(_block, slot);
        }

        private void ApplyAvatar(Texture2D avatar) {
            int slot = FindPictureSlot();
            if (slot < 0)
                return;

            Vector2 scale = new(1f / _pictureUvRect.width, 1f / _pictureUvRect.height);
            Vector2 offset = new(-_pictureUvRect.x * scale.x, -_pictureUvRect.y * scale.y);
            _renderer.GetPropertyBlock(_block, slot);
            _block.SetTexture(_baseMapId, avatar);
            _block.SetVector(_baseMapTransformId, new Vector4(scale.x, scale.y, offset.x, offset.y));
            _renderer.SetPropertyBlock(_block, slot);
        }

        private int FindPictureSlot() {
            Material[] materials = _renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++) {
                if (materials[i] == _pictureMaterial)
                    return i;
            }

            return -1;
        }
    }
}
