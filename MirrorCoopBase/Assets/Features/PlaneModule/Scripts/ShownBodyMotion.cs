using System.Collections.Generic;
using UnityEngine;

namespace Features.PlaneModule {
    // How the bones of the player's own body, as it is drawn, turn from frame to frame: the figure that takes its place goes
    // on with that.
    public sealed class ShownBodyMotion {
        private readonly Transform _model;
        private readonly Transform[] _bones;
        private readonly Quaternion[] _local;
        private readonly Quaternion[] _world;
        private readonly Vector3[] _localSpeeds;
        private readonly Vector3[] _worldSpeeds;
        private readonly Dictionary<string, int> _indices = new();
        private float _sampledAt = float.NegativeInfinity;

        public Transform Model => _model;

        public ShownBodyMotion(Transform model) {
            _model = model;
            _bones = model.GetComponentsInChildren<Transform>(true);
            _local = new Quaternion[_bones.Length];
            _world = new Quaternion[_bones.Length];
            _localSpeeds = new Vector3[_bones.Length];
            _worldSpeeds = new Vector3[_bones.Length];
            for (int i = 0; i < _bones.Length; i++) {
                _indices.TryAdd(_bones[i].name, i);
                _local[i] = _bones[i].localRotation;
                _world[i] = _bones[i].rotation;
            }
        }

        // Every frame while the body is drawn.
        public void Sample(float time) {
            float seconds = time - _sampledAt;
            for (int i = 0; i < _bones.Length; i++) {
                Quaternion local = _bones[i].localRotation;
                Quaternion world = _bones[i].rotation;
                _localSpeeds[i] = BoneTurn.Speed(_local[i], local, seconds);
                _worldSpeeds[i] = BoneTurn.Speed(_world[i], world, seconds);
                _local[i] = local;
                _world[i] = world;
            }

            _sampledAt = time;
        }

        // Against the bone's parent.
        public Vector3 LocalSpeed(string bone) =>
            _indices.TryGetValue(bone, out int index) ? _localSpeeds[index] : Vector3.zero;

        public Vector3 WorldSpeed(string bone) =>
            _indices.TryGetValue(bone, out int index) ? _worldSpeeds[index] : Vector3.zero;
    }
}
