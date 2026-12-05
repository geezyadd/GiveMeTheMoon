using Features.ConfirmDialogModule;
using Features.MvpModule;
using UnityEngine;

namespace Features.MenuModule.Scripts {
    // Exit asks "Are you sure?"; Yes quits the game (in the editor it stops Play mode).
    public sealed class MenuExitPresenter : PresenterBehaviour<MenuExitViewBase> {
        private const string CONFIRM_MESSAGE = "Quit the game?";

        private readonly IConfirmDialogService _confirmDialog;

        public MenuExitPresenter(IConfirmDialogService confirmDialog) =>
            _confirmDialog = confirmDialog;

        protected override void OnViewSet() =>
            View.OnExitClicked += OnExitClicked;

        protected override void OnDisposed() =>
            View.OnExitClicked -= OnExitClicked;

        private void OnExitClicked() =>
            _confirmDialog.Show(new ConfirmDialogRequest(CONFIRM_MESSAGE, Quit));

        private static void Quit() {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
