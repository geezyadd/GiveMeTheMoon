namespace Features.FlightFieldModule.Contracts {
    // One point of interest the next field must make room for: how far around it the field keeps free of rocks, and
    // whether it is one of those kept in different parts of the field (its stretch of the way is not random).
    public readonly struct FieldPoiRequest {
        public float ClearRadiusMeters { get; }
        public bool IsSpread { get; }

        public FieldPoiRequest(float clearRadiusMeters, bool isSpread = false) {
            ClearRadiusMeters = clearRadiusMeters;
            IsSpread = isSpread;
        }
    }
}
