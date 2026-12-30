namespace Features.DiveModule.Continuation {
    // The server's: the run that starts goes on from a saved one. Then there is no opening, the crew is at the shop and the
    // field is the saved one. Set while the scene is injected, before anything in it runs.
    public sealed class DiveContinuationModel {
        // Null in a new run.
        public DiveSavedField Field { get; set; }

        public bool IsContinued => Field != null;
    }
}
