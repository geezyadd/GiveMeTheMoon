using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // A fast body that has left a platform's edge dives into open space: an animation turns it over by itself and leaves it
    // head first; a burst of the backpack shows the same dive the way it throws the body. Set by whoever shows it (PlayerAnimationModule's DivePose) on every peer; the body's pose reads it.
    public sealed class PlatformDive {
        // The animation turns the body: nothing else does.
        public bool IsActive { get; private set; }

        // Where the body faces through the dive, degrees around the up axis; null: as it faced.
        public float? FacingYaw { get; private set; }
        // How the whole dive is tilted, so that it goes up or down along the way too.
        public Quaternion Tilt { get; private set; } = Quaternion.identity;

        // Before the dive begins: where it goes, in the world; null: straight on along the floor it leaves.
        public void Aim(Vector3? direction) {
            Vector3 way = direction ?? Vector3.zero;
            var flat = new Vector3(way.x, 0f, way.z);
            // Nearly straight up or down there is no side to face.
            bool hasSide = flat.magnitude > 0.1f;
            FacingYaw = hasSide ? Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg : null;
            Tilt = hasSide ? Quaternion.FromToRotation(flat, way) : Quaternion.identity;
        }

        public void Show() =>
            IsActive = true;

        public void Clear() =>
            IsActive = false;
    }
}
