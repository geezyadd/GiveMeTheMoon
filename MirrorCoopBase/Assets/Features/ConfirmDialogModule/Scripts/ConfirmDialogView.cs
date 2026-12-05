using System;
using Features.MvpModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ConfirmDialogModule {
    public abstract class ConfirmDialogViewBase : ViewBehaviour {
        public Action OnYesClicked;
        public Action OnNoClicked;

        public abstract void SetTexts(string message, string yesLabel, string noLabel);
    }

    public sealed class ConfirmDialogView : ConfirmDialogViewBase {
        [SerializeField] private TMP_Text _message;
        [SerializeField] private Button _yesButton;
        [SerializeField] private TMP_Text _yesLabel;
        [SerializeField] private Button _noButton;
        [SerializeField] private TMP_Text _noLabel;

        protected override void OnEnable() {
            base.OnEnable();
            _yesButton.onClick.AddListener(OnYes);
            _noButton.onClick.AddListener(OnNo);
        }

        protected override void OnDisable() {
            _yesButton.onClick.RemoveListener(OnYes);
            _noButton.onClick.RemoveListener(OnNo);
            base.OnDisable();
        }

        public override void SetTexts(string message, string yesLabel, string noLabel) {
            _message.text = message ?? string.Empty;
            _yesLabel.text = yesLabel;
            _noLabel.text = noLabel;
        }

        private void OnYes() =>
            OnYesClicked?.Invoke();

        private void OnNo() =>
            OnNoClicked?.Invoke();
    }
}
