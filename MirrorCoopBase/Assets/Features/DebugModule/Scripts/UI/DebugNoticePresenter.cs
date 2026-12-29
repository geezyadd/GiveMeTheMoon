using Features.DebugModule.Scripts.Models;
using Features.MvpModule;

namespace Features.DebugModule.Scripts.UI {
    public sealed class DebugNoticePresenter : PresenterBehaviour<DebugNoticeViewBase> {
        private readonly DebugNoticesModel _notices;

        public DebugNoticePresenter(DebugNoticesModel notices) =>
            _notices = notices;

        protected override void OnViewSet() =>
            _notices.OnShown += View.Show;

        protected override void OnDisposed() =>
            _notices.OnShown -= View.Show;
    }
}
