using System;
using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule.Death {
    // Shows the crystals left in space on every peer: they burst out of the body or the rock, hang, and fly into whoever takes them one
    // after another, like the crystals of a broken rock. A crew with full pockets leaves thousands of them behind, so a
    // hanging one is data drawn in batches, not an object. It runs after everything else: it also draws the flying crystals,
    // which add themselves to the same batches in this frame.
    [DefaultExecutionOrder(1000)]
    public sealed class DiveDroppedCrystalsView : MonoBehaviour {
        private const float STRENGTH = 1f;
        // The view is taken before the camera's last move of the frame: a drop this far outside it is drawn too, a share of
        // its distance.
        private const float VIEW_MARGIN = 0.15f;
        private const int VIEW_PLANES = 6;

        [SerializeField] private DiveDroppedCrystals _dropped;
        [SerializeField] private DiveCrystalCollect _collect;
        [Tooltip("The crystal prefabs, 1 m long each.")]
        [SerializeField] private DiveCrystalFlight[] _crystals = Array.Empty<DiveCrystalFlight>();
        [Tooltip("How long a dead player's crystal is, metres: a random length in this range. A rock's have their own.")]
        [SerializeField] private Vector2 _length = new(0.5f, 0.9f);
        [Tooltip("How far from the body, or the rock's edge, the crystals hang, metres: a random distance in this range.")]
        [SerializeField] private Vector2 _spread = new(0.8f, 2.5f);
        [Tooltip("Taken crystals leave one after another, all of them within this long, seconds.")]
        [SerializeField, Min(0f)] private float _leaveSeconds = 1.2f;

        [Tooltip("A crystal 1 m long is seen from this far, metres; a longer one from farther, a shorter one from nearer.")]
        [SerializeField, Min(1f)] private float _sightMetersPerMeter = 150f;

        private readonly Dictionary<int, DiveHangingDrop> _shown = new();
        private readonly List<int> _gone = new();
        private readonly Plane[] _planes = new Plane[VIEW_PLANES];
        private DiveAsteroidFieldConfiguration _configuration;
        private DiveCrystalCountModel _count;
        private DiveCrystalDrawer _drawer;
        private DiveCrystalFlightPool _pool;
        private int[] _looks;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveCrystalCountModel count,
            DiveCrystalDrawer drawer, DiveCrystalFlightPool pool) {
            _configuration = configuration;
            _count = count;
            _pool = pool;
            _drawer = drawer;
            _looks = Array.ConvertAll(_crystals, drawer.LookOf);
        }

        private void OnEnable() {
            _dropped.Dropped += OnDropped;
            _dropped.PickedUp += OnPickedUp;
        }

        private void OnDisable() {
            _dropped.Dropped -= OnDropped;
            _dropped.PickedUp -= OnPickedUp;
        }

        private void Update() {
            foreach (KeyValuePair<int, DiveHangingDrop> pair in _shown) {
                while (pair.Value.TryLeave(Time.time, out DiveHangingCrystal crystal, out uint takerNetId))
                    Send(crystal, pair.Value.AgeAt(Time.time), takerNetId);
                if (pair.Value.IsEmpty)
                    _gone.Add(pair.Key);
            }

            foreach (int id in _gone)
                _shown.Remove(id);
            _gone.Clear();
        }

        private void LateUpdate() {
            Camera view = Camera.main;
            if (view != null && _shown.Count > 0)
                AddSeen(view);
            _drawer.Draw();
        }

        private void AddSeen(Camera view) {
            GeometryUtility.CalculateFrustumPlanes(view, _planes);
            Vector3 eye = view.transform.position;
            foreach (DiveHangingDrop drop in _shown.Values) {
                float distance = Vector3.Distance(drop.Point, eye);
                float share = DiveCrystalSightRule.ShownShare(distance, drop.SightMeters);
                if (share > 0f && IsInView(drop.Point, drop.Radius + distance * VIEW_MARGIN))
                    Add(drop, drop.AgeAt(Time.time), share);
            }
        }

        // Like a flying crystal's beat (DiveCrystalLook), so one turns into the other in plain sight.
        private void Add(DiveHangingDrop drop, float age, float shownShare) {
            float bounces = _configuration.CrystalBouncesPerSecond;
            float settle = _configuration.CrystalBounceSettleSeconds;
            Vector3 scale = DiveCrystalBeat.Scale(DiveCrystalBeat.Stretch(age, _configuration.CrystalBounceStretch, bounces, settle))
                * shownShare;
            float glow = DiveCrystalBeat.Glow(age, 0f, bounces, settle);
            for (int i = 0; i < drop.Crystals.Count; i++) {
                DiveHangingCrystal crystal = drop.Crystals[i];
                _drawer.Add(_looks[crystal.Look], crystal.PositionAt(age, _configuration.CrystalSlowdownSeconds),
                    crystal.RotationAt(age), scale * crystal.Length, glow);
            }
        }

        private bool IsInView(Vector3 point, float radius) {
            for (int i = 0; i < VIEW_PLANES; i++)
                if (_planes[i].GetDistanceToPoint(point) < -radius)
                    return false;

            return true;
        }

        private void OnDropped(DiveCrystalDrop drop) {
            Vector2 length = drop.Length == Vector2.zero ? _length : drop.Length;
            List<DiveHangingCrystal> crystals = new(drop.Count);
            Quaternion turn = Random.rotationUniform;
            for (int i = 0; i < drop.Count; i++)
                crystals.Add(Hang(drop, turn * DiveAsteroidBreakupLayout.CrystalDirection(i, drop.Count), length));

            _shown.Add(drop.Id, new DiveHangingDrop(drop.Point, drop.StartMeters + _spread.y + length.y,
                length.y * _sightMetersPerMeter, Time.time, crystals));
        }

        private DiveHangingCrystal Hang(in DiveCrystalDrop drop, Vector3 outward, Vector2 length) {
            // The throw dies down at its speed times the slowdown.
            float slowdown = Mathf.Max(_configuration.CrystalSlowdownSeconds, 0.01f);
            return new DiveHangingCrystal(Random.Range(0, _crystals.Length), Random.Range(length.x, length.y),
                drop.Point + outward * drop.StartMeters, outward * (Random.Range(_spread.x, _spread.y) / slowdown),
                Random.rotationUniform, Random.insideUnitSphere * _configuration.CrystalSpinDegreesPerSecond);
        }

        private void OnPickedUp(int id, int count, uint playerNetId) {
            if (_shown.TryGetValue(id, out DiveHangingDrop drop) == false)
                return;

            int flying = drop.Take(count, playerNetId, Time.time, _configuration.CrystalGapSeconds, _leaveSeconds);
            if (DiveCrystalTarget.TryFind(playerNetId, out CharacterMovableBase player) == false || player.isLocalPlayer == false)
                return;

            // The counter waits for all of them from now on.
            for (int i = 0; i < flying; i++)
                _count.Expect();
        }

        // Only a crystal on its way to someone is an object.
        private void Send(in DiveHangingCrystal hanging, float age, uint takerNetId) {
            if (DiveCrystalTarget.TryFind(takerNetId, out CharacterMovableBase player) == false)
                return;

            Vector3 position = hanging.PositionAt(age, _configuration.CrystalSlowdownSeconds);
            float distance = Vector3.Distance(player.DrivenBody.Position, position);
            _pool.Take(_crystals[hanging.Look], gameObject.scene).FlyFromRest(position, hanging.RotationAt(age), hanging.Length,
                age, hanging.Spin, _configuration.CrystalFlySeconds(distance),
                () => player != null ? DiveCrystalTarget.Point(player) : (Vector3?)null,
                flown => _collect.Collect(player, flown, STRENGTH));
        }
    }
}
