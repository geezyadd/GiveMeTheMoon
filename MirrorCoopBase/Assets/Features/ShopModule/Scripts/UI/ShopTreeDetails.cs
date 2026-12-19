using Features.ShopModule.Scripts.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ShopModule.Scripts.UI {
    // The panel beside a shop tree: what the pointed node is, what it gives and what it costs.
    public sealed class ShopTreeDetails : MonoBehaviour {
        private const string BOUGHT = "Bought";

        [SerializeField] private Image _icon;
        [Tooltip("Pieces in the node's branch colour.")]
        [SerializeField] private Graphic[] _accented;
        [SerializeField] private TMP_Text _nameLabel;
        [SerializeField] private TMP_Text _statsLabel;
        [SerializeField] private TMP_Text _descriptionLabel;
        [SerializeField] private TMP_Text _priceLabel;
        [Tooltip("The crystal beside the price, hidden when there is nothing to pay.")]
        [SerializeField] private Image _priceIcon;
        [SerializeField] private Color _affordablePriceColor = Color.white;
        [SerializeField] private Color _unaffordablePriceColor = Color.red;

        public void Show(ShopTreeNodeDisplay node) {
            bool isPaid = node.State == ShopTreeNodeState.Bought && node.Price.Length == 0;
            _icon.sprite = node.Icon;
            foreach (Graphic graphic in _accented)
                graphic.color = node.Accent;

            _nameLabel.text = node.Name;
            _statsLabel.text = node.Stats;
            _descriptionLabel.text = node.Description;
            _priceLabel.text = isPaid ? BOUGHT : node.Price;
            _priceLabel.color = isPaid ? node.Accent : node.IsAffordable ? _affordablePriceColor : _unaffordablePriceColor;
            _priceIcon.enabled = isPaid == false;
            _priceIcon.color = _priceLabel.color;
        }
    }
}
