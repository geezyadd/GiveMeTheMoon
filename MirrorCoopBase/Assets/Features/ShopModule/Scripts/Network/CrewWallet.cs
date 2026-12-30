using System;
using Features.DiveModule.Progress;
using Features.NetworkModelModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.ShopModule.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Network {
    public sealed class CrewWallet : WalletBridge, ICrewWallet {
        [Tooltip("The dive's progress, if this wallet is a dive's: every coin earned moves the ship's bar.")]
        [SerializeField] private DiveProgress _progress;

        // The modules bought at the current station (one entry per purchase), synced so every shop window shows the
        // price the server pays for a sale.
        private readonly SyncList<string> _boughtHere = new SyncList<string>();
        [SyncVar(hook = nameof(OnBoughtHereStationChanged))] private int _boughtHereStation = -1;

        private WalletConfiguration _walletConfiguration;
        private ShopPurchaseRequestEventClass _shopPurchaseRequestEventClass;
        private IShopPurchaseSystem _shopPurchaseSystem;
        private ShopReviveRequestEventClass _shopReviveRequestEventClass;
        private IReviveShopSystem _reviveShopSystem;
        private ICrewWalletBindingModel _crewWalletBindingModel;
        private ShopSaleRequestEventClass _shopSaleRequestEventClass;
        private IShopSaleSystem _shopSaleSystem;
        private ShopBoughtHereModel _shopBoughtHereModel;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private ShopDebugMoneyRequestEventClass _shopDebugMoneyRequestEventClass;
        private ShopDebugOpenAllRequestEventClass _shopDebugOpenAllRequestEventClass;
#endif

        public long Balance =>
            Model.Balance;

        [Inject]
        private void InjectDependencies(
            WalletConfiguration walletConfiguration,
            ShopPurchaseRequestEventClass shopPurchaseRequestEventClass,
            IShopPurchaseSystem shopPurchaseSystem,
            ShopReviveRequestEventClass shopReviveRequestEventClass,
            IReviveShopSystem reviveShopSystem,
            ShopSaleRequestEventClass shopSaleRequestEventClass,
            IShopSaleSystem shopSaleSystem,
            ShopBoughtHereModel shopBoughtHereModel,
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            ShopDebugMoneyRequestEventClass shopDebugMoneyRequestEventClass,
            ShopDebugOpenAllRequestEventClass shopDebugOpenAllRequestEventClass,
#endif
            ICrewWalletBindingModel crewWalletBindingModel) {
            _shopSaleRequestEventClass = shopSaleRequestEventClass;
            _shopSaleSystem = shopSaleSystem;
            _shopBoughtHereModel = shopBoughtHereModel;
            _walletConfiguration = walletConfiguration;
            _shopPurchaseRequestEventClass = shopPurchaseRequestEventClass;
            _shopPurchaseSystem = shopPurchaseSystem;
            _shopReviveRequestEventClass = shopReviveRequestEventClass;
            _reviveShopSystem = reviveShopSystem;
            _crewWalletBindingModel = crewWalletBindingModel;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _shopDebugMoneyRequestEventClass = shopDebugMoneyRequestEventClass;
            _shopDebugOpenAllRequestEventClass = shopDebugOpenAllRequestEventClass;
#endif
        }

        public override void OnStartServer() {
            base.OnStartServer();
            ServerSetBalance(_walletConfiguration.StartingBalance);
            _crewWalletBindingModel.Bind(this);
        }

        public override void OnStopServer() {
            _crewWalletBindingModel.Clear(this);
            base.OnStopServer();
        }

        public override void OnStartClient() {
            base.OnStartClient();
            _shopPurchaseRequestEventClass.OnPurchaseRequested += OnPurchaseRequested;
            _shopReviveRequestEventClass.OnReviveRequested += OnReviveRequested;
            _shopSaleRequestEventClass.OnSaleRequested += OnSaleRequested;
            _boughtHere.OnChange += OnBoughtHereChanged;
            PublishBoughtHere();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _shopDebugMoneyRequestEventClass.OnMoneyRequested += OnDebugMoneyRequested;
            _shopDebugOpenAllRequestEventClass.OnOpenAllRequested += OnDebugOpenAllRequested;
#endif
        }

        public override void OnStopClient() {
            _shopPurchaseRequestEventClass.OnPurchaseRequested -= OnPurchaseRequested;
            _shopReviveRequestEventClass.OnReviveRequested -= OnReviveRequested;
            _shopSaleRequestEventClass.OnSaleRequested -= OnSaleRequested;
            _boughtHere.OnChange -= OnBoughtHereChanged;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _shopDebugMoneyRequestEventClass.OnMoneyRequested -= OnDebugMoneyRequested;
            _shopDebugOpenAllRequestEventClass.OnOpenAllRequested -= OnDebugOpenAllRequested;
#endif
            base.OnStopClient();
        }

        [Server]
        public bool ServerTrySpend(long amount) {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, null);

            if (Balance < amount)
                return false;

            ServerSetBalance(Balance - amount);
            return true;
        }

        [Server]
        public void ServerEarn(long amount) {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, null);

            ServerSetBalance(Balance + amount);
            if (_progress != null)
                _progress.ServerAddEarned(amount);
        }

        [Server]
        public void ServerRecordPurchase(string moduleId, int stationIndex) {
            if (string.IsNullOrEmpty(moduleId))
                return;

            if (_boughtHereStation != stationIndex) {
                _boughtHere.Clear();
                _boughtHereStation = stationIndex;
            }

            _boughtHere.Add(moduleId);
            PublishBoughtHere();
        }

        [Server]
        public bool ServerTakeBoughtHere(string moduleId, int stationIndex) {
            if (_boughtHereStation != stationIndex || _boughtHere.Remove(moduleId) == false)
                return false;

            PublishBoughtHere();
            return true;
        }

        [Command(requiresAuthority = false)]
        private void CmdSell(string socketId, NetworkConnectionToClient sender = null) {
            if (sender.identity == null)
                return;

            _shopSaleSystem.ServerSell(this, sender.identity.GetComponent<ShopCustomer>(), socketId);
        }

        private void OnSaleRequested(string socketId) =>
            CmdSell(socketId);

        private void OnBoughtHereChanged(SyncList<string>.Operation operation, int index, string item) =>
            PublishBoughtHere();

        private void OnBoughtHereStationChanged(int previous, int current) =>
            PublishBoughtHere();

        private void PublishBoughtHere() =>
            _shopBoughtHereModel?.Set(_boughtHereStation, _boughtHere);

        [Command(requiresAuthority = false)]
        private void CmdPurchase(int entryIndex, NetworkConnectionToClient sender = null) {
            if (sender.identity == null)
                return;

            _shopPurchaseSystem.ServerPurchase(this, entryIndex, sender.identity.GetComponent<ShopCustomer>());
        }

        // PlayerKey is not a Mirror-serializable type: its id travels as a string.
        [Command(requiresAuthority = false)]
        private void CmdRevive(string targetKeyId, NetworkConnectionToClient sender = null) {
            if (sender.identity == null)
                return;

            _reviveShopSystem.ServerRevive(this, new PlayerKey(targetKeyId), sender.identity.GetComponent<ShopCustomer>());
        }

        private void OnPurchaseRequested(int entryIndex) =>
            CmdPurchase(entryIndex);

        private void OnReviveRequested(PlayerKey target) =>
            CmdRevive(target.Id);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [Command(requiresAuthority = false)]
        private void CmdDebugGrantMoney() =>
            ServerEarn(_walletConfiguration.DebugGrantAmount);

        private void OnDebugMoneyRequested() =>
            CmdDebugGrantMoney();

        [Command(requiresAuthority = false)]
        private void CmdDebugOpenAll() {
            if (_progress != null)
                _progress.ServerOpenAllTiers();
        }

        private void OnDebugOpenAllRequested() =>
            CmdDebugOpenAll();
#endif
    }
}
