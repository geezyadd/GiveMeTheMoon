using System;
using Features.MvpModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.SettingsModule.UI {
    public abstract class GraphicsPresetViewBase : ViewBehaviour {
        public Action OnPreviousClicked;
        public Action OnNextClicked;

        public abstract void SetValueText(string valueText);
    }

    // The graphics preset row: "< preset >". Not a SettingElementViewBase: it has no setting of its own.
    public sealed class GraphicsPresetView : GraphicsPresetViewBase {
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private Button _previousButton;
        [SerializeField] private Button _nextButton;

        protected override void OnEnable() {
            base.OnEnable();
            _previousButton.onClick.AddListener(OnPrevious);
            _nextButton.onClick.AddListener(OnNext);
        }

        protected override void OnDisable() {
            _previousButton.onClick.RemoveListener(OnPrevious);
            _nextButton.onClick.RemoveListener(OnNext);
            base.OnDisable();
        }

        public override void SetValueText(string valueText) =>
            _valueText.text = valueText;

        private void OnPrevious() =>
            OnPreviousClicked?.Invoke();

        private void OnNext() =>
            OnNextClicked?.Invoke();
    }
}
