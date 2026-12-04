using System.Collections.Generic;
using Features.DirectorModule.Contracts;

namespace Features.DirectorModule.Scripts.Core {
    // Server: the last sample of every sensor, by signal id. Bound in DataInstaller.
    public sealed class DirectorSignals : IDirectorSignalWriter, IDirectorSignalReader {
        private readonly Dictionary<string, float> _values = new();
        private readonly List<float> _weapons = new();

        public IReadOnlyDictionary<string, float> Values => _values;
        public IReadOnlyList<float> Weapons => _weapons;

        public void Add(string signalId, float value) {
            _values.TryGetValue(signalId, out float current);
            _values[signalId] = current + value;
        }

        public void AddWeapon(float damagePerSecond) {
            if (damagePerSecond > 0f)
                _weapons.Add(damagePerSecond);
        }

        public bool TryRead(string signalId, out float value) =>
            _values.TryGetValue(signalId, out value);

        public float Read(string signalId, float fallback = 0f) =>
            _values.TryGetValue(signalId, out float value) ? value : fallback;

        internal void Clear() {
            _values.Clear();
            _weapons.Clear();
        }

        internal void Set(string signalId, float value) =>
            _values[signalId] = value;
    }
}
