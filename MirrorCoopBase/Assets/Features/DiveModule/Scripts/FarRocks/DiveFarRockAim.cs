using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.FarRocks {
    // A rope may reach farther than the rocks near a player are objects. So this peer looks for the far rocks its player
    // aims at and asks the server to make objects of the nearest few before the rope is thrown.
    public sealed class DiveFarRockAim : MonoBehaviour {
        [SerializeField] private DiveFarRocks _farRocks;

        private readonly List<int> _slots = new();
        private readonly List<float> _distances = new();
        private DiveFarRockModel _model;
        private DiveAsteroidFieldConfiguration _configuration;
        private float _nextTime;

        [Inject]
        private void InjectDependencies(DiveFarRockModel model, DiveAsteroidFieldConfiguration configuration) {
            _model = model;
            _configuration = configuration;
        }

        private void Update() {
            if (_model == null || Time.unscaledTime < _nextTime || NetworkClient.localPlayer == null)
                return;

            _nextTime = Time.unscaledTime + _configuration.AimWakeSeconds;
            Camera view = Camera.main;
            if (view == null)
                return;

            Collect(view.transform.position, view.transform.forward);
            if (_slots.Count > 0)
                _farRocks.AskToWake(_slots.ToArray());
        }

        // The nearest few, nearest first.
        private void Collect(Vector3 eye, Vector3 forward) {
            _slots.Clear();
            _distances.Clear();
            for (int slot = 0; slot < _model.SlotCount; slot++) {
                if (_model.TryGet(slot, out DiveFarRock rock) == false || DiveFarRockAimRule.IsAimedAt(eye, forward, rock,
                        _configuration.AimWakeDistance, _configuration.AimWakeDegrees, out float distance) == false)
                    continue;

                int place = _distances.BinarySearch(distance);
                place = place < 0 ? ~place : place;
                _distances.Insert(place, distance);
                _slots.Insert(place, slot);
                if (_slots.Count <= _configuration.AimWakeCount)
                    continue;

                _slots.RemoveAt(_slots.Count - 1);
                _distances.RemoveAt(_distances.Count - 1);
            }
        }
    }
}
