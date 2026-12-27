using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The heap of toys: the server keeps where each one lies and lets fall what has lost its support, but never onto a
    // runner nor onto the spot where they begin. Every peer moves its own copies (DioramaClaw steps them).
    public sealed class DioramaClawToys : NetworkBehaviour {
        private const float RUNNER_MARGIN = 0.45f;
        private const float START_ROOM = 2.4f;
        private const float SETTLE_SECONDS = 0.3f;

        [SerializeField] private DioramaClawToy[] _toys;
        [SerializeField] private Transform _start;
        [SerializeField, Min(0.1f)] private float _startHalfSize = 0.9f;

        private readonly SyncList<Vector3> _places = new();
        private readonly List<DioramaClawHeap.Box> _boxes = new();
        private readonly List<int> _order = new();
        private Vector3[] _homes;
        private float _nextSettleTime;

        private void Awake() {
            _homes = new Vector3[_toys.Length];
            for (int i = 0; i < _toys.Length; i++)
                _homes[i] = _toys[i].transform.localPosition;
        }

        public override void OnStartServer() {
            _places.Clear();
            _places.AddRange(_homes);
        }

        // Who joins sees them where they lie.
        public override void OnStartClient() {
            for (int i = 0; i < _places.Count; i++)
                _toys[i].Place(_places[i]);
        }

        public Transform GetLook(int toy) =>
            _toys[toy].Look;

        public float GetHeight(int toy) =>
            _toys[toy].Height;

        // Every physics step. Where the held one hangs is told by the claw.
        public void Step(int held, Vector3 heldPlace) {
            for (int i = 0; i < _places.Count; i++)
                if (i == held)
                    _toys[i].StepHeld(heldPlace, Time.fixedDeltaTime);
                else
                    _toys[i].StepFree(_places[i], Time.fixedDeltaTime);
        }

        [Server]
        public void ServerReturnHome() {
            for (int i = 0; i < _homes.Length; i++)
                _places[i] = _homes[i];
        }

        // The highest toy at the spot and its top. False = there is none.
        [Server]
        public bool ServerFindTop(Vector2 spot, out int toy, out float top) {
            ReadBoxes();
            toy = DioramaClawHeap.FindTop(_boxes, spot, DioramaClawState.EMPTY);
            top = toy < 0 ? 0f : _boxes[toy].Top;
            return toy >= 0;
        }

        // Whether a toy lies over that point.
        [Server]
        public bool ServerIsCovered(Vector3 local) {
            ReadBoxes();
            foreach (DioramaClawHeap.Box box in _boxes)
                if (box.Place.y > local.y && box.Covers(new Vector2(local.x, local.z)))
                    return true;

            return false;
        }

        // Lets the held toy go at its place. False = it would land on a runner, on their start or too high.
        [Server]
        public bool ServerTryRelease(int toy, Vector3 place, IReadOnlyList<Vector3> runners) {
            ReadBoxes();
            var spot = new Vector2(place.x, place.z);
            float rest = DioramaClawHeap.GetRest(_boxes, toy, spot, place.y, DioramaClawState.EMPTY);
            // Nothing may lie so high that what the claw carries would go through it.
            if (rest > place.y - GetHeight(toy) + 0.05f || IsBlocked(toy, spot, rest, place.y, runners))
                return false;

            _places[toy] = new Vector3(spot.x, rest, spot.y);
            return true;
        }

        // What has nothing under it falls, the lowest first.
        [Server]
        public void ServerSettle(int held, IReadOnlyList<Vector3> runners) {
            if (Time.time < _nextSettleTime)
                return;

            _nextSettleTime = Time.time + SETTLE_SECONDS;
            ReadBoxes();
            _order.Clear();
            for (int i = 0; i < _places.Count; i++)
                if (i != held)
                    _order.Add(i);
            _order.Sort((a, b) => _places[a].y.CompareTo(_places[b].y));

            foreach (int toy in _order) {
                Vector3 place = _places[toy];
                var spot = new Vector2(place.x, place.z);
                float rest = DioramaClawHeap.GetRest(_boxes, toy, spot, place.y, held);
                if (rest > place.y - 0.05f || IsBlocked(toy, spot, rest, place.y, runners))
                    continue;

                _places[toy] = new Vector3(place.x, rest, place.z);
                _boxes[toy] = new DioramaClawHeap.Box(_places[toy], _toys[toy].HalfSize, _toys[toy].Height);
            }
        }

        private bool IsBlocked(int toy, Vector2 spot, float rest, float from, IReadOnlyList<Vector3> runners) {
            var landed = new DioramaClawHeap.Box(new Vector3(spot.x, rest, spot.y), _toys[toy].HalfSize, _toys[toy].Height);
            Vector3 start = _start.localPosition;
            if (rest < START_ROOM && landed.Overlaps(new Vector2(start.x, start.z), Vector2.one * _startHalfSize))
                return true;

            // A runner under a toy that comes to lie high enough over them is fine: that is how they begin.
            foreach (Vector3 runner in runners)
                if (runner.y < from && runner.y > rest - 1.5f && landed.Covers(new Vector2(runner.x, runner.z), RUNNER_MARGIN))
                    return true;

            return false;
        }

        private void ReadBoxes() {
            _boxes.Clear();
            for (int i = 0; i < _places.Count; i++)
                _boxes.Add(new DioramaClawHeap.Box(_places[i], _toys[i].HalfSize, _toys[i].Height));
        }
    }
}
