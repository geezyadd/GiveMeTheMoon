using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.ShipModule.Scripts.Editor.Tests {
    public sealed class ShipStartingModuleTests {
        // ShipPlatform.prefab, the ship every run starts with.
        private const string SHIP_PREFAB_GUID = "d5f9b02c3e4a51b6c7d8e9f0a1b2c3d4";
        private const string STARTING_MODULE_FIELD = "_startingModule";
        private const string MODULE_ID = "starting-module";
        private const int LOOP_INDEX = 0;
        private const string PROPELLER_ID = "propeller";
        private const string RUSTY_HELM_ID = "helm_rusty";

        [Test]
        // The base ship: one propeller and the rusty helm; the turret and the radar are bought. Modules are never
        // installed or taken out by hand: a purchase installs them.
        public void WhenShipPrefabLoaded_ThenItStartsWithOnePropellerAndTheRustyHelmOnly() {
            int engines = 0;
            int controls = 0;
            foreach (ShipSocket socket in LoadShipSockets()) {
                ModuleDefinition start = ReadStartingModule(socket);
                if (socket.AcceptedType == ShipModuleType.Engine) {
                    engines++;
                    Assert.AreEqual(PROPELLER_ID, start != null ? start.Id : null, socket.name + " should start with a propeller.");
                } else if (socket.AcceptedType == ShipModuleType.Control) {
                    controls++;
                    Assert.AreEqual(RUSTY_HELM_ID, start != null ? start.Id : null, socket.name + " should start with the rusty helm.");
                } else {
                    Assert.IsNull(start, socket.name + " starts with a module: the crew should buy it.");
                }

                Assert.IsNull(socket.GetComponent<ShipInstallInteractable>(), socket.name + " still installs by hand.");
                Assert.IsNull(socket.GetComponent<ShipUninstallInteractable>(), socket.name + " still takes modules out by hand.");
            }

            Assert.AreEqual(1, engines, "The ship should have exactly one engine socket.");
            Assert.AreEqual(1, controls, "The ship should have exactly one control socket.");
        }

        [Test]
        public void WhenSocketHasAStartingModule_ThenTheResetInstallsIt() {
            ShipSocketState state = new ShipSocketRule(ShipModuleType.Control, LOOP_INDEX, MODULE_ID).CreateResetState();

            Assert.IsTrue(state.Occupied, "The reset left the socket empty.");
            Assert.AreEqual(MODULE_ID, state.ModuleId);
            Assert.IsTrue(string.IsNullOrEmpty(state.OccupantKey), "The reset kept a seated rider.");
        }

        [Test]
        public void WhenSocketHasNoStartingModule_ThenTheResetEmptiesIt() =>
            Assert.AreEqual(default(ShipSocketState), new ShipSocketRule(ShipModuleType.Engine, LOOP_INDEX, null).CreateResetState());

        [Test]
        public void WhenStartingModuleIsNotRemovable_ThenItCannotBeUninstalledInBuild() {
            ShipSocketRule rule = new ShipSocketRule(ShipModuleType.Control, LOOP_INDEX, MODULE_ID);

            Assert.IsFalse(rule.CanUninstall(rule.CreateResetState().Occupied, false, new ShipSocketRunState(LOOP_INDEX, ShipRunPhase.Build)));
        }

        private static ShipSocket[] LoadShipSockets() {
            GameObject ship = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(SHIP_PREFAB_GUID));
            Assert.IsNotNull(ship, "The ship prefab was not found.");
            return ship.GetComponentsInChildren<ShipSocket>(true);
        }

        private static ModuleDefinition ReadStartingModule(ShipSocket socket) =>
            (ModuleDefinition)new SerializedObject(socket).FindProperty(STARTING_MODULE_FIELD).objectReferenceValue;
    }
}
