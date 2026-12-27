namespace Features.PlaneModule {
    // The wings a plane has lost, and on which ride: the next plane is whole again.
    public struct PlaneWingLoss {
        public byte Ride;
        public PlaneWingSides Lost;
    }
}
