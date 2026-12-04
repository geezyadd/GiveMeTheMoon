namespace Features.DirectorModule.Contracts {
    // The director's last sample, readable by a threat handler (to size a swarm by the crew, say).
    public interface IDirectorSignalReader {
        public bool TryRead(string signalId, out float value);
    }
}
