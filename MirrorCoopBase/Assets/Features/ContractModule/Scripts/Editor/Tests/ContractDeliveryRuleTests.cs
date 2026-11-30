using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // When a parcel on a receiver settles its contract: only the active, unsettled contract, at its own target, at a
    // station after the flight it was taken for.
    public sealed class ContractDeliveryRuleTests {
        private const int TAKEN_LOOP = 2;
        private const int NEXT_LOOP = 3;

        private StationReceiverDeliveryTargetDefinition _target;
        private StationReceiverDeliveryTargetDefinition _otherTarget;

        [SetUp]
        public void SetUp() {
            _target = ScriptableObject.CreateInstance<StationReceiverDeliveryTargetDefinition>();
            _otherTarget = ScriptableObject.CreateInstance<StationReceiverDeliveryTargetDefinition>();
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(_target);
            Object.DestroyImmediate(_otherTarget);
        }

        [TestCase(ContractParcelState.NotTaken)]
        [TestCase(ContractParcelState.OnBoard)]
        public void AParcelOfTheContractAtItsTargetAtTheNextStationIsDelivered(ContractParcelState state) =>
            Assert.IsTrue(Can(true, state, _target, true, NEXT_LOOP));

        [Test]
        public void NoContractOrASettledOneIsNotDelivered() {
            Assert.IsFalse(Can(false, ContractParcelState.OnBoard, _target, true, NEXT_LOOP));
            Assert.IsFalse(Can(true, ContractParcelState.Delivered, _target, true, NEXT_LOOP));
            Assert.IsFalse(Can(true, ContractParcelState.Lost, _target, true, NEXT_LOOP));
        }

        [Test]
        public void AnotherTargetIsNotTheContracts() =>
            Assert.IsFalse(Can(true, ContractParcelState.OnBoard, _otherTarget, true, NEXT_LOOP));

        [Test]
        public void TheStationTheContractWasTakenAtOrAFlightDoNotCount() {
            Assert.IsFalse(Can(true, ContractParcelState.OnBoard, _target, true, TAKEN_LOOP));
            Assert.IsFalse(Can(true, ContractParcelState.OnBoard, _target, false, NEXT_LOOP));
        }

        private bool Can(bool hasContract, ContractParcelState state, DeliveryTargetDefinition receiverTarget, bool isAtStation, int runLoop) =>
            ContractDeliveryRule.CanDeliver(hasContract, state, _target, receiverTarget, isAtStation, runLoop, TAKEN_LOOP);
    }
}
