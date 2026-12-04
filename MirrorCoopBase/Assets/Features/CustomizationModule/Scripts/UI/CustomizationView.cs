using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CustomizationModule.Scripts.UI {
    // Two colour sections (skin, suit) and the close button.
    public sealed class CustomizationView : CustomizationViewBase {
        [SerializeField] private ColorPickerSection _skinSection;
        [SerializeField] private ColorPickerSection _suitSection;
        [SerializeField] private Button _closeButton;

        protected override void OnEnable() {
            base.OnEnable();
            _skinSection.OnSwatchClicked += InvokeSkinSwatchClicked;
            _suitSection.OnSwatchClicked += InvokeSuitSwatchClicked;
            _skinSection.OnCustomColorChanged += InvokeSkinCustomColorChanged;
            _suitSection.OnCustomColorChanged += InvokeSuitCustomColorChanged;
            _closeButton.onClick.AddListener(InvokeCloseClicked);
        }

        protected override void OnDisable() {
            _skinSection.OnSwatchClicked -= InvokeSkinSwatchClicked;
            _suitSection.OnSwatchClicked -= InvokeSuitSwatchClicked;
            _skinSection.OnCustomColorChanged -= InvokeSkinCustomColorChanged;
            _suitSection.OnCustomColorChanged -= InvokeSuitCustomColorChanged;
            _closeButton.onClick.RemoveListener(InvokeCloseClicked);
            base.OnDisable();
        }

        public override void SetSkinPalette(IReadOnlyList<Color> palette) =>
            _skinSection.SetPalette(palette);

        public override void SetSuitPalette(IReadOnlyList<Color> palette) =>
            _suitSection.SetPalette(palette);

        public override void ShowSkinChoice(Color color, int swatchIndex) =>
            _skinSection.ShowChoice(color, swatchIndex);

        public override void ShowSuitChoice(Color color, int swatchIndex) =>
            _suitSection.ShowChoice(color, swatchIndex);
    }
}
