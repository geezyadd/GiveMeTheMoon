using Features.BehaviourTreeModule;

namespace Features.DroneModule.Collector {
    // A collector drone: sells what it carries first, else fetches the nearest loose crystals, else hangs about home.
    public sealed class CollectorDroneTree : BtTree {
        private readonly CollectorDroneBrain _brain;

        public CollectorDroneTree(CollectorDroneBrain brain) =>
            _brain = brain;

        protected override BtNode Describe(BtBuilder builder) =>
            builder
                .Priority("Root")
                    .Guard("Carries crystals", _brain.IsCarrying).Do("Sell them", _brain.Sell)
                    .Sequence("Fetch crystals")
                        .Do("Pick a drop", _brain.PickDrop)
                        .Do("Fly to it", _brain.FlyToDrop)
                        .Do("Take it", _brain.TakeDrop)
                    .End()
                    .Do("Hang about home", _brain.Idle)
                .End()
                .Build();
    }
}
