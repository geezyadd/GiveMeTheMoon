using Features.DiveModule;
using Mirror;
using UnityEngine;

namespace Features.DiveTutorialModule {
    // The rock to show the player: the nearest big one, kept until another is clearly nearer, so the marker does not
    // jump between two.
    public sealed class DiveTutorialRockFinder {
        private readonly DiveTutorialConfiguration _configuration;

        private DiveAsteroid _rock;
        private uint _rockNetId;
        private float _nextSearchTime;

        public DiveTutorialRockFinder(DiveTutorialConfiguration configuration) =>
            _configuration = configuration;

        // Null while there is none.
        public DiveAsteroid Find(Vector3 from) {
            // Broken, it waits in the pool to be another rock.
            if (_rock != null && _rock.netId != _rockNetId)
                _rock = null;
            if (Time.time < _nextSearchTime)
                return _rock;

            _nextSearchTime = Time.time + _configuration.RockSearchSeconds;
            float nearest = _rock != null
                ? Vector3.Distance(from, _rock.transform.position) * _configuration.RockSwitchShare
                : Mathf.Infinity;
            foreach (NetworkIdentity identity in NetworkClient.spawned.Values) {
                if (identity == null || identity.TryGetComponent(out DiveAsteroid rock) == false || IsBig(rock) == false)
                    continue;

                float distance = Vector3.Distance(from, rock.transform.position);
                if (distance >= nearest)
                    continue;

                nearest = distance;
                _rock = rock;
                _rockNetId = rock.netId;
            }

            return _rock;
        }

        // From a point to the rock's surface.
        public static float DistanceToSurface(DiveAsteroid rock, Vector3 from) {
            float nearest = Mathf.Infinity;
            foreach (Collider collider in rock.GetComponentsInChildren<Collider>())
                if (collider.enabled && collider.isTrigger == false)
                    nearest = Mathf.Min(nearest, Vector3.Distance(from, collider.ClosestPoint(from)));

            return nearest;
        }

        private bool IsBig(DiveAsteroid rock) =>
            rock.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) && sizeClass.MinSize >= _configuration.MinRockSize;
    }
}
