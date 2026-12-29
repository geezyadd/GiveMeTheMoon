using System;
using Mirror;
using UnityEngine;

namespace Features.GrabModule.Scripts {
    public abstract class InteractableBase : NetworkBehaviour {
        [SerializeField] private Outline _outline;

        public abstract bool CanUse(NetworkIdentity user, GrabController grab);

        // A target used some other way (a held control) keeps this empty default.
        public virtual void ServerUse(NetworkIdentity user, GrabController grab) {
        }

        // On the user's own peer, before a plain use is sent: a target may do something first (cover the screen) and
        // send it later, or not at all.
        public virtual void OwnerUse(Action send) =>
            send();

        // A target that is used by holding a button (fire, release when IsHeldWithRelease, or interact when IsHeldWithInteract): how long the hold lasts.
        // ServerUse runs when it ends.
        public virtual bool TryGetHoldSeconds(GrabController grab, out float seconds) {
            seconds = 0f;
            return false;
        }

        // A hold target held with the release button (Q) instead of the fire button.
        public virtual bool IsHeldWithRelease => false;

        // A hold target held with the interact button (E) instead of the fire button: the hand may be busy with a tool.
        public virtual bool IsHeldWithInteract => false;

        public virtual void SetHovered(bool hovered) {
            if (_outline == null)
                return;

            _outline.enabled = hovered;
        }
    }
}
