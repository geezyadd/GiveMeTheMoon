using System;
using System.Globalization;
using Features.ConfirmDialogModule;
using Features.MvpModule;
using Features.RunSaveModule.Data;

namespace Features.MenuModule.Scripts.RunSlots {
    public sealed class RunSlotsPresenter : PresenterBehaviour<RunSlotsViewBase> {
        private readonly RunSaveSlots _slots;
        private readonly RunSaveSession _session;
        private readonly RunSlotsWindowModel _window;
        private readonly IConfirmDialogService _confirmDialog;

        public RunSlotsPresenter(RunSaveSlots slots, RunSaveSession session, RunSlotsWindowModel window,
            IConfirmDialogService confirmDialog) {
            _slots = slots;
            _session = session;
            _window = window;
            _confirmDialog = confirmDialog;
        }

        protected override void OnViewSet() {
            for (int slot = 0; slot < View.SlotCount; slot++)
                Show(slot);

            View.OnContinueClicked += OnContinueClicked;
            View.OnNewClicked += OnNewClicked;
            View.OnBackClicked += _window.Close;
        }

        protected override void OnDisposed() {
            View.OnContinueClicked -= OnContinueClicked;
            View.OnNewClicked -= OnNewClicked;
            View.OnBackClicked -= _window.Close;
        }

        private void OnContinueClicked(int slot) {
            _session.Continue(slot);
            _window.Choose();
        }

        private void OnNewClicked(int slot) {
            if (_slots.TryGetSummary(slot, out _) == false) {
                StartNew(slot);
                return;
            }

            _confirmDialog.Show(new ConfirmDialogRequest($"Overwrite slot {slot + 1} with a new game?",
                () => StartNew(slot)));
        }

        private void StartNew(int slot) {
            _session.StartNew(slot);
            _window.Choose();
        }

        private void Show(int slot) {
            string title = $"Slot {slot + 1}";
            View.Show(slot, _slots.TryGetSummary(slot, out RunSaveSummary summary)
                ? new RunSlotRow(title, Describe(summary), true)
                : new RunSlotRow(title, "Empty", false));
        }

        private static string Describe(RunSaveSummary summary) {
            DateTime savedAt = DateTimeOffset.FromUnixTimeSeconds(summary.SavedAtUnixSeconds).LocalDateTime;
            TimeSpan played = TimeSpan.FromSeconds(summary.PlayedSeconds);
            string players = summary.PlayerCount == 1 ? "1 player" : $"{summary.PlayerCount} players";
            return string.Format(CultureInfo.InvariantCulture, "{0:dd.MM HH:mm}   |   played {1}:{2:00}   |   ${3:#,0}   |   {4}",
                savedAt, (int)played.TotalHours, played.Minutes, summary.Balance, players);
        }
    }
}
