using Features.SonarModule.Scripts.Configurations;

namespace Features.SonarModule.Scripts.Core {
    public interface ISonarProfileService {
        // The profile of the radar module installed under this peer's sonar console (the default one when none fits).
        public SonarRadarProfile GetProfile();
        // The profile of the module with this id (the default one when none fits or the id is empty).
        public SonarRadarProfile GetProfile(string moduleId);
    }
}
