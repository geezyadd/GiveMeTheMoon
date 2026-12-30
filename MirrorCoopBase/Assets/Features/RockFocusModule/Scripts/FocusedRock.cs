using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrappleModule;
using Mirror;
using UnityEngine;

namespace Features.RockFocusModule {
    // The rock the local player stands on, with its size.
    public sealed class FocusedRock {
        private readonly CharacterMovableModel _characterMovable;

        private CharacterMovableBase _knownMovable;
        private PlayerGrapple _grapple;
        private NetworkIdentity _rock;
        private Vector3 _localCentre;

        public Vector3 Centre => _rock.transform.TransformPoint(_localCentre);
        public float Radius { get; private set; }

        public FocusedRock(CharacterMovableModel characterMovable) =>
            _characterMovable = characterMovable;

        // False while the player stands on no rock.
        public bool TryUpdate() {
            CharacterMovableBase movable = _characterMovable.LocalMovable;
            if (movable != _knownMovable) {
                _knownMovable = movable;
                _grapple = movable != null ? movable.GetComponent<PlayerGrapple>() : null;
            }

            if (_grapple == null || _grapple.Body == null || _grapple.IsStandingOnRock == false
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity rock) == false || rock == null)
                return false;

            if (rock != _rock)
                Measure(rock);

            return true;
        }

        private void Measure(NetworkIdentity rock) {
            _rock = rock;
            var bounds = new Bounds(rock.transform.position, Vector3.zero);
            foreach (Collider collider in rock.GetComponentsInChildren<Collider>()) {
                if (collider.enabled && collider.isTrigger == false)
                    bounds.Encapsulate(collider.bounds);
            }

            _localCentre = rock.transform.InverseTransformPoint(bounds.center);
            Radius = Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);
        }
    }
}
