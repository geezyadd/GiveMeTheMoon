using Features.PlayerLifeModule.Scripts;
using Features.VoiceModule.Speakers;
using NUnit.Framework;

namespace Features.VoiceModule.Editor.Tests {
    public sealed class VoiceLifeRuleTests {
        [TestCase(PlayerLifeState.Alive, PlayerLifeState.Alive, VoiceSpeakerKind.Spatial)]
        [TestCase(PlayerLifeState.Alive, PlayerLifeState.Dead, VoiceSpeakerKind.None)]
        [TestCase(PlayerLifeState.Dead, PlayerLifeState.Alive, VoiceSpeakerKind.Spatial)]
        [TestCase(PlayerLifeState.Dead, PlayerLifeState.Dead, VoiceSpeakerKind.Flat)]
        public void SpeakerKindByLifeStates(PlayerLifeState listener, PlayerLifeState speaker, VoiceSpeakerKind expected) =>
            Assert.That(VoiceLifeRule.GetSpeakerKind(listener, speaker), Is.EqualTo(expected));

        // The rooms and the speakers must agree: what is sent to a listener is what they play.
        [TestCase(PlayerLifeState.Alive, PlayerLifeState.Alive)]
        [TestCase(PlayerLifeState.Alive, PlayerLifeState.Dead)]
        [TestCase(PlayerLifeState.Dead, PlayerLifeState.Alive)]
        [TestCase(PlayerLifeState.Dead, PlayerLifeState.Dead)]
        public void AVoiceIsSentExactlyToThoseWhoPlayIt(PlayerLifeState listener, PlayerLifeState speaker) {
            string room = VoiceLifeRule.GetSpeakingRoom(speaker);
            bool isSent = room == VoiceLifeRule.LIVING_ROOM || VoiceLifeRule.HearsTheDead(listener);

            Assert.That(isSent, Is.EqualTo(VoiceLifeRule.GetSpeakerKind(listener, speaker) != VoiceSpeakerKind.None));
        }
    }
}
