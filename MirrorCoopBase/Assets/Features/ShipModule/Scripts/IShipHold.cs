namespace Features.ShipModule.Scripts {
    // Server: something holding the flying ship in place (a tentacle). While held the engines push nothing: the cruise
    // speed brakes to 0 at the holder's rate. The helm still turns the ship, at most maxTurnDegrees either way from the
    // heading it had when the hold began (0: no limit), and knockbacks still move it.
    public interface IShipHold {
        public bool IsHeld { get; }
        public void Hold(float brakeAcceleration, float maxTurnDegrees);
        public void Release();
    }
}
