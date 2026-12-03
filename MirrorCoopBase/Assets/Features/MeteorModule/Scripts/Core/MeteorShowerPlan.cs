namespace Features.MeteorModule.Scripts.Core {
    // A planned shower: the direction it comes from (unit, from the ship towards the meteors), when its warning
    // starts and every meteor.
    public readonly struct MeteorShowerPlan {
        public UnityEngine.Vector3 Direction { get; }
        public double WarningTime { get; }
        public MeteorLaunch[] Meteors { get; }

        public MeteorShowerPlan(UnityEngine.Vector3 direction, double warningTime, MeteorLaunch[] meteors) {
            Direction = direction;
            WarningTime = warningTime;
            Meteors = meteors;
        }
    }
}
