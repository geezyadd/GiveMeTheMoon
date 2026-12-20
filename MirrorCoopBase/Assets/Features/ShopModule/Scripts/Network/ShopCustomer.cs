using Features.PlayerLifeModule.Scripts;
using Features.RunLogModule.Contracts;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.TargetModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Network {
    // The player's network side of the shop kiosk: asks the access service, records the visit on the server,
    // opens the shop window on this player's own peer and tells the server when it closed. What the
    // trader throws hits this player's head like a slap.
    public sealed class ShopCustomer : NetworkBehaviour, IShopBuyer, IShopThrowCatcher {
        [SerializeField] private PlayerLifeBody _life;
        [Tooltip("The head slaps land on; a thrown item hits it too.")]
        [SerializeField] private Target _head;

        private ShopModel _shopModel;
        private ShopVisitModel _shopVisitModel;
        private IShopAccessService _shopAccessService;
        private IShopThrowSystem _shopThrowSystem;
        private IRunLog _runLog;

        public NetworkIdentity Identity =>
            netIdentity;

        public Vector3 Position =>
            transform.position;

        public bool IsAlive =>
            _life.LifeState == PlayerLifeState.Alive;

        [Inject]
        private void InjectDependencies(ShopModel shopModel, ShopVisitModel shopVisitModel, IShopAccessService shopAccessService,
                                        IShopThrowSystem shopThrowSystem, IRunLog runLog) {
            _runLog = runLog;
            _shopThrowSystem = shopThrowSystem;
            _shopModel = shopModel;
            _shopVisitModel = shopVisitModel;
            _shopAccessService = shopAccessService;
        }

        public override void OnStartLocalPlayer() {
            base.OnStartLocalPlayer();
            _shopModel.OnOpenChanged += OnShopOpenChanged;
        }

        private void OnDestroy() {
            if (_shopModel != null)
                _shopModel.OnOpenChanged -= OnShopOpenChanged;
        }

        private void OnShopOpenChanged() {
            if (_shopModel.IsOpen == false && NetworkClient.ready)
                CmdShopClosed();
        }

        [Command]
        private void CmdShopClosed() {
            _shopThrowSystem.CloseShop(netId);
            _runLog.Write("shop_closed", connectionToClient, $"");
        }

        public override void OnStopServer() {
            _shopThrowSystem.CloseShop(netId);
            _shopVisitModel.RemoveVisit(netIdentity);
            base.OnStopServer();
        }

        public bool CanOpenShopAt(ShopKioskInteractable kiosk) =>
            _shopAccessService.Evaluate(Position, IsAlive, kiosk.transform.position, kiosk.WorksInFlight, ShopAccessRange.Open) == ShopAccessStatus.Allowed;

        [Server]
        public void ServerOpenShop(ShopKioskInteractable kiosk) {
            if (CanOpenShopAt(kiosk) == false)
                return;

            _shopVisitModel.SetVisit(netIdentity, new ShopKioskVisit(kiosk.transform, kiosk.DeliveryPoint, kiosk.ThrowWindow, kiosk.WorksInFlight));
            _shopThrowSystem.OpenShop(netId);
            _runLog.Write("shop_opened", connectionToClient, $"");
            TargetOpenShop(kiosk);
        }

        public bool TryGetHead(out Vector3 head) {
            // This player may have left the game while the item flew.
            bool hasHead = this != null && IsAlive;
            head = hasHead ? _head.AimPoint.position : default;
            return hasHead;
        }

        [Server]
        public void ServerTakeThrowHit(Vector3 velocity) =>
            RpcTakeThrowHit(velocity);

        // Every peer pushes the body it simulates, as with a slap.
        [ClientRpc]
        private void RpcTakeThrowHit(Vector3 velocity) =>
            _head.ReceiveHit(new TargetHit(gameObject, velocity, velocity.normalized, true));

        // The kiosk is null here when its pad was destroyed before the message arrived.
        [TargetRpc]
        private void TargetOpenShop(ShopKioskInteractable kiosk) {
            if (kiosk != null)
                _shopModel.Open(kiosk.transform, kiosk.WorksInFlight);
        }
    }
}
