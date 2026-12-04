using System;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Steam {
    // A Steam user's large avatar, read from this peer's own Steam client (nothing goes over the network).
    public interface ISteamAvatarService {
        // Calls onLoaded with the avatar now or once Steam has it; false when Steam is not running here.
        public bool Request(ulong steamId, Action<Texture2D> onLoaded);

        public void Cancel(ulong steamId, Action<Texture2D> onLoaded);

        // This peer's own Steam id; false when Steam is not running here.
        public bool TryGetLocalSteamId(out ulong steamId);
    }
}
