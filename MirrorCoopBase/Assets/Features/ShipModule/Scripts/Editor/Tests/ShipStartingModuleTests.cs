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

        [Test]
        // The crew buys its helm at the first station: the control socket starts empty and its helm comes out with Q.
        public void WhenShipPrefabLoaded_ThenTheControlSocketStartsEmptyAndItsHelmCanBeTakenOut() {
            int controlSockets = 0;
            foreach (ShipSocket socket in LoadShipSockets()) {
                if (socket.AcceptedType != ShipModuleType.Control)
                    continue;

                controlSockets++;
                Assert.IsNull(ReadStartingModule(socket), socket.name + " starts with a helm: the crew should buy one.");
                Assert.IsNotNull(socket.GetComponent<ShipUninstallInteractable>(), socket.name + " has no way to take its helm out.");
            }

            Assert.AreEqual(1, controlSockets, "The ship should have exactly one control socket.");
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
