using Features.BehaviourTreeModule;

namespace Features.DroneModule.Drill {
    // A drill drone: takes the nearest rock it may and drills it to pieces, else hangs about home.
    public sealed class DrillDroneTree : BtTree {
        private readonly DrillDroneBrain _brain;

        public DrillDroneTree(DrillDroneBrain brain) =>
            _brain = brain;

        protected override BtNode Describe(BtBuilder builder) =>
            builder
                .Priority("Root")
                    .Sequence("Drill a rock")
                        .Do("Pick a rock", _brain.PickRock)
                        .Do("Fly to it", _brain.FlyToRock)
                        .Do("Drill it", _brain.DrillRock)
                    .End()
                    .Do("Hang about home", _brain.Idle)
                .End()
                .Build();
    }
}
