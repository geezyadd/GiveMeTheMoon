using System.Collections.Generic;
using Features.ContractModule.Scripts.UI.Tasks;
using Features.ShipModule.Scripts;
using NUnit.Framework;

namespace Features.ContractModule.Editor.Tests {
    // The crew's task bar: urgent repairs first, at a station what the takeoff and the contract lack, in flight the
    // contract's step and the station to reach with the route's length.
    public sealed class CrewTaskRuleTests {
        private CrewTaskRule _rule;
        private List<CrewTask> _tasks;

        [SetUp]
        public void SetUp() {
            _rule = new CrewTaskRule();
            _tasks = new List<CrewTask>();
        }

        [Test]
        public void NoShip_NoTasks() {
            _rule.Collect(new CrewTaskState(), _tasks);

            Assert.That(_tasks, Is.Empty);
        }

        [Test]
        public void EmptyShipAtStation_AsksForEnginesHelmAndContract() {
            CrewTaskState state = AtStation();

            _rule.Collect(state, _tasks);

            Assert.That(Texts(), Is.EqualTo(new[] {
                "Install the engines to take off (0/2)",
                "Install a helm to steer the ship",
                "You can take a contract at the board"
            }));
            Assert.That(_tasks.TrueForAll(task => task.Kind == CrewTaskKind.Normal));
        }

        [Test]
        public void ContractWithoutRadar_AsksForRadar() {
            CrewTaskState state = AtStation();
            state.IsContractTaken = true;

            _rule.Collect(state, _tasks);

            Assert.That(Texts(), Does.Contain("Buy a radar to find the contract points"));
            Assert.That(Texts(), Does.Not.Contain("You can take a contract at the board"));
        }

        [Test]
        public void EnginesInstalled_ShowsReadyLast() {
            CrewTaskState state = AtStation();
            state.InstalledEngines = 2;
            state.HasHelm = true;
            state.IsContractTaken = true;
            state.HasRadar = true;

            _rule.Collect(state, _tasks);

            Assert.That(_tasks.Count, Is.EqualTo(1));
            Assert.That(_tasks[0].Kind, Is.EqualTo(CrewTaskKind.Ready));
        }

        [Test]
        public void RouteEnded_SaysSoAndNothingElse() {
            CrewTaskState state = AtStation();
            state.IsRouteEnded = true;

            _rule.Collect(state, _tasks);

            Assert.That(Texts(), Is.EqualTo(new[] { "The route ends here: the ship flies no further" }));
        }

        [Test]
        public void BrokenModuleAndBreaches_AreUrgentAndFirst() {
            CrewTaskState state = InFlight();
            state.BrokenModules.Add("propeller");
            state.OpenBreaches = 2;

            _rule.Collect(state, _tasks);

            Assert.That(_tasks[0].Text, Is.EqualTo("Repair the propeller"));
            Assert.That(_tasks[0].Kind, Is.EqualTo(CrewTaskKind.Urgent));
            Assert.That(_tasks[1].Text, Is.EqualTo("Patch the hull breaches (2)"));
            Assert.That(_tasks[1].Kind, Is.EqualTo(CrewTaskKind.Urgent));
            Assert.That(_tasks[2].Kind, Is.EqualTo(CrewTaskKind.Normal));
        }

        [Test]
        public void InFlight_ShowsContractStepAndStationOfRoute() {
            CrewTaskState state = InFlight();
            state.ContractStep = "Delivery: points 1/3";
            state.RouteStations = 5;

            _rule.Collect(state, _tasks);

            Assert.That(Texts(), Is.EqualTo(new[] { "Delivery: points 1/3", "Fly to station 2 of 5" }));
        }

        [Test]
        public void InFlight_EndlessRoute_SaysItHasNoEnd() {
            _rule.Collect(InFlight(), _tasks);

            Assert.That(Texts(), Is.EqualTo(new[] { "Fly to station 2 (the route has no end)" }));
        }

        private static CrewTaskState AtStation() =>
            new CrewTaskState {
                HasShip = true,
                Phase = ShipRunPhase.Build,
                RequiredEngines = 2
            };

        private static CrewTaskState InFlight() =>
            new CrewTaskState {
                HasShip = true,
                Phase = ShipRunPhase.Cruise,
                RequiredEngines = 2,
                InstalledEngines = 2,
                StationNumber = 2
            };

        private string[] Texts() =>
            _tasks.ConvertAll(task => task.Text).ToArray();
    }
}
