using System;
using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;

namespace Features.ShopModule.Scripts.Core {
    // The dive's open tier is the shop's stock; outside a dive (no progress synced) everything is on sale.
    // A run that begins again (the tier drops) forgets which new nodes were looked at.
    public sealed class ShopStock : IShopStock, IDisposable {
        private readonly IReadOnlyDiveProgressModel _progress;
        private readonly DiveProgressConfiguration _configuration;
        private readonly ShopNewStockModel _newStock;
        private int _lastTier;

        public event Action OnChanged;

        public ShopStock(IReadOnlyDiveProgressModel progress, DiveProgressConfiguration configuration,
            ShopNewStockModel newStock) {
            _progress = progress;
            _configuration = configuration;
            _newStock = newStock;
            _lastTier = OpenTier;
            _progress.OnOpenTierChanged += Refresh;
            _progress.OnAvailableChanged += Refresh;
        }

        public void Dispose() {
            _progress.OnOpenTierChanged -= Refresh;
            _progress.OnAvailableChanged -= Refresh;
        }

        public int OpenTier => _progress.IsAvailable ? _progress.OpenTier : int.MaxValue;
        public int StartTier => _configuration.StartTier;

        private void Refresh() {
            if (OpenTier < _lastTier)
                _newStock.Clear();

            _lastTier = OpenTier;
            OnChanged?.Invoke();
        }
    }
}
