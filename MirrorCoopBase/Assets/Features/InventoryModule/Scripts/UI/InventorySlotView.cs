using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.InventoryModule.Scripts.UI {
    // A carried item on the HUD: its icon over a thin line or, without an icon, its name. It fades in with the item and is
    // gone without one.
    public sealed class InventorySlotView : MonoBehaviour {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _nameLabel;
        [Tooltip("The HUD's icons are white: what is shown for an item's coloured one; an item without a white icon keeps its own.")]
        [SerializeField] private WhiteIcon[] _whiteIcons;

        private float _fadeSpeed;

        public void Setup(InventoryConfiguration inventoryConfiguration) {
            _fadeSpeed = inventoryConfiguration.IconFadeSpeed;
            ClearItem();
        }

        public void SetItem(Sprite icon, string itemName) {
            if (gameObject.activeSelf == false)
                _group.alpha = 0f;

            _icon.sprite = WhiteIconOf(icon);
            _icon.enabled = icon != null;
            _nameLabel.text = itemName;
            _nameLabel.enabled = icon == null;
            gameObject.SetActive(true);
        }

        public void ClearItem() =>
            gameObject.SetActive(false);

        private Sprite WhiteIconOf(Sprite icon) {
            foreach (WhiteIcon entry in _whiteIcons)
                if (entry.Item == icon)
                    return entry.White;

            return icon;
        }

        // UI time: it keeps fading while the game is paused.
        private void Update() =>
            _group.alpha = Mathf.Lerp(_group.alpha, 1f, 1f - Mathf.Exp(-_fadeSpeed * Time.unscaledDeltaTime));

        [Serializable]
        private struct WhiteIcon {
            [field: SerializeField] public Sprite Item { get; private set; }
            [field: SerializeField] public Sprite White { get; private set; }
        }
    }
}
