namespace Features.PlaneModule {
    // When a ride is over and when the next one may be called, on the server's clock.
    public static class PlaneRideRule {
        // The time of the flight counts from the cabin, not from the key.
        public static double TimeUpAt(PlaneRide ride, float boardingSeconds) =>
            ride.StartTime + boardingSeconds + ride.FlightSeconds;

        // A player who has not flown yet may call it at once.
        public static double ReadyAt(PlaneRide ride, float cooldownSeconds) =>
            ride.EndTime > 0d ? ride.EndTime + cooldownSeconds : 0d;
    }
}
