using System;
using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Death {
    // The crystals of the dead: they fall out of the pocket where the player died and hang there until anyone alive comes
    // near, who takes as many as fit. Synced, so a player who joins later sees them too.
    public sealed class DiveDroppedCrystals : NetworkBehaviour {
        [Tooltip("A player this near takes them, metres.")]
        [SerializeField, Min(0.1f)] private float _pickUpMeters = 6f;
        [Tooltip("Nobody takes them for this long after the death, seconds: they fly apart first.")]
        [SerializeField, Min(0f)] private float _restSeconds = 1f;

        private readonly SyncList<DiveCrystalDrop> _drops = new();
        private readonly Dictionary<int, double> _restUntil = new();
        private IPlayerBodyRegistry _playerBodyRegistry;
        private int _lastId;

        public IReadOnlyList<DiveCrystalDrop> Drops => _drops;

        // On every peer.
        public event Action<DiveCrystalDrop> Dropped;
        // The drop's id, how many crystals and the net id of who takes them.
        public event Action<int, int, uint> PickedUp;

        [Inject]
        private void InjectDependencies(IPlayerBodyRegistry playerBodyRegistry) =>
            _playerBodyRegistry = playerBodyRegistry;

        public override void OnStartClient() {
            _drops.OnAdd += OnDropAdded;
            foreach (DiveCrystalDrop drop in _drops)
                Dropped?.Invoke(drop);
        }

        public override void OnStopClient() =>
            _drops.OnAdd -= OnDropAdded;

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

            _lastId++;
            _restUntil[_lastId] = NetworkTime.time + _restSeconds;
            long worth = pocket.ServerTake(pocket.Worth);
            _drops.Add(new DiveCrystalDrop { Id = _lastId, Point = pocket.Position, Count = count, Worth = worth });
        }

        [Server]
        private void ServerPickUpNear(PlayerCrystals pocket) {
            for (int i = _drops.Count - 1; i >= 0; i--) {
                DiveCrystalDrop drop = _drops[i];
                if (NetworkTime.time < _restUntil[drop.Id] ||
                    (pocket.Position - drop.Point).sqrMagnitude > _pickUpMeters * _pickUpMeters)
                    continue;

                int count = pocket.CountFitting(drop.Count);
                if (count > 0)
                    ServerPickUp(i, count, pocket);
            }
        }

        [Server]
        private void ServerPickUp(int index, int count, PlayerCrystals pocket) {
            DiveCrystalDrop drop = _drops[index];
            long worth = CrystalPocketRule.WorthOf(count, drop.Count, drop.Worth);
            pocket.ServerAdd(count, worth);
            RpcPickUp(drop.Id, count, pocket.netId);
            drop.Count -= count;
            drop.Worth -= worth;
            if (drop.Count > 0) {
                _drops[index] = drop;
                return;
            }

            _drops.RemoveAt(index);
            _restUntil.Remove(drop.Id);
        }

        [ClientRpc]
        private void RpcPickUp(int id, int count, uint player) =>
            PickedUp?.Invoke(id, count, player);
    }
}
