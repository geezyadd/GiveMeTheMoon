using Features.HintModule.Contracts;
using NUnit.Framework;

namespace Features.HintModule.Editor.Tests {
    public sealed class FlightHintModelTests {
        private static readonly HintType[] OWN = { HintType.AbilityCancel };
        private static readonly HintType[] VEHICLE = { HintType.AbilityThrow };
        private static readonly HintType[] AIMING = { HintType.AbilityThrow, HintType.AbilityCancel };
        private static readonly HintType[] NONE = { };

        [Test]
        public void AimingComesBeforeTheVehicleAndTheOwnHints() {
            FlightHintModel model = new();
            model.SetHints(OWN);
            model.SetVehicleHints(VEHICLE);
            model.SetAimingHints(AIMING);

            Assert.AreSame(AIMING, model.Hints);
            model.SetAimingHints(NONE);
            Assert.AreSame(VEHICLE, model.Hints);
            model.SetVehicleHints(NONE);
            Assert.AreSame(OWN, model.Hints);
        }
    }
}
