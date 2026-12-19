using System;
using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule.Death {
    // Shows the crystals left in space on every peer: they burst out of the body or the rock, hang, and fly into whoever takes them one
    // after another, like the crystals of a broken rock.
    public sealed class DiveDroppedCrystalsView : MonoBehaviour {
        private const float STRENGTH = 1f;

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

        private readonly Dictionary<int, List<DiveCrystalFlight>> _shown = new();
        private DiveAsteroidFieldConfiguration _configuration;
        private DiveCrystalCountModel _count;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveCrystalCountModel count) {
            _configuration = configuration;
            _count = count;
        }

        private void OnEnable() {
            _dropped.Dropped += OnDropped;
            _dropped.PickedUp += OnPickedUp;
        }

        private void OnDisable() {
            _dropped.Dropped -= OnDropped;
            _dropped.PickedUp -= OnPickedUp;
        }

        private void OnDropped(DiveCrystalDrop drop) {
            List<DiveCrystalFlight> crystals = new(drop.Count);
            Quaternion turn = Random.rotationUniform;
            for (int i = 0; i < drop.Count; i++)
                crystals.Add(Hang(drop, turn * DiveAsteroidBreakupLayout.CrystalDirection(i, drop.Count)));

            _shown.Add(drop.Id, crystals);
        }

        private DiveCrystalFlight Hang(in DiveCrystalDrop drop, Vector3 outward) {
            Vector3 point = drop.Point + outward * drop.StartMeters;
            Vector2 length = drop.Length == Vector2.zero ? _length : drop.Length;
            DiveCrystalFlight crystal = Instantiate(_crystals[Random.Range(0, _crystals.Length)], point, Random.rotationUniform);
            crystal.transform.localScale = Vector3.one * Random.Range(length.x, length.y);
            SceneManager.MoveGameObjectToScene(crystal.gameObject, gameObject.scene);

            // The throw dies down at its speed times the slowdown.
            float slowdown = Mathf.Max(_configuration.CrystalSlowdownSeconds, 0.01f);
            Vector3 velocity = outward * (Random.Range(_spread.x, _spread.y) / slowdown);
            crystal.Fly(new DiveCrystalThrow(point, velocity,
                Random.insideUnitSphere * _configuration.CrystalSpinDegreesPerSecond, slowdown, float.PositiveInfinity, 1f),
                () => point, _configuration, null);
            return crystal;
        }

        private void OnPickedUp(int id, int count, uint playerNetId) {
            if (_shown.TryGetValue(id, out List<DiveCrystalFlight> crystals) == false)
                return;

            bool hasPlayer = DiveCrystalTarget.TryFind(playerNetId, out CharacterMovableBase player);
            int taken = Mathf.Min(count, crystals.Count);
            float gap = Mathf.Min(_configuration.CrystalGapSeconds, _leaveSeconds / Mathf.Max(taken, 1));
            for (int i = 0; i < taken; i++) {
                DiveCrystalFlight crystal = crystals[^1];
                crystals.RemoveAt(crystals.Count - 1);
                if (hasPlayer)
                    Send(crystal, player, gap * i);
                else
                    Destroy(crystal.gameObject);
            }

            if (crystals.Count == 0)
                _shown.Remove(id);
        }

        private void Send(DiveCrystalFlight crystal, CharacterMovableBase player, float holdSeconds) {
            if (player.isLocalPlayer)
                _count.Expect();

            float distance = Vector3.Distance(player.DrivenBody.Position, crystal.transform.position);
            crystal.SendTo(() => player != null ? DiveCrystalTarget.Point(player) : (Vector3?)null, holdSeconds,
                _configuration.CrystalFlySeconds(distance), flown => _collect.Collect(player, flown, STRENGTH));
        }
    }
}
