using System.Collections.Generic;
using UnityEngine;

namespace Features.DroneModule {
    // Which rock or crystal drop each drone is busy with, so two drones never go for the same one, and which no drone can
    // get to for now. Server only.
    public sealed class DroneTargetClaims {
        private readonly HashSet<object> _claimed = new();
        private readonly Dictionary<object, float> _unreachableUntil = new();

        public bool IsClaimed(object target) =>
            _claimed.Contains(target) || IsUnreachable(target);

        public void Claim(object target) =>
            _claimed.Add(target);

        public void Release(object target) {
            if (target != null)
                _claimed.Remove(target);
        }

        // Nobody goes for it for so long.
        public void LeaveAlone(object target, float seconds) =>
            _unreachableUntil[target] = Time.time + seconds;

        private bool IsUnreachable(object target) {
            if (_unreachableUntil.TryGetValue(target, out float until) == false)
                return false;
            if (Time.time < until)
                return true;

            _unreachableUntil.Remove(target);
            return false;
        }
    }
}
