using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // A new rock tier opened new stock in the shop: every player reads it in the middle of the screen. The tier a run
    // starts with, or the one a late joiner finds, says nothing.
    public sealed class DiveStockNoticePresenter : PresenterBehaviour<DiveStockNoticeViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;

        private int _shownTier = -1;

        public DiveStockNoticePresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration) {
            _model = model;
            _configuration = configuration;
        }

        protected override void OnViewSet() {
            _model.OnOpenTierChanged += OnTierChanged;
            _model.OnAvailableChanged += Remember;
            Remember();
        }

        protected override void OnDisposed() {
            _model.OnOpenTierChanged -= OnTierChanged;
            _model.OnAvailableChanged -= Remember;
        }

        private void Remember() =>
            _shownTier = _model.IsAvailable ? _model.OpenTier : -1;

        private void OnTierChanged() {
            if (_model.IsAvailable == false)
                return;

            bool isNew = _shownTier >= _configuration.StartTier && _model.OpenTier > _shownTier;
            _shownTier = _model.OpenTier;
            if (isNew)
                View.Show(_configuration.NoticeTitle, _configuration.NoticeSubtitle, _configuration.NoticeSeconds);
        }
    }
}
