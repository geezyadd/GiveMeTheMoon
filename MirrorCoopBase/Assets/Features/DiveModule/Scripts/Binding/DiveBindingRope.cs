using UnityEngine;

namespace Features.DiveModule.Binding {
    // One rope of the binding bomb on one peer. One that gripped a rock flies out to it in waves, snaps taut, follows the
    // rock through the jerk and is sucked in after the blow. One that found nothing flies out, hangs there bent and is
    // sucked back into the orb, as the player's own rope does.
    [RequireComponent(typeof(LineRenderer))]
    public sealed class DiveBindingRope : MonoBehaviour {
        [SerializeField] private LineRenderer _line;
        [SerializeField, Range(2, 64)] private int _points = 24;
        [Header("Waves")]
        [Tooltip("How far the rope swings aside as it flies out, a share of its length.")]
        [SerializeField, Min(0f)] private float _flyWaveShare = 0.09f;
        [Tooltip("How far it trembles once it is taut, metres.")]
        [SerializeField, Min(0f)] private float _tautTremble = 0.12f;
        [SerializeField, Min(0f)] private float _bends = 1.6f;
        [Tooltip("How fast the waves run, turns a second.")]
        [SerializeField, Min(0f)] private float _waveSpeed = 5f;
        [Tooltip("How much wider the rope is during the jerk, times.")]
        [SerializeField, Min(1f)] private float _tugWidth = 1.7f;
        [Tooltip("The rope is sucked into the orb after the blow in this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _afterSeconds = 0.14f;
        [Header("Found nothing")]
        [SerializeField, Min(0.01f)] private float _missFlySeconds = 0.2f;
        [SerializeField, Min(0f)] private float _missHangSeconds = 0.16f;
        [SerializeField, Min(0.01f)] private float _missBackSeconds = 0.45f;
        [Tooltip("How far it bows while it hangs, a share of its length.")]
        [SerializeField, Min(0f)] private float _missBowShare = 0.16f;
        [Tooltip("How far its loose end whips aside while it is pulled in, a share of its length.")]
        [SerializeField, Min(0f)] private float _missWhipShare = 0.07f;
        [Tooltip("How much of its bow is pulled straight on the way in.")]
        [SerializeField, Range(0f, 1f)] private float _missStraighten = 0.7f;

        private DiveBindingSlamShape _slam;
        private Transform _rock;
        private Vector3 _center;
        private Vector3 _end;
        private Vector3 _aside;
        private float _width;
        private float _age;

        public float MissSeconds => _missFlySeconds + _missHangSeconds + _missBackSeconds;
        public float AfterSeconds => _afterSeconds;

        private bool IsMiss => _slam == null;

        public void Grip(Vector3 center, Transform rock, DiveBindingSlamShape slam) {
            _rock = rock;
            _slam = slam;
            Begin(center, rock.position);
        }

        public void Miss(Vector3 center, Vector3 end) =>
            Begin(center, end);

        private void Begin(Vector3 center, Vector3 end) {
            _center = center;
            _end = end;
            _aside = DiveBindingRopeShape.AsideOf(end - center, Random.onUnitSphere);
            _width = _line.widthMultiplier;
            _line.useWorldSpace = true;
            _line.positionCount = _points;
            Show();
        }

        private void LateUpdate() {
            _age += Time.deltaTime;
            if (_age >= (IsMiss ? MissSeconds : _slam.BounceStart + _afterSeconds)) {
                Destroy(gameObject);
                return;
            }

            Show();
        }

        private void Show() {
            if (IsMiss)
                ShowMiss();
            else
                ShowGrip();
        }

        private void ShowGrip() {
            if (_rock != null && _age < _slam.BounceStart)
                _end = _rock.position;

            float thrown = EaseOut(_age / _slam.ReachSeconds);
            float back = Mathf.Clamp01((_age - _slam.BounceStart) / _afterSeconds);
            float tug = Mathf.Clamp01((_age - _slam.TugStart) / _slam.TugSeconds);
            float length = Vector3.Distance(_center, _end);
            float loose = 1f - Mathf.Clamp01(_age / _slam.ReachSeconds);
            float wave = loose > 0f ? length * _flyWaveShare * loose : _tautTremble * (1f - tug);
            Draw(thrown * (1f - back * back), 0f, wave, Mathf.Lerp(1f, _tugWidth, tug) * (1f - back));
        }

        private void ShowMiss() {
            float length = Vector3.Distance(_center, _end);
            float back = Mathf.Clamp01((_age - _missFlySeconds - _missHangSeconds) / _missBackSeconds);
            if (back > 0f) {
                PullIn(length, back);
                return;
            }

            float extent = EaseOut(_age / _missFlySeconds);
            float hanging = Mathf.SmoothStep(0f, 1f, _age / (_missFlySeconds + _missHangSeconds));
            Draw(extent, length * _missBowShare * hanging * extent, length * _flyWaveShare * (1f - hanging), 1f);
        }

        // The orb reels the rope in: it slides into the orb along its own bend, faster and faster, the pull straightens it
        // and its loose end whips behind.
        private void PullIn(float length, float back) {
            float left = 1f - back * back;
            float bow = length * _missBowShare * (1f - _missStraighten * Mathf.SmoothStep(0f, 1f, back));
            float whip = length * _missWhipShare * Mathf.Sin(back * Mathf.PI);
            float phase = _age * _waveSpeed * Mathf.PI * 2f;
            Vector3 across = Vector3.Cross((_end - _center).normalized, _aside);
            _line.widthMultiplier = _width;
            for (int i = 0; i < _points; i++) {
                float share = (float)i / (_points - 1);
                Vector3 onRope = DiveBindingRopeShape.PointAt(_center, _end, share * left, _aside, bow, 0f, _bends, 0f);
                float swing = whip * share * share * Mathf.Sin(phase - share * Mathf.PI * 2f);
                _line.SetPosition(i, onRope + (_aside + across * 0.5f) * swing);
            }
        }

        private void Draw(float extent, float bow, float wave, float width) {
            Vector3 end = Vector3.Lerp(_center, _end, extent);
            float phase = _age * _waveSpeed * Mathf.PI * 2f;
            _line.widthMultiplier = _width * width;
            for (int i = 0; i < _points; i++)
                _line.SetPosition(i, DiveBindingRopeShape.PointAt(_center, end, (float)i / (_points - 1), _aside, bow, wave,
                    _bends, phase));
        }

        private static float EaseOut(float share) {
            float left = 1f - Mathf.Clamp01(share);
            return 1f - left * left;
        }
    }
}
