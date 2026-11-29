using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Server;
using Features.ContractModule.Scripts.Systems;
using Zenject;

namespace Features.ContractModule.Scripts.Installers {
    public sealed class ContractModuleInstaller : Installer<ContractModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IContractWeightedPicker>().To<ContractWeightedPicker>().AsSingle();
            Container.Bind<IContractTierSelector>().To<ContractTierSelector>().AsSingle();
            Container.Bind<IContractOfferService>().To<ContractOfferService>().AsSingle();
            Container.Bind<IPoiVariantMixer>().To<PoiVariantMixer>().AsSingle();
            Container.Bind<IContractDefinitionLookup>().To<ContractDefinitionLookup>().AsSingle();
            Container.Bind<IContractRequestRule>().To<ContractRequestRule>().AsSingle();
            Container.Bind<IContractBoardAccessRule>().To<ContractBoardAccessRule>().AsSingle();
            Container.Bind<IContractBoardAccessService>().To<ContractBoardAccessService>().AsSingle();
            Container.Bind<ContractPoiDataValidator>().AsSingle();
            Container.BindInterfacesTo<ContractTierCatalogValidator>().AsSingle();
            Container.BindInterfacesTo<ContractBoardConfigurationValidator>().AsSingle();
            Container.Bind<IContractStateService>().To<ContractStateService>().AsSingle();
            Container.Bind<IContractArrivalHandler>().To<ContractArrivalHandler>().AsSingle();
            Container.Bind<IContractRunSeedSource>().To<ContractRunSeedSource>().AsSingle();
            Container.Bind<IContractBoardSystem>().To<ContractBoardSystem>().AsSingle();
            Container.BindInterfacesTo<ContractRunSystem>().AsSingle();
            Container.BindInterfacesTo<ContractBoardVisitSystem>().AsSingle();
            Container.BindInterfacesTo<ContractBoardWindowSystem>().AsSingle();
            Container.BindInterfacesTo<ContractBoardRangeSystem>().AsSingle();
        }
    }
}
