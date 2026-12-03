using Features.PoiPathModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiEyeModule {
    // Every peer: the eye's laser. A bolt leaves the eye at the shot's server time and flies at the target as this peer
    // shows it; where the server says the shot arrived, a bright trail from the eye to that place stays and fades. The
    // trails are children of the point and drawn in its axes, so they stay put and move with a world shift. The bolts
    // and trails are the prefab's own lines, reused.
    public sealed class PoiEyeShotView : MonoBehaviour {
        [SerializeField] private PoiEye _poiEye;
        [Tooltip("World-space lines of two points, one per bolt that can fly at once.")]
        [SerializeField] private LineRenderer[] _bolts = new LineRenderer[0];
        [Tooltip("Local-space lines of two points under the point's root, one per trail that can burn at once.")]
        [SerializeField] private LineRenderer[] _trails = new LineRenderer[0];

        private IPoiEyePlayerFinder _poiEyePlayerFinder;
        private PoiEyeConfiguration _poiEyeConfiguration;
        private string[] _boltTargets;
        private double[] _boltFiresAt;
        private Vector3[] _boltHeads;
        private Vector3[] _boltAims;
        private double[] _trailStartedAt;
        private Color[] _trailColors;

        [Inject]
        private void InjectDependencies(IPoiEyePlayerFinder poiEyePlayerFinder, PoiEyeConfiguration poiEyeConfiguration) {
            _poiEyePlayerFinder = poiEyePlayerFinder;
            _poiEyeConfiguration = poiEyeConfiguration;
        }

        private void Awake() {
            _boltTargets = new string[_bolts.Length];
            _boltFiresAt = new double[_bolts.Length];
            _boltHeads = new Vector3[_bolts.Length];
            _boltAims = new Vector3[_bolts.Length];
            _trailStartedAt = new double[_trails.Length];
            _trailColors = new Color[_trails.Length];
            for (int i = 0; i < _trails.Length; i++)
                _trailColors[i] = _trails[i].startColor;
        }

        private void OnEnable() {
            _poiEye.OnShotShown += OnShotShown;
            _poiEye.OnHitShown += OnHitShown;
        }

        private void OnDisable() {
            _poiEye.OnShotShown -= OnShotShown;
            _poiEye.OnHitShown -= OnHitShown;
        }

        private void LateUpdate() {
            double now = NetworkTime.time;
            for (int i = 0; i < _bolts.Length; i++)
                FlyBolt(i, now);

            for (int i = 0; i < _trails.Length; i++)
                FadeTrail(i, now);
        }

        private void FlyBolt(int index, double now) {
            LineRenderer bolt = _bolts[index];
            if (bolt.gameObject.activeSelf == false)
                return;

            if (now < _boltFiresAt[index]) {
                bolt.enabled = false;
                _boltHeads[index] = _poiEye.Eye.position;
                return;
            }

            if (_poiEyePlayerFinder.TryFind(_boltTargets[index], out Transform target))
                _boltAims[index] = target.position;

            Vector3 head = Vector3.MoveTowards(_boltHeads[index], _boltAims[index], _poiEyeConfiguration.ShotSpeed * Time.deltaTime);
            _boltHeads[index] = head;
            if (head == _boltAims[index]) {
                bolt.gameObject.SetActive(false);
                return;
            }

            bolt.enabled = true;
            bolt.SetPosition(0, Vector3.MoveTowards(head, _poiEye.Eye.position, _poiEyeConfiguration.BoltLength));
            bolt.SetPosition(1, head);
        }

        private void FadeTrail(int index, double now) {
            LineRenderer trail = _trails[index];
            if (trail.gameObject.activeSelf == false)
                return;

            float left = 1f - (float)((now - _trailStartedAt[index]) / _poiEyeConfiguration.TrailSeconds);
            if (left <= 0f) {
                trail.gameObject.SetActive(false);
                return;
            }

            Color color = _trailColors[index];
            color.a *= left;
            trail.startColor = color;
            trail.endColor = color;
        }

        private void OnShotShown(string targetId, double firesAt) {
            int index = FreeIndex(_bolts);
            _boltTargets[index] = targetId;
            _boltFiresAt[index] = firesAt;
            _boltHeads[index] = _poiEye.Eye.position;
            _boltAims[index] = _poiEye.Eye.position;
            _bolts[index].enabled = false;
            _bolts[index].gameObject.SetActive(true);
        }

        private void OnHitShown(Vector3 center) {
            int index = FreeIndex(_trails);
            PoiPathFrame frame = _poiEye.Path.Frame;
            Transform space = _trails[index].transform;
            _trails[index].SetPosition(0, space.InverseTransformPoint(_poiEye.Eye.position));
            _trails[index].SetPosition(1, space.InverseTransformPoint(frame.ToWorld(center)));
            _trails[index].startColor = _trailColors[index];
            _trails[index].endColor = _trailColors[index];
            _trailStartedAt[index] = NetworkTime.time;
            _trails[index].gameObject.SetActive(true);
        }

        // A free line, or the first one when all are busy (a new shot wins over an old one).
        private static int FreeIndex(LineRenderer[] lines) {
            for (int i = 0; i < lines.Length; i++) {
                if (lines[i].gameObject.activeSelf == false)
                    return i;
            }

            return 0;
        }
    }
}
