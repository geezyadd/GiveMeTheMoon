using System.Collections.Generic;
using Features.ScreenShakeModule;
using Features.VfxModule;
using Mirror;
using UnityEngine;

namespace Features.DiveModule.Binding {
    // The orb of a bomb that throws ropes (the binding bomb, the roped hole) after it went off, on one peer: it stays where it is with the ropes coming out of it, swells as
    // it throws and jerks them, shows the rocks' blow, and shrinks away once every rope is back in it.
    public sealed class DiveBindingOrb : MonoBehaviour {
        [Tooltip("The orb itself; it is scaled and turned.")]
        [SerializeField] private Transform _orb;
        [SerializeField] private DiveBindingRope _ropePrefab;
        [Tooltip("How much bigger the orb is as it throws the ropes and at the blow, a share of its size.")]
        [SerializeField, Min(0f)] private float _swell = 0.5f;
        [SerializeField, Min(0.01f)] private float _swellSeconds = 0.25f;
        [SerializeField] private float _turnDegreesPerSecond = 420f;
        [Tooltip("The orb shrinks to nothing in this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _shrinkSeconds = 0.3f;
        [Header("Found nothing")]
        [Tooltip("The ropes thrown when there is no rock around.")]
        [SerializeField, Min(0)] private int _missRopes = 7;
        [Tooltip("How far they reach, metres.")]
        [SerializeField, Min(0f)] private float _missMinLength = 6f;
        [SerializeField, Min(0f)] private float _missMaxLength = 10f;
        [Header("The blow")]
        [SerializeField] private VfxDefinition _flash;
        [SerializeField, Min(0f)] private float _flashScale = 4f;
        [SerializeField] private VfxDefinition _sparks;
        [SerializeField, Min(0f)] private float _sparksScale = 2f;
        [SerializeField] private ScreenShakeProfile _shake;
        [Tooltip("The shake is gone for a player this far away, metres.")]
        [SerializeField, Min(1f)] private float _shakeDistance = 60f;

        private IVfxService _vfx;
        private IScreenShakeService _screenShake;
        private Vector3 _size;
        private float _age;
        private float _swelledAt;
        private float _blowTime;
        private float _shrinkTime;
        private bool _isStruck;

        // An orb goes off on this peer: its ropes catch these rocks, or fly out into the empty when there are none.
        public static void GoOff(DiveBindingOrb prefab, Vector3 center, uint[] rockIds, int seed, DiveBindingSlamShape slam,
            IVfxService vfx, IScreenShakeService screenShake) {
            DiveBindingOrb orb = Instantiate(prefab, center, Quaternion.identity);
            if (rockIds.Length == 0) {
                orb.Miss(seed);
                return;
            }

            List<Transform> rocks = new();
            foreach (uint id in rockIds)
                if (NetworkClient.spawned.TryGetValue(id, out NetworkIdentity rock))
                    rocks.Add(rock.transform);

            orb.Grip(rocks, slam, vfx, screenShake);
        }

        private void Grip(IReadOnlyList<Transform> rocks, DiveBindingSlamShape slam, IVfxService vfx, IScreenShakeService screenShake) {
            _vfx = vfx;
            _screenShake = screenShake;
            for (int i = 0; i < rocks.Count; i++)
                Instantiate(_ropePrefab, transform).Grip(transform.position, rocks[i], slam);

            _blowTime = slam.BlowTime;
            _shrinkTime = slam.BounceStart + _ropePrefab.AfterSeconds;
        }

        // The seed gives every peer the same ropes.
        private void Miss(int seed) {
            System.Random random = new(seed);
            Quaternion turn = Quaternion.Euler(Between(random, 0f, 360f), Between(random, 0f, 360f), Between(random, 0f, 360f));
            for (int i = 0; i < _missRopes; i++) {
                Vector3 way = turn * DirectionOf(i, _missRopes) * Between(random, _missMinLength, _missMaxLength);
                Instantiate(_ropePrefab, transform).Miss(transform.position, transform.position + way);
            }

            _isStruck = true;
            _shrinkTime = _ropePrefab.MissSeconds;
        }

        private void Awake() =>
            _size = _orb.localScale;

        private void Update() {
            _age += Time.deltaTime;
            if (_age >= _shrinkTime + _shrinkSeconds) {
                Destroy(gameObject);
                return;
            }

            if (_isStruck == false && _age >= _blowTime)
                Strike();

            float swell = 1f - Mathf.Clamp01((_age - _swelledAt) / _swellSeconds);
            float left = 1f - Mathf.SmoothStep(0f, 1f, (_age - _shrinkTime) / _shrinkSeconds);
            _orb.localScale = _size * ((1f + _swell * swell * swell) * left);
            _orb.Rotate(new Vector3(0.4f, 1f, 0.2f), _turnDegreesPerSecond * Time.deltaTime, Space.Self);
        }

        private void Strike() {
            _isStruck = true;
            _swelledAt = _age;
            Vector3 center = transform.position;
            if (_flash != null)
                _vfx.Play(_flash, center, Quaternion.identity, _flashScale);
            if (_sparks != null)
                _vfx.Play(_sparks, center, Quaternion.identity, _sparksScale);
            Camera view = Camera.main;
            if (view != null)
                _screenShake.Shake(_shake, 1f - Vector3.Distance(view.transform.position, center) / _shakeDistance);
        }

        // Spread evenly over a ball.
        private static Vector3 DirectionOf(int index, int count) {
            float height = 1f - 2f * (index + 0.5f) / count;
            float around = index * Mathf.PI * (3f - Mathf.Sqrt(5f));
            float width = Mathf.Sqrt(1f - height * height);
            return new Vector3(Mathf.Cos(around) * width, height, Mathf.Sin(around) * width);
        }

        private static float Between(System.Random random, float min, float max) =>
            Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
