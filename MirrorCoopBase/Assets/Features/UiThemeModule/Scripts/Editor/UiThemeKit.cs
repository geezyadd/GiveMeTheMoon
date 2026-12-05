using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Features.UiThemeModule.Editor {
    // Editor building blocks for the menus in the theme's style: texts, buttons, panels with a frame and corner
    // details, sliders, toggles. Every piece is marked with ThemedGraphic, so Tools/UI/Apply UI theme recolours it.
    public static class UiThemeKit {
        private const string GRAPHICS = "Assets/Global/Packages/SlimUI/ModernMenu/Graphics/";
        public const string BUTTON_FRAME = GRAPHICS + "Buttons/Button Fram 256px.png";
        public const string BUTTON_HIGHLIGHT = GRAPHICS + "Buttons/Button Highlighted 256px.png";
        public const string HANDLE = GRAPHICS + "Buttons/Handle Solid 128px.png";
        public const string PANEL_FRAME = GRAPHICS + "Frames/Panel Frame 512px.png";
        public const string CORNER = GRAPHICS + "Misc/Corner Detail 256px.png";
        public const string DETAIL_LINE = GRAPHICS + "Misc/Detail 1 256px.png";

        public static Sprite Sprite(string path) =>
            AssetDatabase.LoadAssetAtPath<Sprite>(path);

        public static RectTransform Rect(Transform parent, string name) {
            GameObject go = new(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            RectTransform rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        public static RectTransform Stretch(RectTransform rect, float left = 0f, float right = 0f, float top = 0f,
            float bottom = 0f) {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        public static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position,
            Vector2 size) {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static T Mark<T>(T component, UiThemeRole role, bool isBold = false, bool keepColor = false)
            where T : Component {
            ThemedGraphic themed = component.GetComponent<ThemedGraphic>();
            if (themed == null)
                themed = component.gameObject.AddComponent<ThemedGraphic>();
            themed.Setup(role, isBold, keepColor);
            return component;
        }

        public static Image Image(RectTransform rect, UiThemeRole role, string spritePath = null, bool sliced = true) {
            Image image = rect.GetComponent<Image>();
            if (image == null)
                image = rect.gameObject.AddComponent<Image>();
            image.sprite = spritePath == null ? null : Sprite(spritePath);
            image.type = spritePath != null && sliced ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            image.raycastTarget = false;
            Mark(image, role);
            return image;
        }

        public static TextMeshProUGUI Text(RectTransform rect, string text, float size, UiThemeRole role,
            bool isBold = false, TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft) {
            TextMeshProUGUI label = rect.GetComponent<TextMeshProUGUI>();
            if (label == null)
                label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.alignment = alignment;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Overflow;
            label.raycastTarget = false;
            Mark(label, role, isBold);
            return label;
        }

        public static TextMeshProUGUI NewText(Transform parent, string name, string text, float size,
            UiThemeRole role, bool isBold = false, TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft) =>
            Text(Stretch(Rect(parent, name)), text, size, role, isBold, alignment);

        // Replaces a legacy Text with a TextMeshPro text on the same object (same text, similar size and alignment).
        public static TextMeshProUGUI ConvertText(Text legacy, UiThemeRole role, bool isBold = false,
            float sizeScale = 1f) {
            GameObject go = legacy.gameObject;
            string text = legacy.text;
            float size = legacy.fontSize * sizeScale;
            TextAlignmentOptions alignment = ToTmp(legacy.alignment);
            bool raycast = legacy.raycastTarget;
            Object.DestroyImmediate(legacy, true);
            TextMeshProUGUI label = Text((RectTransform)go.transform, text, size, role, isBold, alignment);
            label.raycastTarget = raycast;
            return label;
        }

        // A menu button: the pack's thin frame, a highlight sweep that the theme's button colours light up on hover /
        // selection, and a label.
        public static Button StyleButton(Button button, string label, float fontSize = 26f,
            TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft) {
            RectTransform rect = (RectTransform)button.transform;
            // The root keeps an invisible image only to catch the pointer.
            Image hitArea = rect.GetComponent<Image>();
            if (hitArea == null)
                hitArea = rect.gameObject.AddComponent<Image>();
            hitArea.sprite = null;
            hitArea.color = Color.clear;
            hitArea.raycastTarget = true;

            foreach (Text legacy in rect.GetComponentsInChildren<Text>(true))
                Object.DestroyImmediate(legacy.gameObject, true);
            foreach (string childName in new[] { "Label", "Highlight", "Frame" }) {
                Transform old = rect.Find(childName);
                if (old != null)
                    Object.DestroyImmediate(old.gameObject, true);
            }

            Image frame = Image(Stretch(Rect(rect, "Frame")), UiThemeRole.PanelFrame, BUTTON_FRAME);
            frame.fillCenter = false;
            frame.pixelsPerUnitMultiplier = 2.5f;

            RectTransform highlightRect = Stretch(Rect(rect, "Highlight"), 2f, 2f, 2f, 2f);
            Image highlight = highlightRect.gameObject.AddComponent<Image>();
            highlight.sprite = Sprite(BUTTON_HIGHLIGHT);
            highlight.raycastTarget = false;
            button.targetGraphic = highlight;
            button.transition = Selectable.Transition.ColorTint;
            Mark(button, UiThemeRole.Button);

            float padding = alignment == TextAlignmentOptions.Center ? 0f : 22f;
            TextMeshProUGUI text = Text(Stretch(Rect(rect, "Label"), padding, padding), label, fontSize,
                UiThemeRole.Text, false, alignment);
            text.raycastTarget = false;
            return button;
        }

        public static Button NewButton(Transform parent, string name, string label, Vector2 size, float fontSize = 26f,
            TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft) {
            RectTransform rect = Rect(parent, name);
            rect.sizeDelta = size;
            rect.gameObject.AddComponent<Image>();
            Button button = rect.gameObject.AddComponent<Button>();
            LayoutElement layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = size.y;
            layout.preferredWidth = size.x;
            return StyleButton(button, label, fontSize, alignment);
        }

        // A dark panel with the pack's thin frame and an accent corner detail at the bottom left and top right.
        public static void StylePanel(RectTransform panel, bool withCorners = true) {
            Image(panel, UiThemeRole.Panel).raycastTarget = true;

            RectTransform frame = Stretch(Rect(panel, "Frame"));
            Image frameImage = Image(frame, UiThemeRole.PanelFrame, PANEL_FRAME);
            frameImage.fillCenter = false;
            frameImage.pixelsPerUnitMultiplier = 3f;
            frame.SetAsFirstSibling();
            frame.SetSiblingIndex(0);

            if (withCorners == false)
                return;

            RectTransform bottomLeft = Place(Rect(panel, "CornerBottomLeft"), Vector2.zero, Vector2.zero,
                new Vector2(-14f, -14f), new Vector2(64f, 64f));
            Image(bottomLeft, UiThemeRole.Accent, CORNER, false);
            RectTransform topRight = Place(Rect(panel, "CornerTopRight"), Vector2.one, Vector2.zero,
                new Vector2(14f, 14f), new Vector2(64f, 64f));
            topRight.localEulerAngles = new Vector3(0f, 0f, 180f);
            Image(topRight, UiThemeRole.Accent, CORNER, false);
        }

        // A short accent line under a title.
        public static void Underline(Transform parent, Vector2 anchor, Vector2 position, float width) {
            RectTransform line = Place(Rect(parent, "Underline"), anchor, new Vector2(0.5f, 0.5f), position,
                new Vector2(width, 3f));
            Image(line, UiThemeRole.Accent);
        }

        public static void StyleSlider(Slider slider) {
            Transform root = slider.transform;
            Image background = root.Find("Background")?.GetComponent<Image>();
            if (background != null) {
                background.sprite = null;
                Mark(background, UiThemeRole.Field);
                RectTransform rect = background.rectTransform;
                rect.anchorMin = new Vector2(0f, 0.5f);
                rect.anchorMax = new Vector2(1f, 0.5f);
                rect.sizeDelta = new Vector2(0f, 8f);
            }

            RectTransform fillArea = (RectTransform)root.Find("Fill Area");
            if (fillArea != null) {
                fillArea.anchorMin = new Vector2(0f, 0.5f);
                fillArea.anchorMax = new Vector2(1f, 0.5f);
                fillArea.sizeDelta = new Vector2(-20f, 8f);
                Image fill = fillArea.Find("Fill")?.GetComponent<Image>();
                if (fill != null) {
                    fill.sprite = null;
                    fill.type = UnityEngine.UI.Image.Type.Simple;
                    Mark(fill, UiThemeRole.Accent);
                }
            }

            Image handle = root.Find("Handle Slide Area/Handle")?.GetComponent<Image>();
            if (handle != null) {
                handle.sprite = null;
                handle.rectTransform.sizeDelta = new Vector2(14f, 0f);
                handle.rectTransform.anchorMin = new Vector2(handle.rectTransform.anchorMin.x, 0f);
                handle.rectTransform.anchorMax = new Vector2(handle.rectTransform.anchorMax.x, 1f);
                slider.targetGraphic = handle;
                slider.transition = Selectable.Transition.None;
                Mark(handle, UiThemeRole.TextAccent);
            }
        }

        public static void StyleToggle(Toggle toggle) {
            Image background = toggle.transform.Find("Background")?.GetComponent<Image>();
            if (background != null) {
                background.sprite = Sprite(BUTTON_FRAME);
                background.type = UnityEngine.UI.Image.Type.Sliced;
                background.pixelsPerUnitMultiplier = 2.5f;
                background.fillCenter = false;
                Mark(background, UiThemeRole.PanelFrame);
                toggle.targetGraphic = background;
                Image check = background.transform.Find("Checkmark")?.GetComponent<Image>();
                if (check != null) {
                    check.sprite = null;
                    Stretch(check.rectTransform, 8f, 8f, 8f, 8f);
                    Mark(check, UiThemeRole.Accent);
                }
            }

            toggle.transition = Selectable.Transition.None;
        }

        private static TextAlignmentOptions ToTmp(TextAnchor anchor) =>
            anchor switch {
                TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft,
                TextAnchor.UpperCenter => TextAlignmentOptions.Top,
                TextAnchor.UpperRight => TextAlignmentOptions.TopRight,
                TextAnchor.MiddleLeft => TextAlignmentOptions.MidlineLeft,
                TextAnchor.MiddleCenter => TextAlignmentOptions.Midline,
                TextAnchor.MiddleRight => TextAlignmentOptions.MidlineRight,
                TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft,
                TextAnchor.LowerCenter => TextAlignmentOptions.Bottom,
                TextAnchor.LowerRight => TextAlignmentOptions.BottomRight,
                _ => TextAlignmentOptions.Midline
            };
    }
}
