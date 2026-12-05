using Features.MvpModule;

namespace Features.ConfirmDialogModule {
    public sealed class ConfirmDialogPresenter : PresenterBehaviour<ConfirmDialogViewBase> {
        private readonly IConfirmDialogService _confirmDialogService;

        public ConfirmDialogPresenter(IConfirmDialogService confirmDialogService) =>
            _confirmDialogService = confirmDialogService;

        protected override void OnViewSet() {
            ConfirmDialogRequest request = _confirmDialogService.Current;
            View.SetTexts(request.Message, request.YesLabel, request.NoLabel);
            View.OnYesClicked += OnYesClicked;
            View.OnNoClicked += OnNoClicked;
        }

        protected override void OnDisposed() {
            View.OnYesClicked -= OnYesClicked;
            View.OnNoClicked -= OnNoClicked;
        }

        private void OnYesClicked() =>
            _confirmDialogService.Answer(true);

        private void OnNoClicked() =>
            _confirmDialogService.Answer(false);
    }
}
