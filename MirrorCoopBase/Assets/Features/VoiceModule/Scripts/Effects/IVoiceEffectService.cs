using Features.NetworkModelModule.Scripts;

namespace Features.VoiceModule.Effects {
    // Changes how a player's voice sounds on this peer. Nothing goes over the network: for everyone to hear the effect,
    // every peer turns it on from a cause it sees itself (a synced state). It stays on when the player dies, revives or
    // leaves and comes back, until it is cleared or this peer goes to the menu.
    public interface IVoiceEffectService {
        public void SetEffect(PlayerKey player, VoiceEffect effect, float value);

        public void ClearEffect(PlayerKey player, VoiceEffect effect);

        public void ClearEffects(PlayerKey player);
    }
}
