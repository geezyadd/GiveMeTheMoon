using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Server;
using Features.ContractModule.Scripts.Sources;
using Features.ContractModule.Scripts.Systems;
using Features.ContractModule.Scripts.UI;
using Features.ContractModule.Scripts.UI.Tasks;
using Features.SonarModule.Contracts;
using Zenject;

namespace Features.ContractModule.Scripts.Installers {
    public sealed class ContractModuleInstaller : Installer<ContractModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IContractWeightedPicker>().To<ContractWeightedPicker>().AsSingle();
            Container.Bind<IContractTierSelector>().To<ContractTierSelector>().AsSingle();
            Container.Bind<IContractOfferService>().To<ContractOfferService>().AsSingle();
            Container.Bind<IPoiVariantAvailabilityRule>().To<PoiVariantAvailabilityRule>().AsSingle();
            Container.Bind<IPoiVariantMixer>().To<PoiVariantMixer>().AsSingle();
            Container.Bind<IContractDefinitionLookup>().To<ContractDefinitionLookup>().AsSingle();
            Container.Bind<IContractRequestRule>().To<ContractRequestRule>().AsSingle();
            Container.Bind<IContractBoardAccessRule>().To<ContractBoardAccessRule>().AsSingle();
            Container.Bind<IContractBoardAccessService>().To<ContractBoardAccessService>().AsSingle();
            Container.Bind<ContractPoiDataValidator>().AsSingle();
            Container.BindInterfacesTo<ContractTierCatalogValidator>().AsSingle();
            Container.BindInterfacesTo<ContractBoardConfigurationValidator>().AsSingle();
            Container.Bind<IContractCrewCount>().To<ContractCrewCount>().AsSingle();
            Container.Bind<IContractStateService>().To<ContractStateService>().AsSingle();
            Container.Bind<IContractPoiReplanner>().To<ContractPoiReplanner>().AsSingle();
            Container.BindInterfacesTo<ContractPoiReplanSystem>().AsSingle();
            Container.Bind<IContractArrivalHandler>().To<ContractArrivalHandler>().AsSingle();
            Container.Bind<IContractRunSeedSource>().To<ContractRunSeedSource>().AsSingle();
            Container.Bind<IContractBoardSystem>().To<ContractBoardSystem>().AsSingle();
            Container.BindInterfacesTo<ContractRunSystem>().AsSingle();
            Container.BindInterfacesTo<ContractBoardVisitSystem>().AsSingle();
            Container.BindInterfacesTo<ContractBoardWindowSystem>().AsSingle();
            Container.BindInterfacesTo<ContractBoardRangeSystem>().AsSingle();
            Container.BindInterfacesTo<ContractHudWindowSystem>().AsSingle();
            Container.Bind<IContractProgressText>().To<ContractProgressText>().AsSingle();
            Container.Bind<ICrewTaskRule>().To<CrewTaskRule>().AsSingle();
            Container.BindInterfacesTo<ContractTensionLimitsSystem>().AsSingle();
            InstallPointsOfInterest();
        }

        private void InstallPointsOfInterest() {
            Container.Bind<IPoiVariantLookup>().To<PoiVariantLookup>().AsSingle();
            Container.Bind<IContractConstellations>().To<ContractConstellations>().AsSingle();
            Container.Bind<IContractSky>().To<ContractSky>().AsSingle();
            Container.Bind<IContractSightingService>().To<ContractSightingService>().AsSingle();
            Container.BindInterfacesTo<ContractSightingSystem>().AsSingle();
            Container.BindInterfacesTo<ContractSkyGuideSystem>().AsSingle();
            Container.BindInterfacesTo<ContractParcelService>().AsSingle();
            Container.BindInterfacesTo<ContractPoiDiscoverySystem>().AsSingle();
            Container.BindInterfacesTo<ContractPoiDirectorSensor>().AsSingle();
            Container.BindInterfacesTo<ContractParcelDirectorSensor>().AsSingle();
            Container.Bind<IContractPoiPlanner>().To<ContractPoiPlanner>().AsSingle();
            Container.Bind<IContractFieldRequestWriter>().To<ContractFieldRequestWriter>().AsSingle();
            Container.Bind<IContractPoiPlatforms>().To<ContractPoiPlatforms>().AsSingle();
            Container.Bind<IPoiSlotFiller>().To<PoiSlotFiller>().AsSingle();
            Container.Bind<IPoiHintChooser>().To<PoiHintChooser>().AsSingle();
            Container.BindInterfacesTo<ContractCards>().AsSingle();
            Container.BindInterfacesTo<ContractObservatoryService>().AsSingle();
            Container.Bind<IContractPoiOpener>().To<ContractPoiOpener>().AsSingle();
            Container.Bind<IContractPoiProgress>().To<ContractPoiProgress>().AsSingle();
            Container.BindInterfacesTo<ContractPoiFieldListener>().AsSingle();
            Container.BindInterfacesTo<ContractPoiWorldShift>().AsSingle();
            Container.BindInterfacesTo<ContractPoiPrefabRegistrationSystem>().AsSingle();
            Container.Bind<ISonarContactSource>().To<ContractPoiSonarContactSource>().AsSingle();
        }
    }
}
