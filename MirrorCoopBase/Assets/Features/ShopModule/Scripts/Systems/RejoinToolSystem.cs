using System;
using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.ShopModule.Scripts.Core;
using Features.UpgradeModule;
using Mirror;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    // Server: a player who comes into a running dive gets the tools of their record back once they are alive (their drill
    // went with them when they left). One who was never here has none.
    public sealed class RejoinToolSystem : IInitializable, IDisposable, ITickable {
        private readonly IPlayerBodyRegistry _bodyRegistry;
        private readonly UpgradeRunModel _run;
        private readonly ShopToolReturn _toolReturn;
        private readonly List<PlayerLifeBody> _arrived = new();

        public RejoinToolSystem(IPlayerBodyRegistry bodyRegistry, UpgradeRunModel run, ShopToolReturn toolReturn) {
            _bodyRegistry = bodyRegistry;
            _run = run;
            _toolReturn = toolReturn;
        }

        public void Initialize() {
            _bodyRegistry.OnServerBodyAdded += OnBodyAdded;
            _bodyRegistry.OnServerBodyRemoved += OnBodyRemoved;
        }

        public void Dispose() {
            _bodyRegistry.OnServerBodyAdded -= OnBodyAdded;
            _bodyRegistry.OnServerBodyRemoved -= OnBodyRemoved;
        }

        public void Tick() {
            if (NetworkServer.active == false) {
                _arrived.Clear();
                return;
            }

            for (int i = _arrived.Count - 1; i >= 0; i--)
                if (TryGive(_arrived[i]))
                    _arrived.RemoveAt(i);
        }

        private bool TryGive(PlayerLifeBody body) {
            if (body.LifeState != PlayerLifeState.Alive || body.TryGetComponent(out PlayerUpgrades upgrades) == false
                || upgrades.IsRunOn == false || body.TryGetComponent(out IShopBuyer buyer) == false)
                return false;

            _toolReturn.ServerGiveBought(upgrades, buyer);
            return true;
        }

        // In the lobby nobody has tools yet.
        private void OnBodyAdded(PlayerLifeBody body) {
            if (_run.IsOn)
                _arrived.Add(body);
        }

        private void OnBodyRemoved(PlayerLifeBody body) =>
            _arrived.Remove(body);
    }
}
