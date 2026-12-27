using Features.ActiveRagdollModule;
using UnityEngine;

namespace Features.MenuSkitModule {
    // Makes a ragdoll dancer follow fast dances on the floor (a break dance): the hips go exactly along the animation, every
    // other limb gets a share of the speed it needs to catch its animated place and keeps the rest of its own, so it trails
    // and swings but never snaps. The player's spring follower cannot do this: its springs overshoot and flip at such turns,
    // and its hover and gravity expect feet on the floor. They are turned off on this dancer.
    public sealed class MenuSkitDancerFollower : MonoBehaviour {
        [SerializeField] private RagdollBody _body;
        [SerializeField] private AnimatedPoseSampler _sampler;
        [Tooltip("How much of the missing speed a limb gets per physics step, from the hips to the hands and feet: less is looser.")]
        [SerializeField, Range(0f, 1f)] private float _shareNearHips = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _shareAtEnds = 0.25f;
        [Tooltip("How fast a limb closes its distance to the animated place, per second.")]
        [SerializeField, Min(0f)] private float _closePerSecond = 12f;

        private Vector3[] _lastPlaces;
        private Quaternion[] _lastTurns;
        private float[] _shares;
        private bool _isTakingPose = true;

        // The body stands in the next sampled pose at once, without moving there.
        public void TakeNextPose() =>
            _isTakingPose = true;

        private void Awake() {
            int count = _body.Limbs.Count;
            _lastPlaces = new Vector3[count];
            _lastTurns = new Quaternion[count];
            _shares = new float[count];
            for (int i = 0; i < count; i++)
                _shares[i] = Mathf.Lerp(_shareNearHips, _shareAtEnds, (StepsFromHips(_body.Limbs[i]) - 1) / 3f);
        }

        private void OnEnable() =>
            _sampler.PoseSampled += Follow;

        private void OnDisable() =>
            _sampler.PoseSampled -= Follow;

        // The bones stand in the animated pose now, the rigidbodies where the body really is.
        private void Follow(float deltaTime) {
            for (int i = 0; i < _body.Limbs.Count; i++) {
                RagdollLimb limb = _body.Limbs[i];
                limb.transform.GetPositionAndRotation(out Vector3 place, out Quaternion turn);
                if (_isTakingPose)
                    Take(limb.Rigidbody, place, turn);
                else if (limb.IsRoot)
                    Carry(limb.Rigidbody, place, turn, deltaTime);
                else
                    Chase(i, limb.Rigidbody, place, turn, deltaTime);

                _lastPlaces[i] = place;
                _lastTurns[i] = turn;
            }

            _isTakingPose = false;
        }

        private static void Take(Rigidbody limb, Vector3 place, Quaternion turn) {
            limb.position = place;
            limb.rotation = turn;
            limb.linearVelocity = Vector3.zero;
            limb.angularVelocity = Vector3.zero;
        }

        // By speed and not as a kinematic body: the sampler puts every bone back on its rigidbody after this, and that
        // cancels a kinematic move, so the hips stood still and then jumped.
        private static void Carry(Rigidbody hips, Vector3 place, Quaternion turn, float deltaTime) {
            hips.linearVelocity = (place - hips.position) / deltaTime;
            hips.angularVelocity = TurnBetween(hips.rotation, turn) / deltaTime;
        }

        private void Chase(int index, Rigidbody limb, Vector3 place, Quaternion turn, float deltaTime) {
            Vector3 speed = (place - _lastPlaces[index]) / deltaTime + (place - limb.position) * _closePerSecond;
            Vector3 spin = TurnBetween(_lastTurns[index], turn) / deltaTime + TurnBetween(limb.rotation, turn) * _closePerSecond;
            limb.linearVelocity = Vector3.Lerp(limb.linearVelocity, speed, _shares[index]);
            limb.angularVelocity = Vector3.Lerp(limb.angularVelocity, spin, _shares[index]);
        }

        // The shortest turn from one rotation to another: its axis, as long as its angle in radians.
        private static Vector3 TurnBetween(Quaternion from, Quaternion to) {
            (to * Quaternion.Inverse(from)).ToAngleAxis(out float degrees, out Vector3 axis);
            if (degrees > 180f)
                degrees -= 360f;
            return Mathf.Abs(degrees) < 0.001f ? Vector3.zero : axis * (degrees * Mathf.Deg2Rad);
        }

        private static int StepsFromHips(RagdollLimb limb) {
            int steps = 0;
            for (RagdollLimb parent = limb.Parent; parent != null; parent = parent.Parent)
                steps++;
            return steps;
        }
    }
}
