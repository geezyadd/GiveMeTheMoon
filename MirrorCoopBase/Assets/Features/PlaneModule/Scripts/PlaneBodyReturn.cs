using System.Collections.Generic;
using UnityEngine;

namespace Features.PlaneModule {
    // After the ride: the player's own body wakes from a standstill, in a pose of its own and for a frame or two without moving.
    // So the figure stays in sight a moment longer, goes on as it flew and eases into the body, which is not drawn until then.
    public sealed class PlaneBodyReturn {
        public const float Seconds = 0.3f;

        private readonly PlanePilotFigure _figure;
        private readonly Renderer[] _bodyRenderers;
        private readonly Transform[] _bones;
        private readonly Transform[] _targets;
        private readonly Vector3[] _placesFrom;
        private readonly Quaternion[] _turnsFrom;
        private readonly Vector3 _velocity;
        private readonly float _startedAt;
        private Vector3 _hipsFrom;

        public PlaneBodyReturn(PlanePilotFigure figure, Transform model, Vector3 velocity) {
            _figure = figure;
            _velocity = velocity;
            _startedAt = Time.time;
            _bones = figure.StopClips();
            _hipsFrom = _bones[0].position;
            _targets = new Transform[_bones.Length];
            _placesFrom = new Vector3[_bones.Length];
            _turnsFrom = new Quaternion[_bones.Length];
            Dictionary<string, Transform> body = PlanePilotFigure.BonesByName(model);
            for (int i = 0; i < _bones.Length; i++) {
                body.TryGetValue(_bones[i].name, out _targets[i]);
                _placesFrom[i] = _bones[i].localPosition;
                _turnsFrom[i] = i == 0 ? _bones[i].rotation : _bones[i].localRotation;
            }

            _bodyRenderers = model.GetComponentsInChildren<Renderer>(true);
            HideBody(true);
        }

        public void Shift(Vector3 delta) =>
            _hipsFrom += delta;

        // Every frame, after the body has moved. True once the body is seen again.
        public bool Step() {
            float seconds = Time.time - _startedAt;
            if (seconds >= Seconds || _figure == null || _targets[0] == null) {
                End();
                return true;
            }

            float share = Mathf.SmoothStep(0f, 1f, seconds / Seconds);
            Vector3 ahead = _hipsFrom + _velocity * seconds;
            _bones[0].SetPositionAndRotation(Vector3.Lerp(ahead, _targets[0].position, share),
                Quaternion.Slerp(_turnsFrom[0], _targets[0].rotation, share));
            for (int i = 1; i < _bones.Length; i++) {
                if (_targets[i] == null)
                    continue;

                Quaternion from = _figure.CarriedTurn(i, seconds) * _turnsFrom[i];
                _bones[i].SetLocalPositionAndRotation(Vector3.Lerp(_placesFrom[i], _targets[i].localPosition, share),
                    Quaternion.Slerp(from, _targets[i].localRotation, share));
            }

            return false;
        }

        public void End() {
            HideBody(false);
            if (_figure != null)
                Object.Destroy(_figure.gameObject);
        }

        // Not the renderers' own switch: the body's owner keeps that one.
        private void HideBody(bool isHidden) {
            foreach (Renderer part in _bodyRenderers)
                if (part != null)
                    part.forceRenderingOff = isHidden;
        }
    }
}
