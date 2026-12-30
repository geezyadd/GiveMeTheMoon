using System;
using System.IO;
using System.Linq;

namespace Features.RunLogModule {
    // Copies of the game's own logs of past launches: Unity keeps only the last two, so the log of a launch that crashed
    // is gone after two more. A copy is named by when its log ended; past the number to keep, the oldest go.
    public sealed class LaunchLogArchive {
        private const string NAME_PREFIX = "launch_";
        private const string NAME_SUFFIX = ".log";

        private readonly string _folder;
        private readonly int _keptCount;

        public LaunchLogArchive(string folder, int keptCount) {
            _folder = folder;
            _keptCount = keptCount;
        }

        // Nothing to do without the log, or with its copy already there.
        public void Keep(string logPath) {
            if (File.Exists(logPath) == false)
                return;

            Directory.CreateDirectory(_folder);
            string copyPath = Path.Combine(_folder, NameOf(File.GetLastWriteTime(logPath)));
            if (File.Exists(copyPath) == false)
                File.Copy(logPath, copyPath);

            RemoveOldest();
        }

        private static string NameOf(DateTime endedAt) =>
            $"{NAME_PREFIX}{endedAt:yyyy-MM-dd_HH-mm-ss}{NAME_SUFFIX}";

        // The names sort by date.
        private void RemoveOldest() {
            foreach (string path in Directory.GetFiles(_folder, NAME_PREFIX + "*" + NAME_SUFFIX)
                         .OrderByDescending(Path.GetFileName, StringComparer.Ordinal).Skip(_keptCount))
                File.Delete(path);
        }
    }
}
