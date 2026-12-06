using System;

namespace Features.ShopModule.Scripts.Data {
    // The local player asks to sell the module installed in the socket.
    public sealed class ShopSaleRequestEventClass {
        public event Action<string> OnSaleRequested;

        public void InvokeSaleRequested(string socketId) =>
            OnSaleRequested?.Invoke(socketId);
    }
}
