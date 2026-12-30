using UnityEngine;

namespace Features.MenuSkitModule {
    // A dancer's reflection in the floor: a second model that repeats every bone of the first one. The dancer's pose comes
    // from physics, so a copy of its animation would not match it.
    public sealed class MenuSkitReflection : MonoBehaviour {
        [Tooltip("The dancer's skeleton root.")]
        [SerializeField] private Transform _source;
        [Tooltip("The same skeleton root in the reflected model.")]
        [SerializeField] private Transform _copy;

        private Transform[] _sourceBones;
        private Transform[] _copyBones;

        private void Awake() {
            _sourceBones = _source.GetComponentsInChildren<Transform>(true);
            _copyBones = _copy.GetComponentsInChildren<Transform>(true);
            if (_sourceBones.Length == _copyBones.Length)
                return;

            Debug.LogError($"Menu skit: {_source.name} and its reflection have different bones.", this);
            enabled = false;
        }

        private void LateUpdate() {
            for (int i = 0; i < _sourceBones.Length; i++) {
                _sourceBones[i].GetLocalPositionAndRotation(out Vector3 position, out Quaternion rotation);
                _copyBones[i].SetLocalPositionAndRotation(position, rotation);
            }
        }
    }
}
