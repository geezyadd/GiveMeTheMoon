using Features.CustomizationModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // The local pick fires its change event only on a real change, and a section change keeps the other colour.
    public sealed class LocalAppearanceModelTests {
        [Test]
        public void WhenTheSkinChanges_ThenTheSuitStaysAndTheEventFiresOnce() {
            LocalAppearanceModel model = new();
            model.SetColors(new AppearanceColors(Color.white, Color.blue));
            int changes = 0;
            model.OnChanged += () => changes++;

            model.SetSkinColor(Color.red);

            Assert.That(model.Colors.Skin, Is.EqualTo(Color.red));
            Assert.That(model.Colors.Suit, Is.EqualTo(Color.blue));
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void WhenTheSameColorIsSetAgain_ThenNoEventFires() {
            LocalAppearanceModel model = new();
            model.SetColors(new AppearanceColors(Color.white, Color.blue));
            int changes = 0;
            model.OnChanged += () => changes++;

            model.SetSuitColor(Color.blue);

            Assert.That(changes, Is.EqualTo(0));
        }
    }
}
