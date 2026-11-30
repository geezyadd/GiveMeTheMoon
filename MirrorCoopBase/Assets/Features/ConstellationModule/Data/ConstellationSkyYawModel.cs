namespace Features.ConstellationModule.Data {
    // Local, every peer: how far the whole sky (the painted skybox and the highlighted constellations together) is
    // turned around the vertical axis, degrees, as Quaternion.Euler(0, yaw, 0) turns a direction. 0: the sky as painted.
    // Whoever guides the crew by the sky (a contract's next point) sets it; ConstellationSkyYawSystem applies it.
    public sealed class ConstellationSkyYawModel {
        public float YawDegrees { get; private set; }

        public void SetYaw(float yawDegrees) =>
            YawDegrees = yawDegrees;
    }
}
