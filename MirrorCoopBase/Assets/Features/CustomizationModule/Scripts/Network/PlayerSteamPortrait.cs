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
        [SerializeField] private Renderer _renderer;
        [SerializeField] private Material _pictureMaterial;
        // The part of the picture texture the chest plate's UVs cover: the avatar is stretched over it.
        [SerializeField] private Rect _pictureUvRect = ChestPicturePainter.HeroPictureUvRect;

        private ChestPicturePainter _painter;
        private ISteamAvatarService _steamAvatarService;
        private ulong _steamId;

        [Inject]
        private void InjectDependencies(ISteamAvatarService steamAvatarService) =>
            _steamAvatarService = steamAvatarService;

        private void Awake() =>
            _painter = new ChestPicturePainter(_renderer, _pictureMaterial, _pictureUvRect);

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
            _painter.Clear();
        }

        private void ApplyAvatar(Texture2D avatar) =>
            _painter.Paint(avatar);
    }
}
