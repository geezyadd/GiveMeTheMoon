using System;
using Features.CharacterMovableModule.Scripts;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule {
    // The crystals of a broken rock, on every peer by itself: the break throws them out, then they fly
    // into the player nearest to the rock one after another, each a little stronger. Only the look: nobody gets anything
    // for them yet.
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

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveRockBreakModel breakModel) {
            _configuration = configuration;
            _breakModel = breakModel;
        }

        private void Start() =>
            _breakModel.Broke += OnBroke;

        private void OnDestroy() {
            if (_breakModel != null)
                _breakModel.Broke -= OnBroke;
        }

        private void OnBroke(DiveRockBreak rockBreak) {
            int count = rockBreak.SizeClass.CrystalCount;
            if (count <= 0 || _crystals.Length == 0 ||
                TryFindNearestPlayer(rockBreak.Point, out CharacterMovableBase player) == false)
                return;

            float distance = Vector3.Distance(player.DrivenBody.Position, rockBreak.Point);
            Quaternion turn = Random.rotationUniform;
            for (int i = 0; i < count; i++)
                Throw(rockBreak, i, turn * DiveAsteroidBreakupLayout.CrystalDirection(i, count), distance, player);
        }

        private void Throw(in DiveRockBreak rockBreak, int index, Vector3 outward, float distance,
            CharacterMovableBase player) {
            Vector3 origin = rockBreak.Point + outward * (rockBreak.Size * START_SHARE);
            DiveCrystalFlight crystal =
                Instantiate(_crystals[Random.Range(0, _crystals.Length)], origin, Random.rotationUniform);
            Vector2 length = rockBreak.SizeClass.CrystalLength;
            crystal.transform.localScale = Vector3.one * Random.Range(length.x, length.y);
            SceneManager.MoveGameObjectToScene(crystal.gameObject, gameObject.scene);

            float speed = (_configuration.CrystalSpeed + _configuration.CrystalSpeedPerMeter * rockBreak.Size) *
                Random.Range(0.7f, 1f);
            float strength = Mathf.Lerp(FIRST_STRENGTH, LAST_STRENGTH,
                (index + 1f) / rockBreak.SizeClass.CrystalCount);
            crystal.Fly(new DiveCrystalThrow(origin, rockBreak.Velocity + outward * speed,
                Random.insideUnitSphere * _configuration.CrystalSpinDegreesPerSecond,
                _configuration.CrystalSlowdownSeconds,
                _configuration.CrystalHoldSeconds + _configuration.CrystalGapSeconds * index,
                _configuration.CrystalFlySeconds(distance)), player, _configuration,
                flown => _collect.Collect(player, flown, strength));
        }

        private static bool TryFindNearestPlayer(Vector3 point, out CharacterMovableBase nearest) {
            nearest = null;
            float least = float.PositiveInfinity;
            foreach (NetworkIdentity identity in NetworkClient.spawned.Values) {
                if (identity == null || identity.TryGetComponent(out CharacterMovableBase player) == false)
                    continue;

                float distance = (player.DrivenBody.Position - point).sqrMagnitude;
                if (distance >= least)
                    continue;

                least = distance;
                nearest = player;
            }
            return nearest != null;
        }
    }
}
