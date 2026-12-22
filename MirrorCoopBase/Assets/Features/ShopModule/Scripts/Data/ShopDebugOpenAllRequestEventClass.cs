using System;

namespace Features.ShopModule.Scripts.Data {
    // The shop window's test button "Open all". Only editor and development builds answer it (CrewWallet).
    public sealed class ShopDebugOpenAllRequestEventClass {
        public event Action OnOpenAllRequested;

        public void InvokeOpenAllRequested() =>
            OnOpenAllRequested?.Invoke();
    }
}
