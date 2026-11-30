namespace Features.ContractModule.Data {
    public enum ContractPoiStatus {
        None = 0,
        Closed = 1,
        Open = 2,
        Done = 3,
        // Its way is known (the hint before it named the constellation it lies toward), but the crew has not found it:
        // its platform stands, the sonar does not show it until the ship comes near.
        Hinted = 4,
        // A regular point whose card is loaded at an observatory.
        Loaded = 5
    }
}
