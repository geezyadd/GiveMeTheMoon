using System.Collections.Generic;
using Features.ShipModule.Scripts;

namespace Features.ContractModule.Scripts.UI.Tasks {
    // What the task bar needs to know about the ship, the route and the contract at one moment.
    public sealed class CrewTaskState {
        public bool HasShip { get; set; }
        public ShipRunPhase Phase { get; set; }
        public bool IsRouteEnded { get; set; }
        // The route's station count; 0 = the route has no end.
        public int RouteStations { get; set; }
        // The number of the station the ship is at (at a station) or flies to (in flight), from 1.
        public int StationNumber { get; set; }
        public int RequiredEngines { get; set; }
        public int InstalledEngines { get; set; }
        public bool HasHelm { get; set; }
        public bool HasRadar { get; set; }
        public bool IsContractTaken { get; set; }
        // The contract's current step ("Delivery: points 1/3"); empty while it has none to show.
        public string ContractStep { get; set; } = string.Empty;
        public int OpenBreaches { get; set; }
        public List<string> BrokenModules { get; } = new List<string>();
    }
}
