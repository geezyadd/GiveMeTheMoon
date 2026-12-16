using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // The owner's side of planting the feet: when the local player's drill fires at the rock the rope is hooked to, it
    // asks the server to plant the feet where its ray meets that rock (point and normal on it), up to Plant Reach from
    // the drill. The drill's own reach (2.2 m) is shorter than where a reeled-in rope holds the body (about 3 m), so the
    // bite alone often never came (since 2026-12-17 the shot, not the bite). Once a rope; letting go of the rope or
    // hooking anew ends it.
    public sealed class GrapplePlantRequest : MonoBehaviour {
        private const int MAX_HITS = 16;

        [SerializeField] private PlayerGrapple _grapple;

        private LocalDrillBiteModel _biteModel;
        private GrappleConfiguration _configuration;
        private bool _isListening;
        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];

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
                _biteModel.Fired -= OnFired;
            _isListening = false;
        }

        private void Listen() {
            if (_biteModel == null || _isListening || isActiveAndEnabled == false)
                return;

            _biteModel.Fired += OnFired;
            _isListening = true;
        }

        private void OnFired(Vector3 origin, Vector3 direction) {
            if (_grapple.isOwned == false || _grapple.Anchor.IsHooked == false || _grapple.Anchor.IsPlanted
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) == false || target == null
                || direction.sqrMagnitude < 0.0001f)
                return;

            if (TryHitTarget(origin, direction.normalized, target, out RaycastHit hit) == false)
                return;

            Transform rock = target.transform;
            _grapple.RequestPlant(rock.InverseTransformPoint(hit.point), rock.InverseTransformDirection(hit.normal));
        }

        // The shot is at the hooked rock when the nearest solid thing on its ray, within Plant Reach and other than the
        // player's own body, is that rock.
        private bool TryHitTarget(Vector3 origin, Vector3 direction, NetworkIdentity target, out RaycastHit nearest) {
            nearest = default;
            int count = Physics.RaycastNonAlloc(origin, direction, _hits, _configuration.PlantReach,
                _configuration.AimMask, QueryTriggerInteraction.Ignore);
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if (isFound && hit.distance >= nearest.distance)
                    continue;

                NetworkIdentity owner = hit.collider.GetComponentInParent<NetworkIdentity>();
                if (owner != null && owner == _grapple.netIdentity)
                    continue;

                nearest = hit;
                isFound = true;
            }

            return isFound && nearest.collider.GetComponentInParent<NetworkIdentity>() == target;
        }
    }
}
