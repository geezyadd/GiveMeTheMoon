namespace Features.FlightFieldModule.Contracts {
    // One point of interest the next field must make room for: how far around it the field keeps free of rocks.
    public readonly struct FieldPoiRequest {
        public float ClearRadiusMeters { get; }

        public FieldPoiRequest(float clearRadiusMeters) =>
            ClearRadiusMeters = clearRadiusMeters;
    }
}
