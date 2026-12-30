#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;

namespace Features.ShopModule.Scripts.Data {
    public sealed class ShopDebugOpenAllRequestEventClass {
        public event Action OnOpenAllRequested;

        public void InvokeOpenAllRequested() =>
            OnOpenAllRequested?.Invoke();
    }
}
#endif
