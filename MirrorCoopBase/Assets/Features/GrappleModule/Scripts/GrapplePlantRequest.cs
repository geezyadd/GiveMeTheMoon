using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // The owner's side of planting the feet: when the local player's drill bites the rock the rope is hooked to, it
    // asks the server to plant the feet there (the bite's point and normal on that rock). Once a rope; letting go of the
    // rope or hooking anew ends it.
    public sealed class GrapplePlantRequest : MonoBehaviour {
        // How far back along the normal the bite is checked against the rock, metres.
        private const float CHECK_DISTANCE = 0.3f;

        [SerializeField] private PlayerGrapple _grapple;

        private LocalDrillBiteModel _biteModel;
        private GrappleConfiguration _configuration;
        private bool _isListening;

        [Inject]
        private void InjectDependencies(LocalDrillBiteModel biteModel, GrappleConfiguration configuration) {
            _biteModel = biteModel;
            _configuration = configuration;
            Listen();
        }

        private void OnEnable() =>
            Listen();

        private void OnDisable() {
            if (_isListening)
                _biteModel.Bitten -= OnBitten;
            _isListening = false;
        }

        private void Listen() {
            if (_biteModel == null || _isListening || isActiveAndEnabled == false)
                return;

            _biteModel.Bitten += OnBitten;
            _isListening = true;
        }

        private void OnBitten(Vector3 point, Vector3 normal) {
            if (_grapple.isOwned == false || _grapple.Anchor.IsHooked == false || _grapple.Anchor.IsPlanted
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) == false || target == null
                || normal.sqrMagnitude < 0.0001f)
                return;

            if (TryHitTarget(point, normal.normalized, target, out RaycastHit hit) == false)
                return;

            Transform rock = target.transform;
            _grapple.RequestPlant(rock.InverseTransformPoint(hit.point), rock.InverseTransformDirection(hit.normal));
        }

        // The bite is on the hooked rock when a short ray back into the surface finds that rock.
        private bool TryHitTarget(Vector3 point, Vector3 normal, NetworkIdentity target, out RaycastHit hit) {
            Vector3 start = point + normal * CHECK_DISTANCE;
            if (Physics.Raycast(start, -normal, out hit, CHECK_DISTANCE * 2f, _configuration.AimMask,
                    QueryTriggerInteraction.Ignore) == false)
                return false;

            return hit.collider.GetComponentInParent<NetworkIdentity>() == target;
        }
    }
}
