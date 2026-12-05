using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.UiThemeModule {
    // The menus' look in one place: colours by role, the fonts and the button colour states. The window prefabs mark
    // their graphics with ThemedGraphic; Tools/UI/Apply UI theme writes this asset's values into every such prefab.
    [CreateAssetMenu(menuName = "GiveMeTheMoon/UI/Theme", fileName = "UiTheme")]
    public sealed class UiTheme : ScriptableObject {
        [Header("Colours")]
        [SerializeField] private Color _overlay = new(0.02f, 0.01f, 0.05f, 0.82f);
        [SerializeField] private Color _panel = new(0.07f, 0.04f, 0.12f, 0.94f);
        [SerializeField] private Color _panelFrame = new(0.72f, 0.5f, 1f, 0.8f);
        [SerializeField] private Color _accent = new(0.65f, 0.42f, 1f, 1f);
        [SerializeField] private Color _accentSoft = new(0.65f, 0.42f, 1f, 0.25f);
        [SerializeField] private Color _text = new(0.93f, 0.9f, 1f, 1f);
        [SerializeField] private Color _textDim = new(0.62f, 0.56f, 0.74f, 1f);
        [SerializeField] private Color _textAccent = new(0.78f, 0.62f, 1f, 1f);
        [SerializeField] private Color _field = new(0.12f, 0.08f, 0.2f, 0.9f);
        [SerializeField] private Color _danger = new(1f, 0.38f, 0.5f, 1f);

        [Header("Buttons")]
        [Tooltip("The highlight sweep behind a button's label, by state.")]
        [SerializeField] private Color _buttonNormal = new(0.65f, 0.42f, 1f, 0.06f);
        [SerializeField] private Color _buttonHighlighted = new(0.65f, 0.42f, 1f, 0.55f);
        [SerializeField] private Color _buttonPressed = new(0.5f, 0.28f, 0.92f, 0.85f);
        [SerializeField] private Color _buttonDisabled = new(0.4f, 0.36f, 0.48f, 0f);

        [Header("Fonts")]
        [SerializeField] private TMP_FontAsset _regularFont;
        [SerializeField] private TMP_FontAsset _boldFont;
        [SerializeField] private TMP_FontAsset _titleFont;

        public TMP_FontAsset RegularFont => _regularFont;
        public TMP_FontAsset BoldFont => _boldFont;
        public TMP_FontAsset TitleFont => _titleFont;

        public ColorBlock ButtonColors => new() {
            normalColor = _buttonNormal,
            highlightedColor = _buttonHighlighted,
            pressedColor = _buttonPressed,
            selectedColor = _buttonHighlighted,
            disabledColor = _buttonDisabled,
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };

        public ColorBlock TabColors {
            get {
                ColorBlock colors = ButtonColors;
                colors.disabledColor = _buttonHighlighted;
                return colors;
            }
        }

        public Color ColorOf(UiThemeRole role) =>
            role switch {
                UiThemeRole.Overlay => _overlay,
                UiThemeRole.Panel => _panel,
                UiThemeRole.PanelFrame => _panelFrame,
                UiThemeRole.Accent => _accent,
                UiThemeRole.AccentSoft => _accentSoft,
                UiThemeRole.Text => _text,
                UiThemeRole.TextDim => _textDim,
                UiThemeRole.TextAccent => _textAccent,
                UiThemeRole.Title => _text,
                UiThemeRole.Button => Color.white,
                UiThemeRole.Field => _field,
                UiThemeRole.Danger => _danger,
                _ => Color.white
            };

        public TMP_FontAsset FontOf(UiThemeRole role, bool isBold) =>
            role == UiThemeRole.Title ? _titleFont : isBold ? _boldFont : _regularFont;
    }
}
