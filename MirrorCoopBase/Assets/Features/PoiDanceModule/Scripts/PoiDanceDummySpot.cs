using Features.ActiveRagdollModule;
using UnityEngine;
using Zenject;

namespace Features.PoiDanceModule {
    // Every peer: keeps the dummy's ragdoll on its spot on the podium. A dance pushes a ragdoll around through its feet
    // and hands on the floor (a break-dance carried it off the podium in a few seconds); a player's own movement brakes
    // that, and the dummy has no movement. So each physics step the whole body is pulled back toward its spot by a
    // damped spring, sideways only: the hover keeps its height. The spot is where the root limb rests over the model's
    // origin, read from the model's transform, so it moves with the point (a world shift).
    public sealed class PoiDanceDummySpot : MonoBehaviour {
        [SerializeField] private RagdollBody _body;

        private PoiDanceConfiguration _poiDanceConfiguration;
        private Vector3 _restOffset;

        [Inject]
        private void InjectDependencies(PoiDanceConfiguration poiDanceConfiguration) =>
            _poiDanceConfiguration = poiDanceConfiguration;

        private void Awake() =>
            _restOffset = _body.transform.InverseTransformPoint(_body.Root.Rigidbody.position);

        private void FixedUpdate() {
            Transform model = _body.transform;
            Vector3 up = model.up;
            Vector3 spot = model.TransformPoint(_restOffset);
            Vector3 offset = Vector3.ProjectOnPlane(spot - _body.Root.Rigidbody.position, up);
            Vector3 velocity = Vector3.ProjectOnPlane(_body.AverageVelocity, up);
            _body.AddAccelerationToAll(offset * _poiDanceConfiguration.DummySpotSpring
                                       - velocity * _poiDanceConfiguration.DummySpotDamping);
        }
    }
}
