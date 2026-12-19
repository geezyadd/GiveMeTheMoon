using System.Collections;
using Features.DiveModule;
using Features.PlayerLifeModule.Scripts;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Network {
    // The player's network side of the shop kiosk: asks the access service, records the visit on the server,
    // opens the shop window on this player's own peer and sells the crystals they carry.
    public sealed class ShopCustomer : NetworkBehaviour, IShopBuyer {
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private PlayerCrystals _crystals;
        [Tooltip("The crystals are sold this long after the window opened, seconds, so the player sees the balance grow.")]
        [SerializeField, Min(0f)] private float _saleDelaySeconds = 0.35f;

        private ShopModel _shopModel;
        private ShopVisitModel _shopVisitModel;
        private IShopAccessService _shopAccessService;
        private ICrystalSaleSystem _crystalSaleSystem;

        public NetworkIdentity Identity =>
            netIdentity;

        public Vector3 Position =>
            transform.position;

        public bool IsAlive =>
            _life.LifeState == PlayerLifeState.Alive;

        [Inject]
        private void InjectDependencies(ShopModel shopModel, ShopVisitModel shopVisitModel, IShopAccessService shopAccessService,
                                        ICrystalSaleSystem crystalSaleSystem) {
            _crystalSaleSystem = crystalSaleSystem;
            _shopModel = shopModel;
            _shopVisitModel = shopVisitModel;
            _shopAccessService = shopAccessService;
        }

        public override void OnStopServer() {
            _shopVisitModel.RemoveVisit(netIdentity);
            base.OnStopServer();
        }

        public bool CanOpenShopAt(ShopKioskInteractable kiosk) =>
            _shopAccessService.Evaluate(Position, IsAlive, kiosk.transform.position, kiosk.WorksInFlight, ShopAccessRange.Open) == ShopAccessStatus.Allowed;

        [Server]
        public void ServerOpenShop(ShopKioskInteractable kiosk) {
            if (CanOpenShopAt(kiosk) == false)
                return;

            _shopVisitModel.SetVisit(netIdentity, new ShopKioskVisit(kiosk.transform, kiosk.DeliveryPoint, kiosk.WorksInFlight));
            TargetOpenShop(kiosk);
            StartCoroutine(ServerSellCrystals());
        }

        private IEnumerator ServerSellCrystals() {
            yield return new WaitForSeconds(_saleDelaySeconds);
            _crystalSaleSystem.ServerSellAll(_crystals);
        }

        // The kiosk is null here when its pad was destroyed before the message arrived.
        [TargetRpc]
        private void TargetOpenShop(ShopKioskInteractable kiosk) {
            if (kiosk != null)
                _shopModel.Open(kiosk.transform, kiosk.WorksInFlight);
        }
    }
}
