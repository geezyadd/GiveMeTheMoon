namespace Features.DirectorModule.Contracts {
    // What a sensor reports in one sample. Values of one signal from several sensors add up.
    public interface IDirectorSignalWriter {
        public void Add(string signalId, float value);
        // One weapon the crew can fire, as damage per second; the director counts only as many weapons as there are
        // living players on board (one person fires one weapon at a time), the strongest first.
        public void AddWeapon(float damagePerSecond);
    }
}
