using Features.DiveModule;
using Features.DiveModule.Sale;
using Features.RunLogModule.Contracts;
using Features.ShopModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Network {
    // The trader buys a heavy crystal as soon as the crew has hauled it near the shop: the server pays the crew wallet
    // and removes it, every peer sees it fly into the shop.
    public sealed class HeavyCrystalTrader : NetworkBehaviour {
        private const float CHECK_SECONDS = 0.2f;

        [SerializeField] private CrystalSaleFlights _flights;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveHeavyCrystalModel _model;
        private ICrewWalletBindingModel _crewWalletBindingModel;
        private IRunLog _runLog;
        private float _secondsToNext;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveHeavyCrystalModel model,
            ICrewWalletBindingModel crewWalletBindingModel, IRunLog runLog) {
            _configuration = configuration;
            _model = model;
            _crewWalletBindingModel = crewWalletBindingModel;
            _runLog = runLog;
        }

        private void Update() {
            if (isServer == false)
                return;

            _secondsToNext -= Time.deltaTime;
            if (_secondsToNext > 0f || _crewWalletBindingModel.IsBound == false)
                return;

            _secondsToNext = CHECK_SECONDS;
            for (int i = _model.Crystals.Count - 1; i >= 0; i--) {
                if (IsNear(_model.Crystals[i]))
                    ServerBuy(_model.Crystals[i]);
            }
        }

        private bool IsNear(DiveHeavyCrystal crystal) =>
            Vector3.Distance(crystal.Position, transform.position) <= _configuration.HeavyCrystalSaleRange;

        private void ServerBuy(DiveHeavyCrystal crystal) {
            _crewWalletBindingModel.Wallet.ServerEarn(_configuration.HeavyCrystalWorth);
            _runLog.Write("heavy_crystal_sold", $"worth={_configuration.HeavyCrystalWorth}");
            RpcFly(crystal.transform.position, crystal.transform.rotation, crystal.transform.localScale.x);
            NetworkServer.Destroy(crystal.gameObject);
        }

        [ClientRpc]
        private void RpcFly(Vector3 position, Quaternion rotation, float length) =>
            _flights.FlyHeavy(position, rotation, length);
    }
}
