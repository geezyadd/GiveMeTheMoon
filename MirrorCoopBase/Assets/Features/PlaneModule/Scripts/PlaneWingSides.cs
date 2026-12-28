using System;

namespace Features.PlaneModule {
    [Flags]
    public enum PlaneWingSides : byte {
        None = 0,
        Left = 1,
        Right = 2,
        Both = Left | Right
    }
}
