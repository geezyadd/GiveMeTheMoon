using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.MenuModule.Scripts.RunSlots {
    // One slot: what is in it, and its buttons.
    public sealed class RunSlotRowView : MonoBehaviour {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _details;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _newButton;
        [SerializeField] private TMP_Text _newLabel;

        public event Action ContinueClicked;
        public event Action NewClicked;

        private void OnEnable() {
            _continueButton.onClick.AddListener(InvokeContinue);
            _newButton.onClick.AddListener(InvokeNew);
        }

        private void OnDisable() {
            _continueButton.onClick.RemoveListener(InvokeContinue);
            _newButton.onClick.RemoveListener(InvokeNew);
        }

        public void Show(RunSlotRow row) {
            _title.text = row.Title;
            _details.text = row.Details;
            _continueButton.gameObject.SetActive(row.IsTaken);
            _newLabel.text = row.IsTaken ? "Overwrite" : "New game";
        }

        private void InvokeContinue() =>
            ContinueClicked?.Invoke();

        private void InvokeNew() =>
            NewClicked?.Invoke();
    }
}
