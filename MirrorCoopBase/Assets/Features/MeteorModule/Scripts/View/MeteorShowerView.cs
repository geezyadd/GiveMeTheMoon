using System.Collections.Generic;
using Features.FlightFieldModule.Scripts.Rocks;
using Features.GameCoreModule.Contracts;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using Features.ShipModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.MeteorModule.Scripts.View {
    // Every peer: shows the showers the server sent. The warning hangs on the shower's side of the ship from its start
    // until the last meteor is launched; each meteor flies its line on the network clock from its launch until its
    // life ends or the server ends it (then it breaks with the field rocks' break effect).
    public sealed class MeteorShowerView : ITickable, IWorldShiftFollower {
        private const string ROOT_NAME = "MeteorShowers";

        private readonly MeteorShowerConfiguration _configuration;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly IFieldRockBreakEffectPool _fieldRockBreakEffectPool;
        private readonly List<ShownMeteorShower> _showers = new();
        private readonly MeteorViewPool<MeteorView> _smallPool = new();
        private readonly MeteorViewPool<MeteorView> _largePool = new();
        private readonly MeteorViewPool<MeteorWarningView> _warningPool = new();
        private Transform _root;

        public MeteorShowerView(MeteorShowerConfiguration configuration, IShipRunBindingModel shipRunBindingModel,
                                IFieldRockBreakEffectPool fieldRockBreakEffectPool) {
            _configuration = configuration;
            _shipRunBindingModel = shipRunBindingModel;
            _fieldRockBreakEffectPool = fieldRockBreakEffectPool;
        }

        public void Show(int showerId, Vector3 direction, double warningTime, MeteorLaunch[] meteors) {
            if (meteors == null || meteors.Length == 0)
                return;

            _showers.Add(new ShownMeteorShower(new MeteorShower(showerId, direction, warningTime, meteors)));
        }

        public void End(int showerId, int index, Vector3 point) {
            ShownMeteorShower shown = Find(showerId);
            if (shown == null || index < 0 || index >= shown.Shower.Count || shown.Shower.IsOver(index))
                return;

            shown.Shower.End(index);
            MeteorView view = shown.Views[index];
            MeteorSize size = shown.Shower.Meteors[index].Size;
            MeteorView look = view != null ? view : _configuration.GetSize(size).Prefab;
            if (look != null)
                _fieldRockBreakEffectPool.Play(EnsureRoot(), point, view != null ? view.Diameter : _configuration.GetSize(size).Radius * 2f, look.Material);

            Release(shown, index);
        }

        public void Tick() {
            if (!NetworkClient.active) {
                Clear();
                return;
            }

            double now = NetworkTime.time;
            for (int i = _showers.Count - 1; i >= 0; i--) {
                ShownMeteorShower shown = _showers[i];
                UpdateWarning(shown, now);
                UpdateMeteors(shown, now);
                if (shown.Warning == null && shown.Shower.IsDone(now, _configuration.LifeSeconds))
                    _showers.RemoveAt(i);
            }
        }

        public void FollowWorldShift(Vector3 delta) {
            foreach (ShownMeteorShower shown in _showers)
                shown.Shower.Shift(delta);
        }

        private void UpdateWarning(ShownMeteorShower shown, double now) {
            ShipBase ship = _shipRunBindingModel.Ship;
            bool isWarning = ship != null && _configuration.WarningPrefab != null && now >= shown.Shower.WarningTime && now <= shown.LastLaunchTime;
            if (!isWarning) {
                if (shown.Warning != null) {
                    shown.Warning.Hide();
                    _warningPool.Give(shown.Warning);
                    shown.Warning = null;
                }

                return;
            }

            if (shown.Warning == null)
                shown.Warning = _warningPool.Take(_configuration.WarningPrefab, EnsureRoot());

            Vector3 center = ship.transform.position;
            shown.Warning.Show(center + shown.Shower.Direction * _configuration.WarningDistanceMeters, center);
        }

        private void UpdateMeteors(ShownMeteorShower shown, double now) {
            MeteorShower shower = shown.Shower;
            for (int index = 0; index < shower.Count; index++) {
                if (shower.IsOver(index) || !shower.IsLaunched(index, now))
                    continue;

                MeteorLaunch meteor = shower.Meteors[index];
                if (!shower.IsFlying(index, now, _configuration.LifeSeconds)) {
                    shower.End(index);
                    Release(shown, index);
                    continue;
                }

                Vector3 position = meteor.PositionAt(now);
                MeteorView view = shown.Views[index];
                if (view == null) {
                    MeteorView prefab = _configuration.GetSize(meteor.Size).Prefab;
                    if (prefab == null)
                        continue;

                    view = GetPool(meteor.Size).Take(prefab, EnsureRoot());
                    view.Launch(MeteorTargetIds.Pack(shower.Id, index), position, meteor.Velocity);
                    shown.Views[index] = view;
                    continue;
                }

                view.Move(position, Time.deltaTime);
            }
        }

        private void Release(ShownMeteorShower shown, int index) {
            MeteorView view = shown.Views[index];
            if (view == null)
                return;

            view.Release();
            GetPool(shown.Shower.Meteors[index].Size).Give(view);
            shown.Views[index] = null;
        }

        private void Clear() {
            foreach (ShownMeteorShower shown in _showers) {
                for (int index = 0; index < shown.Views.Length; index++)
                    Release(shown, index);

                if (shown.Warning != null) {
                    shown.Warning.Hide();
                    _warningPool.Give(shown.Warning);
                }
            }

            _showers.Clear();
        }

        private ShownMeteorShower Find(int showerId) {
            foreach (ShownMeteorShower shown in _showers) {
                if (shown.Shower.Id == showerId)
                    return shown;
            }

            return null;
        }

        private MeteorViewPool<MeteorView> GetPool(MeteorSize size) =>
            size == MeteorSize.Large ? _largePool : _smallPool;

        // The root of every view and effect; a scene change destroys it with its views, so the pools start over.
        private Transform EnsureRoot() {
            if (_root != null)
                return _root;

            _smallPool.Forget();
            _largePool.Forget();
            _warningPool.Forget();
            _root = new GameObject(ROOT_NAME).transform;
            return _root;
        }
    }
}
