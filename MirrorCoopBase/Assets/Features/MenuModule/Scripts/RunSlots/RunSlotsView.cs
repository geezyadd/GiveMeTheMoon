using System;
using UnityEngine;
using UnityEngine.UI;

namespace Features.MenuModule.Scripts.RunSlots {
    public sealed class RunSlotsView : RunSlotsViewBase {
        [Tooltip("One per slot: there are as many slots as rows.")]
        [SerializeField] private RunSlotRowView[] _rows = Array.Empty<RunSlotRowView>();
        [SerializeField] private Button _backButton;

        public override int SlotCount => _rows.Length;

        private void Awake() {
            for (int i = 0; i < _rows.Length; i++) {
                int slot = i;
                _rows[i].ContinueClicked += () => OnContinueClicked?.Invoke(slot);
                _rows[i].NewClicked += () => OnNewClicked?.Invoke(slot);
            }
        }

        protected override void OnEnable() {
            base.OnEnable();
            _backButton.onClick.AddListener(InvokeBack);
        }

        protected override void OnDisable() {
            _backButton.onClick.RemoveListener(InvokeBack);
            base.OnDisable();
        }

        public override void Show(int slot, RunSlotRow row) =>
            _rows[slot].Show(row);

        private void InvokeBack() =>
            OnBackClicked?.Invoke();
    }
}
