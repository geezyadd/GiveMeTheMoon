namespace Features.ConstellationSearchModule.Scripts.Training {
    // Server: the training course over every catalog constellation, each once, one search after another.
    public interface IConstellationTrainingService {
        public bool IsRunning { get; }

        // Starts a new course in a new order; ignored while the course runs or no search can run here.
        public void ServerStart();
        // Ends the search: the chart and the constellation on the sky fade out. Ignored while the course does not run.
        public void ServerStop();
        // Stops a running course, else starts it.
        public void ServerToggle();
    }
}
