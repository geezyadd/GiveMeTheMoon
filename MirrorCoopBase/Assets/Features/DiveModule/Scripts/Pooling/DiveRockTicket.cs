namespace Features.DiveModule.Pooling {
    // A rock remembered for longer than a frame. A rock that is gone is not destroyed but waits in the pool and comes out again as
    // another one, so its object alone does not tell whether it is still the same rock; its net id does, for it is never given
    // twice.
    public readonly struct DiveRockTicket {
        private readonly uint _netId;

        public DiveRockTicket(DiveAsteroidHealth rock) {
            Rock = rock;
            _netId = rock != null ? rock.netId : 0;
        }

        public DiveAsteroidHealth Rock { get; }
        // The same rock is still in the field, whole or not.
        public bool IsThere => _netId != 0 && Rock != null && Rock.netId == _netId;
    }
}
