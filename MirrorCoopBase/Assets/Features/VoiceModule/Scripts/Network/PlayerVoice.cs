using Features.NetworkModelModule.Scripts;
using Features.VoiceModule.Generated;
using Features.VoiceModule.Speakers;
using Features.VoiceModule.Streams;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Network {
    // The player's voice bridge: their own peer tells everyone its voice id, which says whose voice a stream is. On the
    // other peers it is also where the voice comes from.
    public sealed class PlayerVoice : PlayerVoiceBridge {
        [Tooltip("Where the voice comes from.")]
        [SerializeField] private Transform _mouth;

        private VoiceStreamsModel _voiceStreamsModel;
        private VoiceBodiesModel _voiceBodiesModel;

        public PlayerKey Key =>
            new(PlayerKeyId);

        public Vector3 MouthPosition =>
            _mouth.position;

        [Inject]
        private void InjectDependencies(VoiceStreamsModel voiceStreamsModel, VoiceBodiesModel voiceBodiesModel) {
            _voiceStreamsModel = voiceStreamsModel;
            _voiceBodiesModel = voiceBodiesModel;
        }

        public override void OnStartClient() {
            base.OnStartClient();
            if (isLocalPlayer == false)
                _voiceBodiesModel.Add(this);
        }

        public override void OnStartLocalPlayer() {
            // A peer that learns it owns this body only after OnStartClient has added it: its own voice is not played.
            _voiceBodiesModel.Remove(this);
            CmdSetVoiceId(_voiceStreamsModel.LocalVoiceId);
        }

        public override void OnStopClient() {
            _voiceBodiesModel.Remove(this);
            base.OnStopClient();
        }

        [Command]
        private void CmdSetVoiceId(string voiceId) =>
            ServerSetVoiceId(voiceId);
    }
}
