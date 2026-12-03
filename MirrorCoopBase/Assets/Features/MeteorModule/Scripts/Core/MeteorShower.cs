using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // A shower in flight: its meteors and, per meteor, the health left, whether it is over (hit, shot down or flown
    // past) and where it was at the last check. Every peer keeps one; only the server's decides hits and kills.
    public sealed class MeteorShower {
        private readonly float[] _health;
        private readonly bool[] _isOver;
        private readonly Vector3[] _lastPositions;

        public int Id { get; }
        public Vector3 Direction { get; }
        public double WarningTime { get; }
        public MeteorLaunch[] Meteors { get; }
        public int Count => Meteors.Length;

        public double LastLaunchTime {
            get {
                double last = WarningTime;
                for (int i = 0; i < Meteors.Length; i++) {
                    if (Meteors[i].LaunchTime > last)
                        last = Meteors[i].LaunchTime;
                }

                return last;
            }
        }

        public MeteorShower(int id, Vector3 direction, double warningTime, MeteorLaunch[] meteors) {
            Id = id;
            Direction = direction;
            WarningTime = warningTime;
            Meteors = meteors;
            _health = new float[meteors.Length];
            _isOver = new bool[meteors.Length];
            _lastPositions = new Vector3[meteors.Length];
            for (int i = 0; i < meteors.Length; i++)
                _lastPositions[i] = meteors[i].Start;
        }

        public bool IsOver(int index) =>
            _isOver[index];

        public bool IsLaunched(int index, double now) =>
            now >= Meteors[index].LaunchTime;

        // In the air now: launched, not over and not past its life.
        public bool IsFlying(int index, double now, float lifeSeconds) =>
            !_isOver[index] && IsLaunched(index, now) && now <= Meteors[index].LaunchTime + lifeSeconds;

        public bool IsDone(double now, float lifeSeconds) {
            for (int i = 0; i < Meteors.Length; i++) {
                if (!_isOver[i] && now <= Meteors[i].LaunchTime + lifeSeconds)
                    return false;
            }

            return true;
        }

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

        // A floating-origin shift: the meteors fly on along the same lines in the shifted world.
        public void Shift(Vector3 delta) {
            for (int i = 0; i < Meteors.Length; i++) {
                Meteors[i].Start += delta;
                _lastPositions[i] += delta;
            }
        }
    }
}
