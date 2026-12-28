using System;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.PlaneModule {
    // One of the planes a player can have, as data: what buys it, how it looks and flies, what it takes and what it carries.
    [Serializable]
    public sealed class PlaneModel {
        [Tooltip("The upgrade that buys it: above 0 the player has it.")]
        [SerializeField] private UpgradeDefinition _upgrade;
        [SerializeField] private PlaneVehicle _vehiclePrefab;
        [SerializeField] private PlaneFlightSettings _flight = new();
        [Tooltip("What each wing takes before it breaks off (Wing Damage Per Metre of every rock it goes through).")]
        [SerializeField, Min(1f)] private float _wingHealth = 100f;
        [Tooltip("The rockets the player has bought hang under its wings; off: it has the machine gun alone.")]
        [SerializeField] private bool _hasRockets = true;
        [SerializeField] private PlaneRamSettings _ram = new();
        [SerializeField] private PlaneExitShotPlace _exitShot = new();

        public UpgradeDefinition Upgrade => _upgrade;
        public PlaneVehicle VehiclePrefab => _vehiclePrefab;
        public PlaneFlightSettings Flight => _flight;
        public float WingHealth => _wingHealth;
        public bool HasRockets => _hasRockets;
        public PlaneRamSettings Ram => _ram;
        public PlaneExitShotPlace ExitShot => _exitShot;
    }
}
