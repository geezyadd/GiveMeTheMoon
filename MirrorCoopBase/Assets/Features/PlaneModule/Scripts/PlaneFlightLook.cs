using UnityEngine;

namespace Features.PlaneModule {
    // What is seen of the way the plane flies, on every peer: the flaps move with its turns, the wing tips leave trails in
    // hard ones and in a boost, the exhaust burns in a boost. The dust all around is only for its pilot.
    public sealed class PlaneFlightLook : MonoBehaviour {
        [SerializeField] private PlaneWings _wings;
        [Header("Flaps")]
        [SerializeField] private PlaneFlap[] _flaps;
        [SerializeField, Range(0f, 60f)] private float _mostFlapDegrees = 28f;
        [Tooltip("The pitch, yaw and roll that move the flaps all the way, degrees a second.")]
        [SerializeField] private Vector3 _fullTurn = new(60f, 60f, 180f);
        [Header("Wing tip trails")]
        [SerializeField] private PlaneTrail _leftTip;
        [SerializeField] private PlaneTrail _rightTip;
        [Tooltip("The trails show from this share of a full turn or roll.")]
        [SerializeField, Range(0f, 1f)] private float _tipsFrom = 0.45f;
        [Tooltip("How strong they are in a boost flown straight.")]
        [SerializeField, Range(0f, 1f)] private float _tipsInBoost = 0.45f;
        [Header("Boost")]
        [SerializeField] private ParticleSystem[] _exhausts;
        [Header("The pilot's own")]
        [Tooltip("Dust hanging in space all around.")]
        [SerializeField] private ParticleSystem _dust;

        private readonly PlaneTurnRate _turnRate = new();

        // 0: the usual speed, 1: the full boost.
        public float BoostShare { get; set; }

        private void LateUpdate() {
            _turnRate.Step(transform.rotation, Time.deltaTime);
            Vector3 degrees = _turnRate.Degrees;
            Vector3 turn = new(degrees.x / _fullTurn.x, degrees.y / _fullTurn.y, degrees.z / _fullTurn.z);
            foreach (PlaneFlap flap in _flaps)
                flap.Show(turn, _mostFlapDegrees);

            float tips = TipStrength(turn, BoostShare);
            ShowTip(_leftTip, PlaneWingSides.Left, tips);
            ShowTip(_rightTip, PlaneWingSides.Right, tips);
            ShowExhausts();
        }

        // The pilot's peer, as the plane takes off and as they leave it.
        public void ShowAir(bool isOn) {
            if (isOn)
                _dust.Play();
            else
                _dust.Stop();
        }

        // The trail of a torn off wing ends, and is gone together with the wing.
        private void ShowTip(PlaneTrail tip, PlaneWingSides side, float strength) {
            if (tip != null)
                tip.Show((_wings.Lost & side) == 0 ? strength : 0f);
        }

        private void ShowExhausts() {
            const float burnsFrom = 0.05f;
            foreach (ParticleSystem exhaust in _exhausts) {
                if (BoostShare > burnsFrom && exhaust.isEmitting == false)
                    exhaust.Play();
                else if (BoostShare <= burnsFrom && exhaust.isEmitting)
                    exhaust.Stop();
            }
        }

        private float TipStrength(Vector3 turn, float boost) {
            float hardest = Mathf.Max(new Vector2(turn.x, turn.y).magnitude, Mathf.Abs(turn.z));
            return Mathf.Max(Mathf.InverseLerp(_tipsFrom, 1f, hardest), boost * _tipsInBoost);
        }
    }
}
