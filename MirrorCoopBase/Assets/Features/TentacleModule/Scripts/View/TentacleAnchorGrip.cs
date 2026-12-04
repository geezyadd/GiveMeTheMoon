using UnityEngine;

namespace Features.TentacleModule.Scripts.View {
    // The anchor tentacle's own part (on the Tentacle_Anchor variant of the base prefab): it holds a point on its holder
    // (the ship's bow, a lobby post) with its tip pinned exactly there once reached, and the holder's own colliders do
    // not fight it.
    public sealed class TentacleAnchorGrip : MonoBehaviour {
        [SerializeField] private TentacleBody _body;

        public TentacleBody Body => _body;

        // holder: what it grips (gripLocal in its space); the root stays at rootWorld, facing rootRotation.
        public void Hold(int id, ulong targetId, Transform holder, Vector3 gripLocal, Vector3 rootWorld, Quaternion rootRotation, float grabSeconds) {
            _body.PinsTipOnGrip = true;
            _body.Show(id, targetId, holder, gripLocal, rootWorld, rootRotation, grabSeconds);
            _body.IgnoreHolderColliders(holder);
        }
    }
}
