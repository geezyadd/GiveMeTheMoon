using System;
using System.Collections.Generic;
using Features.DirectorModule.Contracts;

namespace Features.DirectorModule.Scripts.Core {
    public sealed class ThreatRegistry : IThreatRegistry {
        private readonly Dictionary<string, IThreatHandler> _handlers = new();

        public IDisposable Register(string threatId, IThreatHandler handler) {
            _handlers[threatId] = handler;
            return new RegistryHandle(() => {
                if (_handlers.TryGetValue(threatId, out IThreatHandler current) && current == handler)
                    _handlers.Remove(threatId);
            });
        }

        public bool TryGet(string threatId, out IThreatHandler handler) =>
            _handlers.TryGetValue(threatId, out handler);
    }
}
