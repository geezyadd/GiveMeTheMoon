using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.ShopModule.Scripts.Systems;
using Features.ShopModule.Scripts.UI;
using Zenject;

namespace Features.ShopModule.Scripts.Installers {
    public sealed class ShopModuleInstaller : Installer<ShopModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<ShopModel>().AsSingle();
            Container.Bind<ShopPurchaseRequestEventClass>().AsSingle();
            Container.Bind<ShopReviveRequestEventClass>().AsSingle();
            Container.Bind<IShopAccessRule>().To<ShopAccessRule>().AsSingle();
            Container.Bind<IShopAccessService>().To<ShopAccessService>().AsSingle();
            Container.BindInterfacesTo<ShopKioskConfigurationValidator>().AsSingle();
            Container.Bind<IShopPurchaseService>().To<ShopPurchaseService>().AsSingle();
            Container.Bind<IShopTreeService>().To<ShopTreeService>().AsSingle();
            Container.BindInterfacesTo<ShopStock>().AsSingle();
            Container.Bind<Features.DiveModule.Progress.IDiveStockNews>().To<ShopStockNews>().AsSingle();
            Container.BindInterfacesAndSelfTo<OwnCarriedTools>().AsSingle();
            Container.Bind<IShopItemStatsService>().To<ShopItemStatsService>().AsSingle();
            Container.Bind<IShopItemSpawnService>().To<ShopItemSpawnService>().AsSingle();
            Container.Bind<IShopToolHandout>().To<ShopToolHandout>().AsSingle();
            Container.Bind<ShopToolReturn>().AsSingle();
            Container.BindInterfacesTo<RejoinToolSystem>().AsSingle();
            Container.Bind<ICrystalSaleSystem>().To<CrystalSaleSystem>().AsSingle();
            Container.Bind<IShopModuleSlotRule>().To<ShopModuleSlotRule>().AsSingle();
            Container.Bind<IShopPurchaseSystem>().To<ShopPurchaseSystem>().AsSingle();
            Container.Bind<ShopSaleRequestEventClass>().AsSingle();
            Container.Bind<ShopBoughtHereModel>().AsSingle();
            Container.Bind<ShopSaleOfferModel>().AsSingle();
            Container.Bind<IShopSaleRule>().To<ShopSaleRule>().AsSingle();
            Container.Bind<IShopSaleSystem>().To<ShopSaleSystem>().AsSingle();
            Container.BindInterfacesTo<ShopSaleOfferSystem>().AsSingle();
            Container.Bind<IReviveRule>().To<ReviveRule>().AsSingle();
            Container.BindInterfacesTo<ReviveConfigurationValidator>().AsSingle();
            Container.BindInterfacesTo<ShopCatalogTabsValidator>().AsSingle();
            Container.Bind<IDeadCrewService>().To<DeadCrewService>().AsSingle();
            Container.Bind<IReviveShopSystem>().To<ReviveShopSystem>().AsSingle();
            Container.BindInterfacesTo<ShopWindowSystem>().AsSingle();
            Container.BindInterfacesTo<ShopKioskHintProvider>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<ShopDebugOpenSystem>().AsSingle();
            Container.Bind<ShopDebugMoneyRequestEventClass>().AsSingle();
            Container.BindInterfacesTo<ShopDebugMoneySystem>().AsSingle();
            Container.Bind<ShopDebugOpenAllRequestEventClass>().AsSingle();
            Container.BindInterfacesTo<ShopDebugOpenAllSystem>().AsSingle();
            Container.BindInterfacesTo<ShopDebugSectorSystem>().AsSingle();
#endif
            Container.BindInterfacesTo<ShopKioskRangeSystem>().AsSingle();
            Container.BindInterfacesTo<DeadCrewSystem>().AsSingle();
            Container.BindInterfacesTo<FieldTargetRewardSystem>().AsSingle();
            Container.BindInterfacesTo<ContractRewardSystem>().AsSingle();
        }
    }
}
