using Features.WeaponModule.Scripts.Core;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Feel;
using Features.WeaponModule.Scripts.Parts.Holding;
using UnityEngine;

namespace Features.PlaneModule {
    // The plane's machine gun as the weapon its pilot holds (WeaponHolderSync fires it like any other), and its
    // rockets' rack. Both shoot at the aim point on the pilot's peer, along the nose on the others.
    public sealed class PlaneArms : MonoBehaviour, IWeapon, IWeaponAim {
        private const string FEEL_FRAME_NAME = "PlaneFeelFrame";

        [SerializeField] private WeaponDefinition _gun;
        [SerializeField] private PlaneGunFeel _gunFeel;
        [Tooltip("Where the bullets start: ahead of the nose, in the middle.")]
        [SerializeField] private Transform _gunOrigin;
        [SerializeField] private PlaneRocketRack _rocketRack;
        [Tooltip("The guns and the rockets turn this far off the nose, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _maxTurnDegrees = 25f;

        private Transform _feelFrame;
        private Collider[] _colliders;
        private Vector3? _aimPoint;

        public WeaponDefinition Definition => _gun;
        public IWeaponFeelPresenter Feel => _gunFeel;
        public bool IsUsable => true;
        public Vector3 Origin => _gunOrigin.position;
        public Vector3 Direction => DirectionFrom(Origin);
        public Collider[] Colliders => _colliders;
        public PlaneRocketRack RocketRack => _rocketRack;

        // The effects stay where the shots were, so they hang in the world and not on the plane.
        private void Awake() {
            _colliders = GetComponentsInChildren<Collider>(true);
            _feelFrame = new GameObject(FEEL_FRAME_NAME).transform;
            _gunFeel.Bind(_gun.FeelProfile, new OpenSpaceFeelFloor(_feelFrame));
        }

        private void Update() =>
            _gunFeel.Advance(Time.deltaTime);

        private void OnDestroy() {
            if (_feelFrame != null)
                Destroy(_feelFrame.gameObject);
        }

        public void AimAt(Vector3 point) =>
            _aimPoint = point;

        public Vector3 DirectionFrom(Vector3 origin) =>
            _aimPoint.HasValue ? PlaneAimRule.Direction(transform.forward, origin, _aimPoint.Value, _maxTurnDegrees) : transform.forward;

        public bool TryGetCapability<TCapability>(out TCapability capability) where TCapability : class =>
            WeaponCapabilities.TryGet(this, this, out capability);
    }
}
