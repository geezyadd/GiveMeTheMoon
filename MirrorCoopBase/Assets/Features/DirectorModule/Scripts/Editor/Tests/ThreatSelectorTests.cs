using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class ThreatSelectorTests {
        private const int ROLLS = 50;
        private const float FULL_BUDGET = 10f;

        private DirectorConfiguration _configuration;
        private ThreatRegistry _registry;
        private ThreatSelector _selector;

        [SetUp]
        public void SetUp() {
            _configuration = DirectorTestData.CreateConfiguration();
            _registry = new ThreatRegistry();
            _selector = new ThreatSelector(_configuration, _registry, new DirectorSignals());
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void TryPick_SkipsCardsAboveTheMaxTension() {
            UseThreats(DirectorTestData.CreateThreat("light", 0.3f), DirectorTestData.CreateThreat("heavy", 0.8f));

            for (int i = 0; i < ROLLS; i++)
                Assert.That(Pick(maxTension: 0.5f), Is.EqualTo("light"));
        }

        [Test]
        public void TryPick_SkipsCardsAboveTheBudgetLeft() {
            UseThreats(DirectorTestData.CreateThreat("light", 0.3f), DirectorTestData.CreateThreat("heavy", 0.8f));

            for (int i = 0; i < ROLLS; i++)
                Assert.That(Pick(budget: 0.5f), Is.EqualTo("light"));
        }

        [Test]
        public void TryPick_PicksNothingWhenEveryCardIsTooHeavy() {
            UseThreats(DirectorTestData.CreateThreat("heavy", 0.8f));

            Assert.That(Pick(maxTension: 0.5f), Is.Null);
        }

        [Test]
        public void TryPick_PrefersCardsAtTheFloor() {
            UseThreats(DirectorTestData.CreateThreat("light", 0.2f), DirectorTestData.CreateThreat("heavy", 0.6f));

            for (int i = 0; i < ROLLS; i++)
                Assert.That(Pick(floor: 0.5f), Is.EqualTo("heavy"));
        }

        [Test]
        public void TryPick_TakesALighterCardWhenNoneReachesTheFloor() {
            UseThreats(DirectorTestData.CreateThreat("light", 0.2f), DirectorTestData.CreateThreat("heavy", 0.6f));

            Assert.That(Pick(maxTension: 0.5f, floor: 0.5f), Is.EqualTo("light"));
        }

        [Test]
        public void TryPick_WaitsForTheCooldown() {
            ThreatDefinition slow = DirectorTestData.CreateThreat("slow", 0.2f, cooldownSeconds: 10f);
            ThreatDefinition other = DirectorTestData.CreateThreat("other", 0.2f);
            UseThreats(slow, other);
            _selector.MarkStarted(slow, 0f);
            _selector.MarkStarted(other, 1f);

            Assert.That(Pick(now: 5f), Is.Null);
            Assert.That(Pick(now: 11f), Is.EqualTo("slow"));
        }

        [Test]
        public void TryPick_NeverRepeatsTheLastCard() {
            ThreatDefinition first = DirectorTestData.CreateThreat("first", 0.2f);
            UseThreats(first, DirectorTestData.CreateThreat("second", 0.2f));
            _selector.MarkStarted(first, 0f);

            for (int i = 0; i < ROLLS; i++)
                Assert.That(Pick(), Is.EqualTo("second"));
        }

        [Test]
        public void TryPick_SkipsCardsWithoutAHandler() {
            UseThreats(DirectorTestData.CreateThreat("handled", 0.2f));
            DirectorTestData.Set(_configuration, "_threats", new[] {
                DirectorTestData.CreateThreat("handled", 0.2f), DirectorTestData.CreateThreat("unhandled", 0.2f)
            });

            for (int i = 0; i < ROLLS; i++)
                Assert.That(Pick(), Is.EqualTo("handled"));
        }

        [Test]
        public void TryPick_SkipsCardsTheHandlerRefuses() {
            UseThreats(DirectorTestData.CreateThreat("refused", 0.2f));
            _registry.Register("refused", new FakeThreatHandler { CanStartResult = false });

            Assert.That(Pick(), Is.Null);
        }

        [Test]
        public void Reset_ForgetsCooldownsAndTheLastCard() {
            ThreatDefinition only = DirectorTestData.CreateThreat("only", 0.2f, cooldownSeconds: 100f);
            UseThreats(only);
            _selector.MarkStarted(only, 0f);
            Assert.That(Pick(now: 1f), Is.Null);

            _selector.Reset();

            Assert.That(Pick(now: 1f), Is.EqualTo("only"));
        }

        [Test]
        public void TryPick_NeverPicksAPositiveCard() {
            UseThreats(DirectorTestData.CreateThreat("trader", 0f, isPositive: true));

            Assert.That(Pick(), Is.Null);
        }

        [Test]
        public void TryPickPositive_PicksOnlyPositiveCards() {
            UseThreats(DirectorTestData.CreateThreat("threat", 0.2f), DirectorTestData.CreateThreat("trader", 0.2f, isPositive: true));

            for (int i = 0; i < ROLLS; i++)
                Assert.That(PickPositive(), Is.EqualTo("trader"));
        }

        [Test]
        public void TryPickPositive_NeedsNoBudget() {
            UseThreats(DirectorTestData.CreateThreat("trader", 1f, isPositive: true));

            Assert.That(PickPositive(), Is.EqualTo("trader"));
        }

        [Test]
        public void TryPickPositive_WaitsForTheCooldown() {
            ThreatDefinition trader = DirectorTestData.CreateThreat("trader", 0f, cooldownSeconds: 10f, isPositive: true);
            UseThreats(trader);
            _selector.MarkStarted(trader, 0f);

            Assert.That(PickPositive(now: 5f), Is.Null);
            Assert.That(PickPositive(now: 11f), Is.EqualTo("trader"));
        }

        [Test]
        public void TryPickPositive_WaitsForTheMinLoop() {
            UseThreats(DirectorTestData.CreateThreat("trader", 0f, minLoop: 2, isPositive: true));

            Assert.That(_selector.TryPickPositive(1, 0f, out _), Is.False);
            Assert.That(_selector.TryPickPositive(2, 0f, out _), Is.True);
        }

        [Test]
        public void TryPickPositive_SkipsACardTheHandlerRefuses() {
            UseThreats(DirectorTestData.CreateThreat("trader", 0f, isPositive: true));
            _registry.Register("trader", new FakeThreatHandler { CanStartResult = false });

            Assert.That(PickPositive(), Is.Null);
        }

        [Test]
        public void MarkStarted_APositiveCardDoesNotBlockTheLastThreatRule() {
            ThreatDefinition first = DirectorTestData.CreateThreat("first", 0.2f);
            ThreatDefinition trader = DirectorTestData.CreateThreat("trader", 0f, isPositive: true);
            UseThreats(first, DirectorTestData.CreateThreat("second", 0.2f), trader);
            _selector.MarkStarted(first, 0f);
            _selector.MarkStarted(trader, 0f);

            for (int i = 0; i < ROLLS; i++)
                Assert.That(Pick(), Is.EqualTo("second"));
        }

        // Every given card gets a handler that accepts.
        private void UseThreats(params ThreatDefinition[] threats) {
            DirectorTestData.Set(_configuration, "_threats", threats);
            foreach (ThreatDefinition threat in threats)
                _registry.Register(threat.Id, new FakeThreatHandler());
        }

        private string Pick(float budget = FULL_BUDGET, float maxTension = 1f, float floor = 0f, float now = 0f) =>
            _selector.TryPick(budget, maxTension, floor, 0, now, out ThreatDefinition threat) ? threat.Id : null;

        private string PickPositive(float now = 0f) =>
            _selector.TryPickPositive(0, now, out ThreatDefinition card) ? card.Id : null;
    }
}
