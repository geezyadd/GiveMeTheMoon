using Features.VoiceModule.Microphone;
using NUnit.Framework;

namespace Features.VoiceModule.Editor.Tests {
    public sealed class MicrophoneDeviceChoiceTests {
        private static readonly string[] Devices = { "Headset Microphone (DualSense)", "Microphone (USB Mic)" };

        [Test]
        public void Default_RecordsFromSystemDefault() {
            Assert.That(MicrophoneDeviceChoice.Resolve(MicrophoneDeviceChoice.DEFAULT_ID, Devices), Is.Null);
            Assert.That(MicrophoneDeviceChoice.Resolve(null, Devices), Is.Null);
        }

        [Test]
        public void ConnectedDevice_IsUsed() =>
            Assert.That(MicrophoneDeviceChoice.Resolve("Microphone (USB Mic)", Devices), Is.EqualTo("Microphone (USB Mic)"));

        [Test]
        public void ConnectedDevice_MatchesIgnoringCase_AndGivesTheListedName() =>
            Assert.That(MicrophoneDeviceChoice.Resolve("microphone (usb mic)", Devices), Is.EqualTo("Microphone (USB Mic)"));

        [Test]
        public void DisconnectedDevice_FallsBackToSystemDefault() {
            Assert.That(MicrophoneDeviceChoice.Resolve("Microphone (Gone)", Devices), Is.Null);
            Assert.That(MicrophoneDeviceChoice.Resolve("Microphone (USB Mic)", new string[0]), Is.Null);
        }
    }
}
