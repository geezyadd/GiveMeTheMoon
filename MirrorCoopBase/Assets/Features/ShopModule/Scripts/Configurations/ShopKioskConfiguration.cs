using UnityEngine;

namespace Features.ShopModule.Scripts.Configurations {
    [CreateAssetMenu(
        fileName = nameof(ShopKioskConfiguration) + "_Default",
        menuName = "Configurations/ShopModule/" + nameof(ShopKioskConfiguration))]
    public sealed class ShopKioskConfiguration : ScriptableObject {
        [Tooltip("How close to the kiosk a player must stand to open the shop.")]
        [SerializeField, Min(0f)] private float _openDistance = 5f;

        [Tooltip("The open shop window closes once the player is farther than this from the kiosk. Above the open distance so the window does not flicker at the edge.")]
        [SerializeField, Min(0f)] private float _keepOpenDistance = 6f;

        [Tooltip("How close to the kiosk the server accepts a purchase: the keep-open distance plus slack for latency.")]
        [SerializeField, Min(0f)] private float _purchaseDistance = 7f;

        [Tooltip("Radius around the delivery point in which already delivered items are counted.")]
        [SerializeField, Min(0f)] private float _deliveryOccupancyRadius = 1.2f;

        [Tooltip("Each item already lying at the delivery point lifts the next one by this height, so it never spawns inside them.")]
        [SerializeField, Min(0f)] private float _deliveryStackStep = 0.8f;

        [Tooltip("Horizontal scatter of delivered items around the delivery point, so a stack topples to the sides.")]
        [SerializeField, Min(0f)] private float _deliveryScatter = 0.3f;

        [Header("The trader throws a bought item out of the window (a kiosk with a throw window)")]
        [Tooltip("The first item is thrown this long after the buyer closed the shop window, seconds.")]
        [SerializeField, Min(0f)] private float _throwDelaySeconds = 0.35f;
        [Tooltip("Time between two items thrown to one buyer, seconds.")]
        [SerializeField, Min(0f)] private float _throwGapSeconds = 0.4f;
        [Tooltip("How long the item flies to the buyer, seconds: longer is a higher arc.")]
        [SerializeField, Min(0.1f)] private float _throwSeconds = 0.55f;
        [Tooltip("It hits the buyer's head this far from the head's middle, metres: the head's radius and some of the item.")]
        [SerializeField, Min(0f)] private float _throwHitDistance = 0.55f;
        [Tooltip("How fast it bounces off the head, back and up, m/s each.")]
        [SerializeField, Min(0f)] private float _throwBounceSpeed = 2f;
        [Tooltip("A head farther away than this is not hit, metres: the item lands in front of the window.")]
        [SerializeField, Min(0f)] private float _throwHeadMostDistance = 25f;
        [Tooltip("With no head to hit, it comes down this far in front of the buyer, metres.")]
        [SerializeField, Min(0f)] private float _throwShortOfBuyer = 1.3f;
        [Tooltip("It never comes down nearer to the window than this, metres.")]
        [SerializeField, Min(0f)] private float _throwLeastDistance = 1.8f;
        [Tooltip("The trader never throws farther to the side than this, degrees.")]
        [SerializeField, Range(0f, 80f)] private float _throwMostDegrees = 50f;
        [SerializeField, Min(0f)] private float _throwSpinDegreesPerSecond = 360f;

        public float ThrowDelaySeconds =>
            _throwDelaySeconds;

        public float ThrowGapSeconds =>
            _throwGapSeconds;

        public float ThrowSeconds =>
            _throwSeconds;

        public float ThrowHitDistance =>
            _throwHitDistance;

        public float ThrowBounceSpeed =>
            _throwBounceSpeed;

        public float ThrowHeadMostDistance =>
            _throwHeadMostDistance;

        public float ThrowShortOfBuyer =>
            _throwShortOfBuyer;

        public float ThrowLeastDistance =>
            _throwLeastDistance;

        public float ThrowMostDegrees =>
            _throwMostDegrees;

        public float ThrowSpinDegreesPerSecond =>
            _throwSpinDegreesPerSecond;

        public float OpenDistance =>
            _openDistance;

        public float KeepOpenDistance =>
            _keepOpenDistance;

        public float PurchaseDistance =>
            _purchaseDistance;

        public float DeliveryOccupancyRadius =>
            _deliveryOccupancyRadius;

        public float DeliveryStackStep =>
            _deliveryStackStep;

        public float DeliveryScatter =>
            _deliveryScatter;
    }
}
