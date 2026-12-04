namespace Features.DirectorModule.Contracts {
    // A module's view of the run for the director: it reports its numbers every sample (server).
    public interface IDirectorSensor {
        public void Sample(IDirectorSignalWriter writer);
    }
}
