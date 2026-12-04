using Features.CustomizationModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // A colour from a client or a save file is clamped to 0..1 and made opaque; a broken one becomes the fallback.
    public sealed class AppearanceColorRuleTests {
        private static readonly Color _fallback = new(0.5f, 0.5f, 0.5f, 1f);

        private readonly AppearanceColorRule _rule = new();

        [Test]
        public void WhenAChannelIsOutOfRange_ThenItIsClamped() {
            Color sanitized = _rule.Sanitize(new Color(1.7f, -0.3f, 0.4f, 1f), _fallback);

            Assert.That(sanitized, Is.EqualTo(new Color(1f, 0f, 0.4f, 1f)));
        }

        [Test]
        public void WhenTheColorIsSeeThrough_ThenItBecomesOpaque() {
            Color sanitized = _rule.Sanitize(new Color(0.2f, 0.3f, 0.4f, 0.1f), _fallback);

            Assert.That(sanitized.a, Is.EqualTo(1f));
        }

        [Test]
        public void WhenAChannelIsNaN_ThenTheFallbackIsUsed() {
            Color sanitized = _rule.Sanitize(new Color(float.NaN, 0.3f, 0.4f, 1f), _fallback);

            Assert.That(sanitized, Is.EqualTo(_fallback));
        }

        [Test]
        public void WhenAChannelIsInfinite_ThenTheFallbackIsUsed() {
            Color sanitized = _rule.Sanitize(new Color(0.1f, float.PositiveInfinity, 0.4f, 1f), _fallback);

            Assert.That(sanitized, Is.EqualTo(_fallback));
        }
    }
}
