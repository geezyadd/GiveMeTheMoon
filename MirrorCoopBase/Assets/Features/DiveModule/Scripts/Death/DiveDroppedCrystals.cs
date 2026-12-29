using System;
using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Death {
    // Crystals left in space: a dead player's pocket, and those of a broken rock that did not fit in one. They hang there
    // until anyone alive comes near, who takes as many as fit; they are never lost. Synced, so a player who joins later sees them too.
    public sealed class DiveDroppedCrystals : NetworkBehaviour {
        [Tooltip("A player this near takes them, metres; for a broken rock's, from its edge.")]
        [SerializeField, Min(0.1f)] private float _pickUpMeters = 12f;
        [Tooltip("Nobody takes them for this long, seconds: they fly apart first.")]
        [SerializeField, Min(0f)] private float _restSeconds = 1f;

        private readonly SyncList<DiveCrystalDrop> _drops = new();
        private readonly Dictionary<int, double> _restUntil = new();
        private IPlayerBodyRegistry _playerBodyRegistry;
        private IRunLog _runLog;
        private DiveCrystalDropsModel _dropsModel;
        private int _lastId;

        public IReadOnlyList<DiveCrystalDrop> Drops => _drops;

        // On every peer.
        public event Action<DiveCrystalDrop> Dropped;
        // The drop's id, how many crystals and the net id of who takes them.
        public event Action<int, int, uint> PickedUp;

        [Inject]
        private void InjectDependencies(IPlayerBodyRegistry playerBodyRegistry, IRunLog runLog, DiveCrystalDropsModel dropsModel) {
            _playerBodyRegistry = playerBodyRegistry;
            _runLog = runLog;
            _dropsModel = dropsModel;
        }

        public override void OnStartClient() {
            _dropsModel.Set(_drops);
            _drops.OnAdd += OnDropAdded;
            foreach (DiveCrystalDrop drop in _drops)
                Dropped?.Invoke(drop);
        }

        public override void OnStopClient() {
            _drops.OnAdd -= OnDropAdded;
            _dropsModel.Clear();
        }

        private void OnDropAdded(int index) =>
            Dropped?.Invoke(_drops[index]);

        private void Update() {
            if (isServer == false)
                return;

            foreach (PlayerLifeBody body in _playerBodyRegistry.ServerBodies) {
                if (body.TryGetComponent(out PlayerCrystals pocket) == false)
                    continue;

                if (body.LifeState == PlayerLifeState.Dead)
                    ServerEmpty(pocket);
                else
                    ServerPickUpNear(pocket);
            }
        }

        [Server]
        private void ServerEmpty(PlayerCrystals pocket) {
            int count = pocket.Carried;
            if (count <= 0)
                return;

            long worth = pocket.ServerTake(pocket.Worth);
            _runLog.Write("pocket_dropped", pocket.connectionToClient, $"crystals={count} worth={worth}");
            _runLog.Count("dropped_worth", pocket.connectionToClient, worth);
            ServerDrop(new DiveCrystalDrop { Point = pocket.Position, Count = count, Worth = worth });
        }

        // Leaves these crystals at their point; the id is given here.
        [Server]
        public void ServerDrop(DiveCrystalDrop drop) {
            _lastId++;
            drop.Id = _lastId;
            _restUntil[_lastId] = NetworkTime.time + _restSeconds;
            _drops.Add(drop);
        }

        // Takes as many crystals of a drop as fit for something that is not a player (a collector drone); they leave the
        // drop's look on every peer. Returns how many and their worth, 0 when the drop is gone or still resting.
        [Server]
        public int ServerTake(int dropId, int room, uint takerNetId, out long worth) {
            worth = 0;
            for (int i = 0; i < _drops.Count; i++) {
                if (_drops[i].Id != dropId || NetworkTime.time < _restUntil[dropId])
                    continue;

                int count = Mathf.Min(room, _drops[i].Count);
                if (count > 0)
                    worth = ServerTakeOut(i, count, takerNetId);
                return count;
            }

            return 0;
        }

        [Server]
        private void ServerPickUpNear(PlayerCrystals pocket) {
            for (int i = _drops.Count - 1; i >= 0; i--) {
                DiveCrystalDrop drop = _drops[i];
                float reach = _pickUpMeters + drop.StartMeters;
                if (NetworkTime.time < _restUntil[drop.Id] || (pocket.Position - drop.Point).sqrMagnitude > reach * reach)
                    continue;

                int count = pocket.CountFitting(drop.Count);
                if (count > 0)
                    ServerPickUp(i, count, pocket);
            }
        }

        [Server]
        private void ServerPickUp(int index, int count, PlayerCrystals pocket) {
            long worth = ServerTakeOut(index, count, pocket.netId);
            pocket.ServerAdd(count, worth);
            _runLog.Write("picked_up", pocket.connectionToClient, $"crystals={count} worth={worth}");
            _runLog.Count("picked_worth", pocket.connectionToClient, worth);
        }

        // Some of a drop's crystals leave it, the drop too with the last of them. Returns what they are worth.
        [Server]
        private long ServerTakeOut(int index, int count, uint takerNetId) {
            DiveCrystalDrop drop = _drops[index];
            long worth = CrystalPocketRule.WorthOf(count, drop.Count, drop.Worth);
            RpcPickUp(drop.Id, count, takerNetId);
            drop.Count -= count;
            drop.Worth -= worth;
            if (drop.Count > 0) {
                _drops[index] = drop;
                return worth;
            }

            _drops.RemoveAt(index);
            _restUntil.Remove(drop.Id);
            return worth;
        }

        [ClientRpc]
        private void RpcPickUp(int id, int count, uint player) =>
            PickedUp?.Invoke(id, count, player);
    }
}
