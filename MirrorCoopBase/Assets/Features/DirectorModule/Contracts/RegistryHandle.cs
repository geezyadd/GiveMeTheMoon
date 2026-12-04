using System;

namespace Features.DirectorModule.Contracts {
    // Disposing it runs the given removal once.
    public sealed class RegistryHandle : IDisposable {
        private Action _remove;

        public RegistryHandle(Action remove) =>
            _remove = remove;

        public void Dispose() {
            _remove?.Invoke();
            _remove = null;
        }
    }
}
