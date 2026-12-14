using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // The holder's arm while drilling: it leans into the drill (reaches a little further) and jerks with smooth noise,
    // both fading in with the drilling and settling after it. Pure: the drill's feel reads it and the hand's grip moves
    // the arm, so the drill in the hand jerks with the hand.
    public sealed class DrillArmShake {
        // Separate noise rows, so pitch, wrist and reach do not move together.
        private const float ROW_PITCH = 3.1f;
        private const float ROW_WRIST = 17.7f;
        private const float ROW_REACH = 41.3f;

        private readonly float _settleSeconds;
        private readonly float _frequency;
        private readonly float _pitchDegrees;
        private readonly float _wristDegrees;
        private readonly float _reachShare;
        private readonly float _pushShare;

        private float _noiseTime;

        // 0: still, 1: drilling at full shake.
        public float Weight { get; private set; }
        public float PitchDegrees => Signed(ROW_PITCH) * _pitchDegrees * Weight;
        public float WristDegrees => Signed(ROW_WRIST) * _wristDegrees * Weight;
        public float ReachScale => 1f + (_pushShare + Signed(ROW_REACH) * _reachShare) * Weight;

        public DrillArmShake(float settleSeconds, float frequency, float pitchDegrees, float wristDegrees,
                             float reachShare, float pushShare) {
            _settleSeconds = settleSeconds;
            _frequency = frequency;
            _pitchDegrees = pitchDegrees;
            _wristDegrees = wristDegrees;
            _reachShare = reachShare;
            _pushShare = pushShare;
        }

        public void Advance(bool isDrilling, float deltaTime) {
            float rate = _settleSeconds > 0f ? deltaTime / _settleSeconds : 1f;
            Weight = Mathf.MoveTowards(Weight, isDrilling ? 1f : 0f, rate);
            _noiseTime += deltaTime * _frequency;
        }

        private float Signed(float row) =>
            Mathf.Clamp(Mathf.PerlinNoise(row, _noiseTime) * 2f - 1f, -1f, 1f);
    }
}
