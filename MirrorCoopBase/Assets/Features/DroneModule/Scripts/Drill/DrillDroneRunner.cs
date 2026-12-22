using Features.BehaviourTreeModule.Network;

namespace Features.DroneModule.Drill {
    public sealed class DrillDroneRunner : NetworkBtTreeRunner<DrillDroneTree>, IDroneHangarUser {
        private DroneHangar _hangar;

        public void ServerSetHangar(DroneHangar hangar) =>
            _hangar = hangar;

        protected override object[] TreeArguments() =>
            new object[] { new DrillDroneBrain(GetComponent<DiveDrone>(), _hangar) };
    }
}
