using System;
using Features.WeaponModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.RockFocusModule {
    // Whether the local player's drill is biting: it bit something not longer than Keep Seconds ago.
    public sealed class DrillingWatch : IInitializable, IDisposable {
        private readonly LocalDrillBiteModel _biteModel;
        private readonly RockFocusConfiguration _configuration;

        private float _lastBiteTime = float.NegativeInfinity;

        public bool IsDrilling => Time.time - _lastBiteTime <= _configuration.KeepSeconds;

        public DrillingWatch(LocalDrillBiteModel biteModel, RockFocusConfiguration configuration) {
            _biteModel = biteModel;
            _configuration = configuration;
        }

        public void Initialize() =>
            _biteModel.Bitten += OnBitten;

        public void Dispose() =>
            _biteModel.Bitten -= OnBitten;

        private void OnBitten(Vector3 point, Vector3 normal) =>
            _lastBiteTime = Time.time;
    }
}
