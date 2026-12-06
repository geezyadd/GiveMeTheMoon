using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.SonarModule.Data;
using Features.SonarModule.Scripts.Configurations;

namespace Features.SonarModule.Scripts.Core {
    // Which radar tier the console's socket holds: its installed module id against the configuration's profiles.
    public sealed class SonarProfileService : ISonarProfileService {
        private readonly SonarConfiguration _sonarConfiguration;
        private readonly SonarConsoleBindingModel _sonarConsoleBindingModel;
        private readonly IShipClientBindingModel _shipClientBindingModel;

        public SonarProfileService(SonarConfiguration sonarConfiguration, SonarConsoleBindingModel sonarConsoleBindingModel,
                                   IShipClientBindingModel shipClientBindingModel) {
            _sonarConfiguration = sonarConfiguration;
            _sonarConsoleBindingModel = sonarConsoleBindingModel;
            _shipClientBindingModel = shipClientBindingModel;
        }

        public SonarRadarProfile GetProfile() =>
            GetProfile(FindInstalledModuleId());

        public SonarRadarProfile GetProfile(string moduleId) {
            if (string.IsNullOrEmpty(moduleId))
                return _sonarConfiguration.DefaultProfile;

            IReadOnlyList<SonarRadarProfile> profiles = _sonarConfiguration.RadarProfiles;
            for (int i = 0; i < profiles.Count; i++) {
                if (profiles[i] != null && profiles[i].Module != null && profiles[i].Module.Id == moduleId)
                    return profiles[i];
            }

            return _sonarConfiguration.DefaultProfile;
        }

        private string FindInstalledModuleId() {
            ShipBase ship = _shipClientBindingModel.Ship;
            string socketId = _sonarConsoleBindingModel.SocketId;
            if (ship == null || string.IsNullOrEmpty(socketId))
                return null;

            foreach (ShipSocket socket in ship.Sockets) {
                if (socket != null && socket.SocketId == socketId)
                    return socket.InstalledModuleId;
            }

            return null;
        }
    }
}
