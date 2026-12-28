namespace Features.PlaneModule {
    // The wings a plane has lost and how worn the others are, and on which ride: the next plane is whole again.
    public struct PlaneWingLoss {
        public byte Ride;
        public PlaneWingSides Lost;
        // 0: whole, 255: about to come off.
        public byte LeftWear;
        public byte RightWear;
        // With a wing lost: the network time when the plane blows up by itself, its pilot still in it.
        public double BurstTime;
    }
}
