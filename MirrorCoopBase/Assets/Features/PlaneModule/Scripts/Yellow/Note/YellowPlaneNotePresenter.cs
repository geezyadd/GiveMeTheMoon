using Features.MvpModule;

namespace Features.PlaneModule.Yellow.Note {
    public sealed class YellowPlaneNotePresenter : PresenterBehaviour<YellowPlaneNoteViewBase> {
        private readonly YellowPlaneNoteWindowModel _window;

        public YellowPlaneNotePresenter(YellowPlaneNoteWindowModel window) =>
            _window = window;

        protected override void OnViewSet() =>
            View.OnCloseClicked += _window.Close;

        protected override void OnDisposed() =>
            View.OnCloseClicked -= _window.Close;
    }
}
