using System;
using Features.ConstellationModule.Data.Generated;

namespace Features.ContractModule.Editor.Tests {
    // The synced sky as a peer reads it: only what it shows now.
    public sealed class FakeSkyModel : IReadOnlyConstellationSkyModel {
        public string ConstellationId { get; set; }
        public double RevealStartTime => 0d;
        public double ChangeTime => 0d;
        public bool IsAvailable => true;

        public event Action OnConstellationIdChanged { add { } remove { } }
        public event Action OnRevealStartTimeChanged { add { } remove { } }
        public event Action OnChangeTimeChanged { add { } remove { } }
        public event Action OnChanged { add { } remove { } }
        public event Action OnAvailableChanged { add { } remove { } }
    }
}
