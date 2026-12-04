using System;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.CustomizationModule.Scripts.Steam {
    // Loads Steam avatars through this peer's Steam client and keeps them for the session. An avatar Steam has not
    // downloaded yet arrives with AvatarImageLoaded_t.
    public sealed class SteamAvatarService : ISteamAvatarService, IDisposable {
        private const int NO_AVATAR = 0;
        private const int AVATAR_PENDING = -1;
        private const int BYTES_PER_PIXEL = 4;

        private readonly Dictionary<ulong, Texture2D> _avatars = new();
        private readonly Dictionary<ulong, List<Action<Texture2D>>> _waiting = new();

        private Callback<AvatarImageLoaded_t> _avatarLoaded;
        private bool _isSteamMissing;

        public bool Request(ulong steamId, Action<Texture2D> onLoaded) {
            if (IsSteamReady() == false)
                return false;

            if (_avatars.TryGetValue(steamId, out Texture2D cached)) {
                onLoaded(cached);
                return true;
            }

            _avatarLoaded ??= Callback<AvatarImageLoaded_t>.Create(OnAvatarLoaded);
            AddWaiting(steamId, onLoaded);
            CSteamID user = new(steamId);
            SteamFriends.RequestUserInformation(user, false);
            int image = SteamFriends.GetLargeFriendAvatar(user);
            if (image != AVATAR_PENDING)
                Deliver(steamId, image);

            return true;
        }

        public void Cancel(ulong steamId, Action<Texture2D> onLoaded) {
            if (_waiting.TryGetValue(steamId, out List<Action<Texture2D>> callbacks))
                callbacks.Remove(onLoaded);
        }

        public bool TryGetLocalSteamId(out ulong steamId) {
            steamId = IsSteamReady() ? SteamUser.GetSteamID().m_SteamID : 0;
            return steamId != 0;
        }

        public void Dispose() {
            _avatarLoaded?.Dispose();
            _avatarLoaded = null;
            _waiting.Clear();
            foreach (Texture2D avatar in _avatars.Values)
                Object.Destroy(avatar);

            _avatars.Clear();
        }

        private bool IsSteamReady() {
            if (_isSteamMissing)
                return false;

            try {
                return SteamAPI.IsSteamRunning() && SteamUser.GetSteamID().IsValid();
            }
            catch (DllNotFoundException) {
                _isSteamMissing = true;
                return false;
            }
            catch {
                // Steam is not initialized on this peer.
                return false;
            }
        }

        private void AddWaiting(ulong steamId, Action<Texture2D> onLoaded) {
            if (_waiting.TryGetValue(steamId, out List<Action<Texture2D>> callbacks) == false) {
                callbacks = new List<Action<Texture2D>>();
                _waiting.Add(steamId, callbacks);
            }

            callbacks.Add(onLoaded);
        }

        private void OnAvatarLoaded(AvatarImageLoaded_t loaded) {
            ulong steamId = loaded.m_steamID.m_SteamID;
            if (_waiting.ContainsKey(steamId))
                Deliver(steamId, loaded.m_iImage);
        }

        private void Deliver(ulong steamId, int image) {
            if (_waiting.Remove(steamId, out List<Action<Texture2D>> callbacks) == false || image == NO_AVATAR)
                return;

            Texture2D avatar = ReadImage(image);
            if (avatar == null)
                return;

            _avatars[steamId] = avatar;
            foreach (Action<Texture2D> onLoaded in callbacks)
                onLoaded(avatar);
        }

        // Steam gives the rows top first; a texture wants them bottom first.
        private static Texture2D ReadImage(int image) {
            if (SteamUtils.GetImageSize(image, out uint width, out uint height) == false || width == 0 || height == 0)
                return null;

            int rowBytes = (int)width * BYTES_PER_PIXEL;
            byte[] pixels = new byte[rowBytes * (int)height];
            if (SteamUtils.GetImageRGBA(image, pixels, pixels.Length) == false)
                return null;

            byte[] flipped = new byte[pixels.Length];
            for (int row = 0; row < height; row++)
                Buffer.BlockCopy(pixels, row * rowBytes, flipped, ((int)height - 1 - row) * rowBytes, rowBytes);

            Texture2D texture = new((int)width, (int)height, TextureFormat.RGBA32, false) {
                name = "SteamAvatar",
                wrapMode = TextureWrapMode.Clamp
            };
            texture.LoadRawTextureData(flipped);
            texture.Apply(false, true);
            return texture;
        }
    }
}
