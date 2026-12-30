using Features.InventoryModule.Scripts.UI;
using UnityEngine;

namespace Features.InventoryModule.Scripts {
    [CreateAssetMenu(
        fileName = nameof(InventoryConfiguration) + "_Default",
        menuName = "Configurations/InventoryModule/" + nameof(InventoryConfiguration))]
    public sealed class InventoryConfiguration : ScriptableObject {
        [Tooltip("How many items a player carries. One: the tool in the hand; there are no keys to pick a slot.")]
        [SerializeField, Min(1)] private int _slotCount = 1;

        [Tooltip("The tile of a carried item on the HUD.")]
        [SerializeField] private InventorySlotView _slotViewPrefab;

        [Tooltip("Seconds the release button is held before the item in the hand is thrown; a shorter press drops it.")]
        [SerializeField, Min(0f)] private float _throwHoldSeconds = 0.3f;

        [Tooltip("Speed, m/s, a thrown item leaves along the view, on top of the player's own velocity.")]
        [SerializeField, Min(0f)] private float _throwSpeed = 9f;

        [Tooltip("Radius, m, the carried items scatter in around the player when everything drops (death, leaving).")]
        [SerializeField, Min(0f)] private float _dropScatterRadius = 0.4f;

        [Tooltip("How fast, 1/s, an item's icon fades in when it is picked up.")]
        [SerializeField, Min(0f)] private float _iconFadeSpeed = 10f;

        public int SlotCount => _slotCount;
        public InventorySlotView SlotViewPrefab => _slotViewPrefab;
        public float ThrowHoldSeconds => _throwHoldSeconds;
        public float ThrowSpeed => _throwSpeed;
        public float DropScatterRadius => _dropScatterRadius;
        public float IconFadeSpeed => _iconFadeSpeed;
    }
}
