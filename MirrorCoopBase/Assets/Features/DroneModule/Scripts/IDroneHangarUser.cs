namespace Features.DroneModule {
    // A drone's brain host, given the hangar before the drone is spawned.
    public interface IDroneHangarUser {
        public void ServerSetHangar(DroneHangar hangar);
    }
}
