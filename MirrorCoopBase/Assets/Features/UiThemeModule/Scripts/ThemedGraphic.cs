using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.UiThemeModule {
    // Marks a graphic (or a selectable) of a menu prefab with its theme role. Nothing happens at runtime: the editor's
    // Tools/UI/Apply UI theme calls Apply with the project's UiTheme and saves the prefabs.
    [DisallowMultipleComponent]
    public sealed class ThemedGraphic : MonoBehaviour {
        [SerializeField] private UiThemeRole _role;
        [Tooltip("Text only: the bold font instead of the regular one.")]
        [SerializeField] private bool _isBold;
        [Tooltip("Keep the text's own colour (a view colours it at runtime); only the font comes from the theme.")]
        [SerializeField] private bool _keepColor;

        public UiThemeRole Role => _role;

        public void Setup(UiThemeRole role, bool isBold = false, bool keepColor = false) {
            _role = role;
            _isBold = isBold;
            _keepColor = keepColor;
        }

        public void Apply(UiTheme theme) {
            if (theme == null)
                return;

            if (_role is UiThemeRole.Button or UiThemeRole.Tab && TryGetComponent(out Selectable selectable)) {
                selectable.colors = _role == UiThemeRole.Tab ? theme.TabColors : theme.ButtonColors;
                if (selectable.targetGraphic != null && selectable.targetGraphic.gameObject != gameObject)
                    selectable.targetGraphic.color = Color.white;
                return;
            }

            if (TryGetComponent(out TMP_Text text)) {
                TMP_FontAsset font = theme.FontOf(_role, _isBold);
                if (font != null)
                    text.font = font;
            }

            if (_keepColor == false && TryGetComponent(out Graphic graphic))
                graphic.color = theme.ColorOf(_role);
        }
    }
}
