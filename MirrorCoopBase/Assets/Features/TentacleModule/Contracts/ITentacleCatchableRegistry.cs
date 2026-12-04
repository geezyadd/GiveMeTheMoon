namespace Features.TentacleModule.Contracts {
    // The bodies on this peer a grabber tentacle can catch. A body adds itself while it is on; its part list must not
    // change while it is listed.
    public interface ITentacleCatchableRegistry {
        public void Add(ITentacleCatchable catchable);
        public void Remove(ITentacleCatchable catchable);
    }
}
