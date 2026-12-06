using System.Collections.Generic;
using Features.ShipModule.Scripts;

namespace Features.ContractModule.Scripts.UI.Tasks {
    // The crew's tasks for the moment: first what is broken now (urgent), then at a station what is missing for the
    // takeoff and the contract, in flight the contract's step and the station to reach.
    public sealed class CrewTaskRule : ICrewTaskRule {
        private const string REPAIR_FORMAT = "Repair the {0}";
        private const string BREACH_ONE = "Patch the hull breach";
        private const string BREACH_FORMAT = "Patch the hull breaches ({0})";
        private const string ROUTE_ENDED = "The route ends here: the ship flies no further";
        private const string ENGINES_FORMAT = "Install the engines to take off ({0}/{1})";
        private const string HELM = "Install a helm to steer the ship";
        private const string TAKE_CONTRACT = "You can take a contract at the board";
        private const string RADAR = "Buy a radar to find the contract points";
        private const string READY = "Ready: push the throttle past the launch mark";
        private const string FLY_FORMAT = "Fly to station {0} of {1}";
        private const string FLY_ENDLESS_FORMAT = "Fly to station {0} (the route has no end)";

        public void Collect(CrewTaskState state, List<CrewTask> results) {
            results.Clear();
            if (state.HasShip == false || state.Phase == ShipRunPhase.Wreck)
                return;

            CollectUrgent(state, results);
            if (state.Phase == ShipRunPhase.Build)
                CollectAtStation(state, results);
            else
                CollectInFlight(state, results);
        }

        private static void CollectUrgent(CrewTaskState state, List<CrewTask> results) {
            foreach (string module in state.BrokenModules)
                results.Add(new CrewTask(string.Format(REPAIR_FORMAT, module), CrewTaskKind.Urgent));

            if (state.OpenBreaches == 1)
                results.Add(new CrewTask(BREACH_ONE, CrewTaskKind.Urgent));
            else if (state.OpenBreaches > 1)
                results.Add(new CrewTask(string.Format(BREACH_FORMAT, state.OpenBreaches), CrewTaskKind.Urgent));
        }

        private static void CollectAtStation(CrewTaskState state, List<CrewTask> results) {
            if (state.IsRouteEnded) {
                results.Add(new CrewTask(ROUTE_ENDED, CrewTaskKind.Normal));
                return;
            }

            bool hasEngines = state.InstalledEngines >= state.RequiredEngines;
            if (hasEngines == false)
                results.Add(new CrewTask(string.Format(ENGINES_FORMAT, state.InstalledEngines, state.RequiredEngines), CrewTaskKind.Normal));
            if (state.HasHelm == false)
                results.Add(new CrewTask(HELM, CrewTaskKind.Normal));
            if (state.IsContractTaken == false)
                results.Add(new CrewTask(TAKE_CONTRACT, CrewTaskKind.Normal));
            else if (state.HasRadar == false)
                results.Add(new CrewTask(RADAR, CrewTaskKind.Normal));
            if (hasEngines)
                results.Add(new CrewTask(READY, CrewTaskKind.Ready));
        }

        private static void CollectInFlight(CrewTaskState state, List<CrewTask> results) {
            if (string.IsNullOrEmpty(state.ContractStep) == false)
                results.Add(new CrewTask(state.ContractStep, CrewTaskKind.Normal));

            string fly = state.RouteStations > 0
                ? string.Format(FLY_FORMAT, state.StationNumber, state.RouteStations)
                : string.Format(FLY_ENDLESS_FORMAT, state.StationNumber);
            results.Add(new CrewTask(fly, CrewTaskKind.Normal));
        }
    }
}
