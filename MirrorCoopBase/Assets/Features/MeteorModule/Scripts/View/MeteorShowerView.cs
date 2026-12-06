using System.Collections.Generic;
using Features.FlightFieldModule.Scripts.Rocks;
using Features.GameCoreModule.Contracts;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.MeteorModule.Scripts.View {
    // Every peer: shows the showers the server sent, with no warning. Each meteor flies the line the server aimed at its
    // launch, on the network clock, until its life ends or the server ends it (then it breaks with the field rocks'
    // break effect).
    public sealed class MeteorShowerView : ITickable, IWorldShiftFollower {
        private const string ROOT_NAME = "MeteorShowers";

        private readonly MeteorShowerConfiguration _configuration;
        private readonly IFieldRockBreakEffectPool _fieldRockBreakEffectPool;
        private readonly List<ShownMeteorShower> _showers = new();
        private readonly MeteorViewPool<MeteorView> _smallPool = new();
        private readonly MeteorViewPool<MeteorView> _largePool = new();
        private Transform _root;

        public MeteorShowerView(MeteorShowerConfiguration configuration, IFieldRockBreakEffectPool fieldRockBreakEffectPool) {
            _configuration = configuration;
            _fieldRockBreakEffectPool = fieldRockBreakEffectPool;
        }

        public void Show(int showerId, int count) {
            if (count <= 0 || Find(showerId) != null)
                return;

            _showers.Add(new ShownMeteorShower(new MeteorShower(showerId, count, NetworkTime.time + _configuration.PendingSeconds)));
        }

        public void Launch(int showerId, int index, MeteorLaunch meteor) {
            ShownMeteorShower shown = Find(showerId);
            if (shown == null || index < 0 || index >= shown.Shower.Count || shown.Shower.HasLaunch(index) || shown.Shower.IsOver(index))
                return;

            shown.Shower.Launch(index, meteor);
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
                UpdateMeteors(shown, now);
                if (shown.Shower.IsDone(now, _configuration.FlightAfterAimSeconds))
                    _showers.RemoveAt(i);
            }
        }

        // Every meteor shown in flight now, for the tactical radar: target id, position and radius.
        public void CollectFlying(List<(ulong Id, Vector3 Position, float Radius)> results) {
            foreach (ShownMeteorShower shown in _showers) {
                for (int index = 0; index < shown.Views.Length; index++) {
                    MeteorView view = shown.Views[index];
                    if (view != null && view.gameObject.activeSelf)
                        results.Add((view.TargetId, view.transform.position, _configuration.GetSize(shown.Shower.Meteors[index].Size).Radius));
                }
            }
        }

        public void FollowWorldShift(Vector3 delta) {
            foreach (ShownMeteorShower shown in _showers)
                shown.Shower.Shift(delta);
        }

        private void UpdateMeteors(ShownMeteorShower shown, double now) {
            MeteorShower shower = shown.Shower;
            for (int index = 0; index < shower.Count; index++) {
                if (shower.IsOver(index) || !shower.IsLaunched(index, now))
                    continue;

                MeteorLaunch meteor = shower.Meteors[index];
                if (!shower.IsFlying(index, now, _configuration.FlightAfterAimSeconds)) {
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
            _root = new GameObject(ROOT_NAME).transform;
            return _root;
        }
    }
}
