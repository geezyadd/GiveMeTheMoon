using Features.PoiDanceModule.Core;
using Mirror;
using UnityEngine;

namespace Features.PoiDanceModule {
    // Every peer: a ring around the dummy shows the round's time left as the arc still drawn (a full ring at the round's
    // start, none at its end), from the synced server times.
    public sealed class PoiDanceTimerRing : MonoBehaviour {
        private const float FULL_TURN = Mathf.PI * 2f;

        [SerializeField] private PoiDanceFloor _floor;
        [SerializeField] private LineRenderer _line;
        [SerializeField, Min(0.1f)] private float _radius = 3.5f;
        [SerializeField, Range(8, 256)] private int _segments = 96;

        private Vector3[] _points;

        private void Awake() =>
            _points = new Vector3[_segments + 1];

        private void Update() {
            float left = TimeLeftShare();
            int count = Mathf.CeilToInt(_segments * left);
            _line.enabled = count > 0;
            if (count <= 0)
                return;

            for (int i = 0; i <= count; i++) {
                float angle = FULL_TURN * left * i / count;
                _points[i] = new Vector3(Mathf.Sin(angle) * _radius, 0f, Mathf.Cos(angle) * _radius);
            }

            _line.positionCount = count + 1;
            _line.SetPositions(_points);
        }

        private float TimeLeftShare() {
            if (_floor.Phase != PoiDancePhase.Round || NetworkClient.active == false)
                return 0f;

            double length = _floor.RoundEndsAt - _floor.RoundStartsAt;
            if (length <= 0d)
                return 0f;

            double left = (_floor.RoundEndsAt - NetworkTime.time) / length;
            return Mathf.Clamp01((float)left);
        }
    }
}
