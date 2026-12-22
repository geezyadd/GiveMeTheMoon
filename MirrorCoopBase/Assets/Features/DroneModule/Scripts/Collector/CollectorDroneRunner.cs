using Features.BehaviourTreeModule.Network;

namespace Features.DroneModule.Collector {
    public sealed class CollectorDroneRunner : NetworkBtTreeRunner<CollectorDroneTree>, IDroneHangarUser {
        private DroneHangar _hangar;

        public void ServerSetHangar(DroneHangar hangar) =>
            _hangar = hangar;

        protected override object[] TreeArguments() =>
            new object[] { new CollectorDroneBrain(GetComponent<DiveDrone>(), _hangar) };
    }
}
