namespace Features.HintModule.Contracts {
    // What a hint says; the text and the button are in HintCatalog. Prefabs and scenes store the numbers: never change
    // one, a new hint takes the next free number.
    public enum HintType {
        None = 0,
        Grab = 1,
        Sit = 2,
        MoveThrottle = 3,
        TakeOff = 4,
        MissingModule = 5,
        RouteEnded = 6,
        OpenShop = 7,
        OpenSonar = 8,
        OpenContracts = 9,
        HireCrew = 10,
        CrewFull = 11,
        NotAtStation = 12,
        SteamNotRunning = 13,
        SteamOverlayDisabled = 14,
        StartRun = 15,
        HostOnly = 16,
        ToggleTraining = 17,
        LookThrough = 18,
        Customize = 19,
        InsertCard = 20,
        NeedsCard = 21,
        Repair = 22,
        NeedsWrench = 23,
        NeedsHammer = 24,
        NeedsRadar = 25,
        NeedsTurret = 26,
        Shoot = 27,
        HoldToShoot = 28,
        HoldToDrill = 29,
        Hit = 30,
        DropOrThrow = 31
    }
}
