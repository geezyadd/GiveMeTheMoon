namespace Features.MeteorModule.Scripts.Core {
    // A planned shower: the side it comes from (unit, from the ship towards the meteors) and every meteor's shot.
    public readonly struct MeteorShowerPlan {
        public UnityEngine.Vector3 Direction { get; }
        public MeteorShot[] Shots { get; }

        public MeteorShowerPlan(UnityEngine.Vector3 direction, MeteorShot[] shots) {
            Direction = direction;
            Shots = shots;
        }
    }
}
