using System;
using UnityEngine;

namespace Features.GrabModule.Scripts {
    // What is under the crosshair. The setters compare references: a destroyed object equals null through ==, so the
    // aim leaving it would go unnoticed and its hint would stay on the screen.
    public sealed class HoveredInteractableModel {
        private InteractableBase _interactable;
        private bool _interactableReady;
        private Grabbable _grabbable;
        private Collider _plainObject;

        public event Action OnHoverChanged;

        public void SetInteractable(InteractableBase interactable, bool isReady) {
            if (ReferenceEquals(_interactable, interactable) && _interactableReady == isReady)
                return;

            _interactable = interactable;
            _interactableReady = isReady;
            OnHoverChanged?.Invoke();
        }

        public void SetGrabbable(Grabbable grabbable) {
            if (ReferenceEquals(_grabbable, grabbable))
                return;

            _grabbable = grabbable;
            OnHoverChanged?.Invoke();
        }

        public void SetPlainObject(Collider plainObject) {
            if (ReferenceEquals(_plainObject, plainObject))
                return;

            _plainObject = plainObject;
            OnHoverChanged?.Invoke();
        }

        public void Clear() {
            SetInteractable(null, false);
            SetGrabbable(null);
            SetPlainObject(null);
        }

        public bool TryGetCurrent(out Component source, out bool isReady) {
            source = null;
            isReady = false;
            if (_interactable != null) {
                source = _interactable;
                isReady = _interactableReady;
                return true;
            }

            if (_grabbable != null) {
                source = _grabbable;
                isReady = true;
                return true;
            }

            if (_plainObject != null) {
                source = _plainObject;
                isReady = true;
                return true;
            }

            return false;
        }
    }
}
