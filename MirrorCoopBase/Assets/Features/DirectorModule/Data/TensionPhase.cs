namespace Features.DirectorModule.Data {
    // The director's pacing, round and round while the ship cruises: calm (no threats) -> build-up (threats raise the
    // tension) -> peak (the heaviest threats) -> relief (no new threats until the tension falls) -> calm...
    public enum TensionPhase {
        Calm = 0,
        BuildUp = 1,
        Peak = 2,
        Relief = 3
    }
}
