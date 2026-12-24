using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // The crew's experience opened new stock in the shop: every player reads in the middle of the screen what is new. The tier a run
    // starts with, or the one a late joiner finds, says nothing.
    public sealed class DiveStockNoticePresenter : PresenterBehaviour<DiveStockNoticeViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;
        private readonly IDiveStockNews _news;

        private int _shownTier = -1;

        public DiveStockNoticePresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration,
            IDiveStockNews news) {
            _news = news;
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

            bool isNew = _shownTier >= _configuration.StartTier && _model.OpenTier > _shownTier && _model.OpenTier < int.MaxValue;
            int before = _shownTier;
            _shownTier = _model.OpenTier;
            if (isNew)
                Show(before);
        }

        private void Show(int before) {
            string names = DiveStockNewsText.Of(_news.NamesOpened(before, _model.OpenTier), _configuration.NoticeMostNames);
            View.Show(_configuration.NoticeTitle, string.Format(_configuration.NoticeSubtitle, names),
                _configuration.NoticeSeconds);
        }
    }
}
