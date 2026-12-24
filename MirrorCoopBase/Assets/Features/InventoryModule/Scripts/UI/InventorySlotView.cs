using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.InventoryModule.Scripts.UI {
    // The tile of a carried item in the menus' style: its icon or, without one, its name. It fades in with the item and is
    // gone without one.
    public sealed class InventorySlotView : MonoBehaviour {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _nameLabel;

        private float _fadeSpeed;

        public void Setup(InventoryConfiguration inventoryConfiguration) {
            _fadeSpeed = inventoryConfiguration.IconFadeSpeed;
            ClearItem();
        }

        public void SetItem(Sprite icon, string itemName) {
            if (gameObject.activeSelf == false)
                _group.alpha = 0f;

            _icon.sprite = icon;
            _icon.enabled = icon != null;
            _nameLabel.text = itemName;
            _nameLabel.enabled = icon == null;
            gameObject.SetActive(true);
        }

        public void ClearItem() =>
            gameObject.SetActive(false);

        // UI time: it keeps fading while the game is paused.
        private void Update() =>
            _group.alpha = Mathf.Lerp(_group.alpha, 1f, 1f - Mathf.Exp(-_fadeSpeed * Time.unscaledDeltaTime));
    }
}
