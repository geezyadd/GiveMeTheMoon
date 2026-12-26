using UnityEngine;

namespace Features.GrappleModule {
    // Which huge still rock a rope with no target is hooked to: the anchor has only the point, so every peer looks it up
    // there, once a hook. A rock not solid yet (a player who has just joined) is looked for again a little later.
    public sealed class StillRockFinder {
        private const float REACH = 0.5f;
        private const float RETRY_SECONDS = 0.5f;

        private readonly Collider[] _touched = new Collider[16];
        private MeshCollider _found;
        private double _pullTime = double.NaN;
        private float _retryAt;

        public bool TryFind(in GrappleAnchor anchor, out MeshCollider still) {
            still = null;
            if (anchor.IsHooked == false || anchor.TargetNetId != GrappleAnchor.NO_TARGET)
                return false;

            bool isNewHook = anchor.PullTime.Equals(_pullTime) == false;
            if (isNewHook || (_found == null && Time.time >= _retryAt)) {
                _pullTime = anchor.PullTime;
                _retryAt = Time.time + RETRY_SECONDS;
                TryFindAt(anchor.Point, out _found);
            }

            still = _found;
            return still != null;
        }

        public bool TryFindAt(Vector3 point, out MeshCollider still) {
            int count = Physics.OverlapSphereNonAlloc(point, REACH, _touched, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (RockGround.TryGetStill(_touched[i], out still))
                    return true;

            still = null;
            return false;
        }
    }
}
