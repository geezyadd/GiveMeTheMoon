using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Features.ShipModule.Scripts.Overboard {
    // A trigger ball around an overboard area: knows which marked loose bodies (OverboardDriftBody: the dive's rocks)
    // are near its floors, so the server looks closely at those only (ShipOverboardItemSystem). On start it sizes itself
    // to reach past the whole space the overboard rule counts to the area. Stands on the Ignore Raycast layer, so no aim
    // or shot meets it.
    [RequireComponent(typeof(SphereCollider))]
    public sealed class OverboardBodyZone : MonoBehaviour {
        [SerializeField] private OverboardArea _area;
        [SerializeField] private SphereCollider _trigger;

        // A body with several colliders enters once with each.
        private readonly Dictionary<Rigidbody, int> _collidersInside = new();
        private readonly List<Rigidbody> _gone = new();
        private ShipOverboardConfiguration _configuration;

        [Inject]
        private void InjectDependencies(ShipOverboardConfiguration configuration) =>
            _configuration = configuration;

        private void Start() {
            if (_area.TryGetFloorBounds(out Bounds floors))
                FitTo(OverboardBodyZoneShape.Around(floors, _configuration));
        }

        private void OnDisable() =>
            _collidersInside.Clear();

        private void OnTriggerEnter(Collider other) {
            Rigidbody body = other.attachedRigidbody;
            if (body == null || body.TryGetComponent(out OverboardDriftBody _) == false)
                return;

            _collidersInside.TryGetValue(body, out int count);
            _collidersInside[body] = count + 1;
        }

        private void OnTriggerExit(Collider other) {
            Rigidbody body = other.attachedRigidbody;
            if (body == null || _collidersInside.TryGetValue(body, out int count) == false)
                return;

            if (count > 1)
                _collidersInside[body] = count - 1;
            else
                _collidersInside.Remove(body);
        }

        // A body destroyed or switched off inside sends no exit: it is dropped here.
        public void CollectInside(ISet<Rigidbody> bodies) {
            foreach (Rigidbody body in _collidersInside.Keys) {
                if (OverboardDriftBody.IsGone(body))
                    _gone.Add(body);
                else
                    bodies.Add(body);
            }

            for (int i = 0; i < _gone.Count; i++)
                _collidersInside.Remove(_gone[i]);
            _gone.Clear();
        }

        private void FitTo(BoundingSphere ball) {
            Vector3 scale = transform.lossyScale;
            float largestScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            _trigger.center = transform.InverseTransformPoint(ball.position);
            _trigger.radius = ball.radius / largestScale;
        }
    }
}
