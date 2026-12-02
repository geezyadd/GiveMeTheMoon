using Dissonance;
using Features.PlayerLifeModule.Scripts;
using Features.VoiceModule.Speakers;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Session {
    // Keeps the local player in the voice rooms of their life state. The living speak and listen in one room, the dead
    // speak in another and listen in both, so a dead player's voice is not even sent to the living.
    public sealed class VoiceRooms : MonoBehaviour {
        [SerializeField] private DissonanceComms _comms;
        [SerializeField] private VoiceBroadcastTrigger _broadcastTrigger;

        private IPlayerLifeQuery _playerLifeQuery;
        private RoomMembership _livingMembership;
        private RoomMembership? _deadMembership;

        [Inject]
        private void InjectDependencies(IPlayerLifeQuery playerLifeQuery) =>
            _playerLifeQuery = playerLifeQuery;

        private void OnEnable() {
            _livingMembership = _comms.Rooms.Join(VoiceLifeRule.LIVING_ROOM);
            _playerLifeQuery.OnLocalStateChanged += Apply;
            Apply(_playerLifeQuery.LocalState);
        }

        private void OnDisable() {
            _playerLifeQuery.OnLocalStateChanged -= Apply;
            _comms.Rooms.Leave(_livingMembership);
            SetListensToDead(false);
        }

        private void Apply(PlayerLifeState state) {
            _broadcastTrigger.RoomName = VoiceLifeRule.GetSpeakingRoom(state);
            SetListensToDead(VoiceLifeRule.HearsTheDead(state));
        }

        private void SetListensToDead(bool listens) {
            if (listens == _deadMembership.HasValue)
                return;

            if (listens) {
                _deadMembership = _comms.Rooms.Join(VoiceLifeRule.DEAD_ROOM);
                return;
            }

            _comms.Rooms.Leave(_deadMembership.Value);
            _deadMembership = null;
        }
    }
}
