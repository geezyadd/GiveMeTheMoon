using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.DiveModule;
using Features.DiveModule.Sale;
using Features.ShopModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Network {
    // The trader buys the whole pocket of every player who used the CrystalReceiver, crystal by crystal: the server moves
    // the worth from the pocket to the crew wallet as each one leaves, and every peer sees it fly into the receiver.
    // Once begun, a sale goes on until the pocket is empty, wherever the seller looks or goes.
    public sealed class CrystalTrader : NetworkBehaviour {
        [SerializeField] private CrystalSaleFlights _flights;

        private readonly List<NetworkIdentity> _sellers = new();
        private readonly Dictionary<NetworkIdentity, CrystalSaleSplit> _sales = new();
        private CrystalSaleConfiguration _configuration;
        private ICrystalSaleSystem _saleSystem;
        private float _secondsToNext;

        [Inject]
        private void InjectDependencies(CrystalSaleConfiguration configuration, ICrystalSaleSystem saleSystem) {
            _configuration = configuration;
            _saleSystem = saleSystem;
        }

        [Server]
        public void ServerBeginSale(NetworkIdentity seller) {
            if (_sellers.Contains(seller) == false)
                _sellers.Add(seller);
        }

        private void Update() {
            if (isServer == false)
                return;

            _secondsToNext -= Time.deltaTime;
            if (_secondsToNext > 0f || _sellers.Count == 0)
                return;

            _secondsToNext = _configuration.GapSeconds;
            for (int i = _sellers.Count - 1; i >= 0; i--) {
                NetworkIdentity seller = _sellers[i];
                if (seller != null && seller.TryGetComponent(out PlayerCrystals crystals) && crystals.Worth > 0 && crystals.IsAlive) {
                    ServerSellOne(seller, crystals);
                    continue;
                }

                _sellers.RemoveAt(i);
                // By reference: a seller who left is a destroyed object.
                if (ReferenceEquals(seller, null) == false)
                    _sales.Remove(seller);
            }
        }

        private void ServerSellOne(NetworkIdentity seller, PlayerCrystals crystals) {
            if (_sales.TryGetValue(seller, out CrystalSaleSplit split) == false) {
                split = new CrystalSaleSplit(crystals.Worth, crystals.Carried, _configuration.MaxCrystals);
                _sales.Add(seller, split);
            }

            if (_saleSystem.ServerSell(crystals, split.CrystalsPerFlight) > 0)
                RpcFly(seller.netId, split.Strength(crystals.Worth, _configuration.LastStrength));
        }

        [ClientRpc]
        private void RpcFly(uint sellerNetId, float strength) {
            if (NetworkClient.spawned.TryGetValue(sellerNetId, out NetworkIdentity seller) && seller != null &&
                seller.TryGetComponent(out CharacterMovableBase movable))
                _flights.Fly(movable, strength);
        }
    }
}
