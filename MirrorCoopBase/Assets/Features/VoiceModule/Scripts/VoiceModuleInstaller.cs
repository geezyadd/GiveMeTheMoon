using Features.VoiceModule.Distance;
using Features.VoiceModule.Effects;
using Features.VoiceModule.Passages;
using Features.VoiceModule.Speakers;
using Features.VoiceModule.Streams;
using Features.VoiceModule.Volume;
using Zenject;

namespace Features.VoiceModule {
    public sealed class VoiceModuleInstaller : Installer<VoiceModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IVoiceStreamService>().To<VoiceStreamService>().AsSingle();
            Container.Bind<VoiceSourceService>().AsSingle();
            Container.BindInterfacesTo<VoiceEffectService>().AsSingle();
            Container.BindInterfacesTo<VoiceSpeakerSystem>().AsSingle();
            Container.BindInterfacesTo<VoiceDistanceSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<VoiceVolumeSystem>().AsSingle();
        }
    }
}
