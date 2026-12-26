namespace Features.CharacterMovableModule.Scripts.Landing {
    // What a landed body does with the speed it came in at.
    public enum FloorLandingEnd {
        // Hardly any: it gives in at the knees and stands.
        Stand = 0,
        // Some: it runs it out.
        Run = 1,
        // A lot: it slides on over the floor, then gets up and runs out the rest.
        Slide = 2
    }
}
