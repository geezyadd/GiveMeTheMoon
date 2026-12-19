using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.DiveModule;
using Features.DiveModule.Sale;
using Features.ShopModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Network {
    // The trader buys the crystals of every living player who comes near the shop, crystal by crystal: the server moves
    // the worth from the pocket to the crew wallet as each one leaves, and every peer sees it fly into the shop. Who
    // walks away keeps the rest.
    public sealed class CrystalTrader : NetworkBehaviour {
        [SerializeField] private CrystalSaleFlights _flights;

        private readonly Dictionary<uint, CrystalSaleSplit> _sales = new();
        private CrystalSaleConfiguration _configuration;
        private ICrystalSaleSystem _saleSystem;
        private float _secondsToNext;

        [Inject]
        private void InjectDependencies(CrystalSaleConfiguration configuration, ICrystalSaleSystem saleSystem) {
            _configuration = configuration;
            _saleSystem = saleSystem;
        }

        private void Update() {
            if (isServer == false)
                return;

            _secondsToNext -= Time.deltaTime;
            if (_secondsToNext > 0f)
                return;

            _secondsToNext = _configuration.GapSeconds;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (connection.identity != null)
                    ServerSellOne(connection.identity);
            }
        }

        private void ServerSellOne(NetworkIdentity seller) {
            if (seller.TryGetComponent(out PlayerCrystals crystals) == false || CanSell(seller, crystals) == false) {
                _sales.Remove(seller.netId);
                return;
            }

            if (_sales.TryGetValue(seller.netId, out CrystalSaleSplit split) == false) {
                split = new CrystalSaleSplit(crystals.Worth, _configuration.MaxCrystals);
                _sales.Add(seller.netId, split);
            }

            if (_saleSystem.ServerSell(crystals, split.Piece) > 0)
                RpcFly(seller.netId, split.Strength(crystals.Worth, _configuration.LastStrength));
        }

        private bool CanSell(NetworkIdentity seller, PlayerCrystals crystals) =>
            crystals.Worth > 0 &&
            (crystals.Position - transform.position).sqrMagnitude <= _configuration.Range * _configuration.Range &&
            seller.TryGetComponent(out ShopCustomer customer) && customer.IsAlive;

        [ClientRpc]
        private void RpcFly(uint sellerNetId, float strength) {
            if (NetworkClient.spawned.TryGetValue(sellerNetId, out NetworkIdentity seller) && seller != null &&
                seller.TryGetComponent(out CharacterMovableBase movable))
                _flights.Fly(movable, strength);
        }
    }
}
