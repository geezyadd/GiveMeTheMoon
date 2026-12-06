using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // A shower in flight: its meteors, each set when it launches, and per meteor the health left, whether it is over
    // (hit, shot down, flown past or never launched) and where it was at the last check. Every peer keeps one; only
    // the server's decides launches, hits and kills.
    public sealed class MeteorShower {
        private readonly bool[] _isLaunched;
        private readonly float[] _health;
        private readonly bool[] _isOver;
        private readonly Vector3[] _lastPositions;

        public int Id { get; }
        // A meteor not launched this many seconds after the shower started never will be (the server dropped it).
        public double PendingUntil { get; }
        public MeteorLaunch[] Meteors { get; }
        public int Count => Meteors.Length;

        public MeteorShower(int id, int count, double pendingUntil) {
            Id = id;
            PendingUntil = pendingUntil;
            Meteors = new MeteorLaunch[count];
            _isLaunched = new bool[count];
            _health = new float[count];
            _isOver = new bool[count];
            _lastPositions = new Vector3[count];
        }

        public void Launch(int index, MeteorLaunch meteor) {
            Meteors[index] = meteor;
            _isLaunched[index] = true;
            _lastPositions[index] = meteor.Start;
        }

        public bool HasLaunch(int index) =>
            _isLaunched[index];

        public bool IsOver(int index) =>
            _isOver[index];

        public bool IsLaunched(int index, double now) =>
            _isLaunched[index] && now >= Meteors[index].LaunchTime;

        // In the air now: launched, not over and not past its aim point by more than the seconds after it.
        public bool IsFlying(int index, double now, float afterAimSeconds) =>
            !_isOver[index] && IsLaunched(index, now) && now <= EndTime(index, afterAimSeconds);

        public bool IsDone(double now, float afterAimSeconds) {
            for (int i = 0; i < Meteors.Length; i++) {
                if (_isOver[i])
                    continue;

                if (_isLaunched[i] ? now <= EndTime(i, afterAimSeconds) : now <= PendingUntil)
                    return false;
            }

            return true;
        }

        private double EndTime(int index, float afterAimSeconds) =>
            Meteors[index].LaunchTime + Meteors[index].FlightSeconds + afterAimSeconds;

        public void SetHealth(int index, float health) =>
            _health[index] = health;

        // Takes the damage; true when this hit used the last of its health.
        public bool TakeDamage(int index, float damage) {
            if (_isOver[index])
                return false;

            _health[index] -= damage;
            return _health[index] <= 0f;
        }

        public void End(int index) =>
            _isOver[index] = true;

        public Vector3 GetLastPosition(int index) =>
            _lastPositions[index];

        public void SetLastPosition(int index, Vector3 position) =>
            _lastPositions[index] = position;

        // A floating-origin shift: the launched meteors fly on along the same lines in the shifted world.
        public void Shift(Vector3 delta) {
            for (int i = 0; i < Meteors.Length; i++) {
                if (!_isLaunched[i])
                    continue;

                Meteors[i].Start += delta;
                _lastPositions[i] += delta;
            }
        }
    }
}
