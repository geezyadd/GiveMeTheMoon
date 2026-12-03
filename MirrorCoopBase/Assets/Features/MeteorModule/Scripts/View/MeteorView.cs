using System.Collections.Generic;
using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.MeteorModule.Scripts.View {
    // A meteor as a peer shows it: the rock mesh with its glow, the shower's trail, and the trigger a weapon ray strikes
    // (layer FieldRock, like the field rocks) with the meteor's weapon target id. Pooled: off while not flying. A pooled
    // meteor flies in showers with different trails: each look it was given is kept as a child and only the shower's
    // one is on.
    public sealed class MeteorView : MonoBehaviour, IWeaponTargetCollider {
        [SerializeField] private Collider _collider;
        [SerializeField] private MeshRenderer _renderer;
        [Tooltip("Degrees per second the rock tumbles.")]
        [SerializeField, Min(0f)] private float _spinDegreesPerSecond = 90f;

        private readonly Dictionary<GameObject, MeteorTrailLook> _trails = new();
        private MeteorTrailLook _trail;
        private Vector3 _spinAxis = Vector3.up;

        public ulong TargetId { get; private set; }
        public Material Material => _renderer.sharedMaterial;
        public float Diameter => Mathf.Max(_renderer.bounds.size.x, Mathf.Max(_renderer.bounds.size.y, _renderer.bounds.size.z));

        // Before Launch: the trail look this meteor flies with (null: none), sized for it.
        public void SetTrail(GameObject trailPrefab, float widthScale, float timeScale) {
            _trail?.Hide();
            _trail = null;
            if (trailPrefab == null)
                return;

            if (!_trails.TryGetValue(trailPrefab, out MeteorTrailLook look)) {
                look = new MeteorTrailLook(Instantiate(trailPrefab, transform));
                _trails.Add(trailPrefab, look);
            }

            look.Show(widthScale, timeScale);
            _trail = look;
        }

        public void Launch(ulong targetId, Vector3 position, Vector3 velocity) {
            TargetId = targetId;
            transform.SetPositionAndRotation(position, Random.rotationUniform);
            _spinAxis = Random.onUnitSphere;
            gameObject.SetActive(true);
            _collider.enabled = true;
            _trail?.Clear();
        }

        public void Move(Vector3 position, float deltaTime) {
            transform.position = position;
            transform.Rotate(_spinAxis, _spinDegreesPerSecond * deltaTime, Space.World);
        }

        public void Release() {
            TargetId = 0;
            _collider.enabled = false;
            gameObject.SetActive(false);
        }
    }
}
