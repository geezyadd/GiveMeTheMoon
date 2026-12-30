using System.Collections.Generic;
using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // The crew's experience or a blueprint they found opened new stock in the shop: every player reads in the middle of the screen what is new, a new level even when it brought nothing. The tier a run
    // starts with, or the one a late joiner finds, says nothing.
    public sealed class DiveStockNoticePresenter : PresenterBehaviour<DiveStockNoticeViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;
        private readonly IDiveStockNews _news;

        private int _shownTier = -1;
        private int _shownBlueprints = -1;

        public DiveStockNoticePresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration,
            IDiveStockNews news) {
            _news = news;
            _model = model;
            _configuration = configuration;
        }

        protected override void OnViewSet() {
            _model.OnOpenTierChanged += OnTierChanged;
            _model.OnBlueprintsChanged += OnBlueprintsChanged;
            _model.OnAvailableChanged += Remember;
            Remember();
        }

        protected override void OnDisposed() {
            _model.OnOpenTierChanged -= OnTierChanged;
            _model.OnBlueprintsChanged -= OnBlueprintsChanged;
            _model.OnAvailableChanged -= Remember;
        }

        private void Remember() {
            _shownTier = _model.IsAvailable ? _model.OpenTier : -1;
            _shownBlueprints = _model.IsAvailable ? _model.Blueprints : -1;
        }

        private void OnTierChanged() {
            if (_model.IsAvailable == false)
                return;

            bool isNew = _shownTier >= _configuration.StartTier && _model.OpenTier > _shownTier && _model.OpenTier < int.MaxValue;
            int before = _shownTier;
            _shownTier = _model.OpenTier;
            if (isNew)
                Show(_configuration.LevelTitle, _news.NamesOpened(new DiveStock(before, _model.Blueprints),
                    new DiveStock(_model.OpenTier, _model.Blueprints)));
        }

        private void OnBlueprintsChanged() {
            if (_model.IsAvailable == false)
                return;

            int before = _shownBlueprints;
            _shownBlueprints = _model.Blueprints;
            if (before >= 0 && _model.Blueprints > before && _model.Blueprints < int.MaxValue)
                ShowBlueprint(_news.NamesOpened(new DiveStock(_model.OpenTier, before), new DiveStock(_model.OpenTier, _model.Blueprints)));
        }

        private void ShowBlueprint(IReadOnlyList<string> opened) {
            if (opened.Count > 0)
                Show(_configuration.NoticeTitle, opened);
        }

        private void Show(string title, IReadOnlyList<string> opened) {
            string subtitle = opened.Count > 0
                ? string.Format(_configuration.NoticeSubtitle, DiveStockNewsText.Of(opened, _configuration.NoticeMostNames))
                : string.Empty;
            View.Show(title, subtitle, _configuration.NoticeSeconds);
        }
    }
}
