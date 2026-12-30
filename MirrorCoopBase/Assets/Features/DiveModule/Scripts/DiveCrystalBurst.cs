using System;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule {
    // The crystals of a broken rock, on every peer by itself: the break throws them out, then they fly
    // into the player who gets them one after another, each a little stronger. Only the look: the server pays for them at
    // the break (DiveCrystalReward). Those that do not fit in the pocket are DiveDroppedCrystals' and hang there.
    public sealed class DiveCrystalBurst : MonoBehaviour {
        private const float FIRST_STRENGTH = 0.8f;
        private const float LAST_STRENGTH = 1.3f;
        // Crystals start this share of the rock's size from its middle.
        private const float START_SHARE = 0.4f;

        [Tooltip("The crystal prefabs, 1 m long each.")]
        [SerializeField] private DiveCrystalFlight[] _crystals = Array.Empty<DiveCrystalFlight>();
        [SerializeField] private DiveCrystalCollect _collect;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveRockBreakModel _breakModel;
        private DiveCrystalCountModel _count;
        private DiveCrystalFlightPool _pool;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveRockBreakModel breakModel,
            DiveCrystalCountModel count, DiveCrystalFlightPool pool) {
            _pool = pool;
            _count = count;
            _configuration = configuration;
            _breakModel = breakModel;
        }

        private void Start() {
            _breakModel.Broke += OnBroke;
            foreach (DiveCrystalFlight crystal in _crystals)
                _pool.Prepare(crystal, Mathf.CeilToInt((float)_configuration.PreparedCrystals / _crystals.Length), gameObject.scene);
        }

        private void OnDestroy() {
            _pool?.Clear();
            if (_breakModel != null)
                _breakModel.Broke -= OnBroke;
        }

        private void OnBroke(DiveRockBreak rockBreak) {
            int count = rockBreak.SizeClass.CrystalCount;
            if (count <= 0 || _crystals.Length == 0 ||
                DiveCrystalTarget.TryFind(rockBreak.CollectorNetId, out CharacterMovableBase player) == false)
                return;

            float distance = Vector3.Distance(player.DrivenBody.Position, rockBreak.Point);
            Quaternion turn = Random.rotationUniform;
            for (int i = 0; i < rockBreak.CollectedCount; i++)
                Throw(rockBreak, i, turn * DiveAsteroidBreakupLayout.CrystalDirection(i, count), distance, player);
        }

        private void Throw(in DiveRockBreak rockBreak, int index, Vector3 outward, float distance,
            CharacterMovableBase player) {
            Vector3 origin = rockBreak.Point + outward * (rockBreak.Size * START_SHARE);
            DiveCrystalFlight crystal = _pool.Take(_crystals[Random.Range(0, _crystals.Length)], gameObject.scene);
            Vector2 length = rockBreak.SizeClass.CrystalLength;

            float speed = (_configuration.CrystalSpeed + _configuration.CrystalSpeedPerMeter * rockBreak.Size) *
                Random.Range(0.7f, 1f);
            float strength = Mathf.Lerp(FIRST_STRENGTH, LAST_STRENGTH,
                (index + 1f) / rockBreak.SizeClass.CrystalCount);
            if (player.isLocalPlayer)
                _count.Expect();
            Vector3 velocity = rockBreak.Velocity + outward * speed;
            crystal.Fly(new DiveCrystalThrow(origin, velocity,
                Random.insideUnitSphere * _configuration.CrystalSpinDegreesPerSecond,
                _configuration.CrystalSlowdownSeconds,
                _configuration.CrystalHoldSeconds + _configuration.CrystalGapSeconds * index,
                _configuration.CrystalFlySeconds(distance)), Random.rotationUniform, Random.Range(length.x, length.y),
                () => player != null ? DiveCrystalTarget.Point(player) : (Vector3?)null,
                flown => _collect.Collect(player, flown, strength));
        }
    }
}
