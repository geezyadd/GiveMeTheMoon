using FMOD;
using FMODUnity;
using Features.PlayerLifeModule.Scripts;
using Features.VoiceModule.Network;
using Mirror;
using UnityEngine;

namespace Features.VoiceModule.Passages {
    // Where the local listener hears another player from: their mouth, or the end of an open passage.
    public sealed class VoiceSourceService {
        private const int LISTENER = 0;

        private readonly VoicePassagesModel _passages;
        private readonly IPlayerLifeQuery _playerLifeQuery;

        public VoiceSourceService(VoicePassagesModel passages, IPlayerLifeQuery playerLifeQuery) {
            _passages = passages;
            _playerLifeQuery = playerLifeQuery;
        }

        public VoiceSource Locate(PlayerVoice body) {
            Vector3 mouth = body.MouthPosition;
            if (StudioListener.ListenerCount == 0)
                return new VoiceSource(mouth, false, VoiceSize.Same);

            RuntimeManager.StudioSystem.getListenerAttributes(LISTENER, out ATTRIBUTES_3D listener);
            Vector3 ear = new(listener.position.x, listener.position.y, listener.position.z);
            NetworkIdentity player = NetworkClient.localPlayer;
            Vector3 ownBody = player != null ? player.transform.position : ear;
            bool isCarried = _passages.TryCarry(mouth, ear, ownBody, out Vector3 heardFrom, out VoiceSize size);
            // The dead watch the living from anywhere: to them everyone sounds as they are.
            if (_playerLifeQuery.LocalState != PlayerLifeState.Alive)
                size = VoiceSize.Same;
            return new VoiceSource(heardFrom, isCarried, size);
        }
    }
}
