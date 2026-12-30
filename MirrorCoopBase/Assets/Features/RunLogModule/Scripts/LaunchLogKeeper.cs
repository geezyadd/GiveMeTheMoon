using System;
using System.IO;
using UnityEngine;
using Zenject;

namespace Features.RunLogModule {
    // At the game's start puts the log of the launch before it into the archive (LaunchLogs in the persistent data
    // folder). Builds only: the editor writes its log elsewhere.
    public sealed class LaunchLogKeeper : IInitializable {
        private const string FOLDER = "LaunchLogs";
        private const string PREVIOUS_LOG = "Player-prev.log";
        private const int KEPT_COUNT = 10;

        public void Initialize() {
            if (Application.isEditor)
                return;

            string dataFolder = Application.persistentDataPath;
            try {
                new LaunchLogArchive(Path.Combine(dataFolder, FOLDER), KEPT_COUNT).Keep(Path.Combine(dataFolder, PREVIOUS_LOG));
            } catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
                Debug.LogWarning("The log of the last launch is not kept: " + exception.Message);
            }
        }
    }
}
