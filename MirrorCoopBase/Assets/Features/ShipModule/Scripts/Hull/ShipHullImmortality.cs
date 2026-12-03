namespace Features.ShipModule.Scripts.Hull {
    // Server, for testing alone: while on, hits still count (events, tension, flashes) but the hull loses no HP. Only
    // the debug window turns it on; debug damage still goes through.
    public sealed class ShipHullImmortality {
        public bool IsOn { get; private set; }

        public void Toggle() =>
            IsOn = !IsOn;
    }
}
