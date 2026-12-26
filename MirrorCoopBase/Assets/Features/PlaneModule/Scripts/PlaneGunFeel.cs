using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Feel;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;

namespace Features.PlaneModule {
    // The minigun's look on a plane with two guns side by side on the nose: the muzzle jumps to the next gun before every shot, so the
    // flashes and the tracers come from them in turn.
    public sealed class PlaneGunFeel : MonoBehaviour, IWeaponFeelPresenter {
        [SerializeField] private MinigunFeel _feel;
        [Tooltip("The muzzle of each gun.")]
        [SerializeField] private Transform[] _guns;
        [Tooltip("The barrels the feel spins, and the other guns' barrels that turn with them.")]
        [SerializeField] private Transform _leadBarrels;
        [SerializeField] private Transform[] _followingBarrels;

        private int _next;

        public Transform Muzzle => _feel.Muzzle;

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) =>
            _feel.Bind(profile, floor);

        public void SetViewOwned(bool isViewOwned) =>
            _feel.SetViewOwned(isViewOwned);

        public void PresentFiring(bool isFiring, float readiness) =>
            _feel.PresentFiring(isFiring, readiness);

        public void PresentShot(in WeaponShotOutcome outcome) {
            _feel.Muzzle.position = _guns[_next].position;
            _next = (_next + 1) % _guns.Length;
            _feel.PresentShot(outcome);
        }

        public void Advance(float deltaTime) {
            _feel.Advance(deltaTime);
            foreach (Transform barrels in _followingBarrels)
                barrels.localRotation = _leadBarrels.localRotation;
        }
    }
}
