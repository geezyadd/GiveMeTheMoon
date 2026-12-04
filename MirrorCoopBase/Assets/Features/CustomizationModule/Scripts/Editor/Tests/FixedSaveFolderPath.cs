using Features.SavingSystemModule;

namespace Features.CustomizationModule.Editor.Tests {
    public sealed class FixedSaveFolderPath : ISaveFolderPath {
        private readonly string _folderPath;

        public FixedSaveFolderPath(string folderPath) =>
            _folderPath = folderPath;

        public string GetFolderPath() =>
            _folderPath;
    }
}
