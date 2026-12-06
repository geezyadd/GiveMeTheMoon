using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class ThreatWeightRuleTests {
        private const string SIGNAL = "parcel_on_board";
        private const float BASE_WEIGHT = 0.5f;
        private const float BOOST = 4f;

        [Test]
        public void Calculate_WithoutModifiers_IsTheConfiguredWeight() {
            ThreatDefinition threat = CreateThreat();

            Assert.That(ThreatWeightRule.Calculate(threat, new DirectorSignals()), Is.EqualTo(BASE_WEIGHT));
        }

        [Test]
        public void Calculate_MultipliesByTheCurveAtTheSignal() {
            ThreatDefinition threat = CreateThreat(CreateBoost());
            DirectorSignals signals = new();
            signals.Add(SIGNAL, 1f);

            Assert.That(ThreatWeightRule.Calculate(threat, signals), Is.EqualTo(BASE_WEIGHT * BOOST).Within(0.001f));
        }

        [Test]
        public void Calculate_KeepsTheWeightWhenTheSignalIsLow() {
            ThreatDefinition threat = CreateThreat(CreateBoost());
            DirectorSignals signals = new();
            signals.Add(SIGNAL, 0f);

            Assert.That(ThreatWeightRule.Calculate(threat, signals), Is.EqualTo(BASE_WEIGHT).Within(0.001f));
        }

        [Test]
        public void Calculate_AMissingSignalMultipliesByOne() {
            ThreatDefinition threat = CreateThreat(CreateBoost());

            Assert.That(ThreatWeightRule.Calculate(threat, new DirectorSignals()), Is.EqualTo(BASE_WEIGHT));
        }

        [Test]
        public void Calculate_NeverGoesBelowZero() {
            ThreatWeightModifier negative = new();
            DirectorTestData.Set(negative, "_signalId", SIGNAL);
            DirectorTestData.Set(negative, "_multiplier", AnimationCurve.Constant(0f, 1f, -2f));
            ThreatDefinition threat = CreateThreat(negative);
            DirectorSignals signals = new();
            signals.Add(SIGNAL, 1f);

            Assert.That(ThreatWeightRule.Calculate(threat, signals), Is.EqualTo(0f));
        }

        private static ThreatDefinition CreateThreat(params ThreatWeightModifier[] modifiers) {
            ThreatDefinition threat = DirectorTestData.CreateThreat("thieves", 0.3f);
            DirectorTestData.Set(threat, "_weight", BASE_WEIGHT);
            DirectorTestData.Set(threat, "_weightModifiers", modifiers);
            return threat;
        }

        private static ThreatWeightModifier CreateBoost() {
            ThreatWeightModifier modifier = new();
            DirectorTestData.Set(modifier, "_signalId", SIGNAL);
            DirectorTestData.Set(modifier, "_multiplier", AnimationCurve.Linear(0f, 1f, 1f, BOOST));
            return modifier;
        }
    }
}
