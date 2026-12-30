using System.Collections.Generic;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Definitions;
using UnityEngine;

namespace Features.HandWeaponModule.Scripts {
    // The single description of one weapon carried in the hand, or of an ability launched with a key
    // (AbilityModule): what the shop sells and which weapon it fires.
    [CreateAssetMenu(menuName = "Game/Hand Weapon Definition", fileName = "HandWeaponDefinition")]
    public sealed class HandWeaponDefinition : ScriptableObject {
        [Tooltip("Stable id: never rename it once it is used.")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField, TextArea] private string _description;
        [SerializeField] private long _price;
        [SerializeField] private HandWeaponItem _itemPrefab;
        [SerializeField] private WeaponDefinition _weapon;
        [Tooltip("Hand weapons this one takes the place of: once it is bought the buyer's go away and are not sold to them again.")]
        [SerializeField] private HandWeaponDefinition[] _replaces = System.Array.Empty<HandWeaponDefinition>();
        [Tooltip("The ability slot (0: the first key) it fills once it is bought; it is then never held, a press launches it. -1: a weapon for the hand.")]
        [SerializeField, Min(-1)] private int _abilitySlot = -1;
        [Tooltip("An ability: how far round the place it goes off it reaches, metres, shown while aiming. The upgrade's value when there is one.")]
        [SerializeField, Min(0f)] private float _reachMeters = 10f;
        [SerializeField] private UpgradeDefinition _reachUpgrade;
        [Tooltip("An ability: the upgrade whose value is its cooldown, seconds; none: the weapon's own.")]
        [SerializeField] private UpgradeDefinition _cooldownUpgrade;
        [Tooltip("An ability: it takes a rock it touches by the edge (the black hole); off, by the rock's centre.")]
        [SerializeField] private bool _reachTakesEdges;
        [Tooltip("What the crosshair's ray can rest on; the shot flies from the muzzle to that point. Use the weapon's hit layers.")]
        [SerializeField] private LayerMask _crosshairLayers;
        [Tooltip("The point of the weapon the hand holds (the middle of the grip), in the weapon model's frame (right, up, forward): it sits in the holder's palm.")]
        [SerializeField] private Vector3 _gripOffset;
        [Tooltip("A crosshair point closer than this to the hand, m, (the barrel pressed to the floor or a player) makes the weapon aim along the view instead.")]
        [SerializeField, Min(0f)] private float _minAimDistance = 1.5f;
        [Tooltip("On: the holder's shots start on the view's centre line (level with the hand) and fly along the view, so " +
            "whatever the crosshair is on is hit wherever the muzzle is (the drill pressed into a rock). Off: from the muzzle.")]
        [SerializeField] private bool _shootsAlongView;
        [Tooltip("The holder sends where the weapon points at most this often, s, so other players see it turn with the view.")]
        [SerializeField, Min(0f)] private float _aimSendIntervalSeconds = 0.05f;
        [Tooltip("The holder sends a new aim only once it turned at least this many degrees from the last one sent.")]
        [SerializeField, Min(0f)] private float _aimSendMinDegrees = 1f;
        [Tooltip("Seconds other players' view of the weapon takes to catch up with the received aim.")]
        [SerializeField, Min(0f)] private float _remoteAimSmoothingSeconds = 0.08f;

        public string Id => _id;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public string Description => _description;
        public long Price => _price;
        public HandWeaponItem ItemPrefab => _itemPrefab;
        public WeaponDefinition Weapon => _weapon;
        public IReadOnlyList<HandWeaponDefinition> Replaces => _replaces;
        public bool IsAbility => _abilitySlot >= 0;
        public int AbilitySlot => _abilitySlot;
        // The weapon's own, with no upgrade.
        public float CooldownSeconds => _weapon.ShotsPerSecond > 0f ? 1f / _weapon.ShotsPerSecond : 0f;
        public float ReachMeters => _reachMeters;
        public UpgradeDefinition ReachUpgrade => _reachUpgrade;
        public bool ReachTakesEdges => _reachTakesEdges;
        public LayerMask CrosshairLayers => _crosshairLayers;
        public Vector3 GripOffset => _gripOffset;
        public float MinAimDistance => _minAimDistance;
        public bool ShootsAlongView => _shootsAlongView;
        public float AimSendIntervalSeconds => _aimSendIntervalSeconds;
        public float AimSendMinDegrees => _aimSendMinDegrees;
        public float RemoteAimSmoothingSeconds => _remoteAimSmoothingSeconds;

        // With what its owner has bought.
        public float CooldownSecondsFor(IUpgradeLevels owner) =>
            _cooldownUpgrade != null ? owner.ValueOf(_cooldownUpgrade) : CooldownSeconds;
    }
}
