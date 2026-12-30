using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Features.PerformanceLogModule {
    // Where the lines go: the game's own log, marked [Perf], and a file per launch (PerformanceLogs in the persistent data
    // folder), the last few of them kept. A file that cannot be written leaves only the game's log.
    public sealed class PerformanceLog {
        private const string FOLDER = "PerformanceLogs";
        private const string NAME_PREFIX = "performance_";
        private const string NAME_SUFFIX = ".log";
        private const string MARK = "[Perf] ";
        private const int KEPT_COUNT = 20;

        private readonly Stopwatch _sinceStart = new();
        private StreamWriter _writer;

        public void Open() {
            _sinceStart.Restart();
            try {
                string folder = Path.Combine(Application.persistentDataPath, FOLDER);
                Directory.CreateDirectory(folder);
                _writer = new StreamWriter(Path.Combine(folder, $"{NAME_PREFIX}{DateTime.Now:yyyy-MM-dd_HH-mm-ss}{NAME_SUFFIX}")) { AutoFlush = true };
                RemoveOldest(folder);
            } catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
                Debug.LogWarning(MARK + "no file for this launch: " + exception.Message);
            }
        }

        // Details are "key=value" pairs; the numbers come out the same on every machine. The clock is there to find the
        // moment in the run's log.
        public void Write(string what, FormattableString details) {
            string seconds = _sinceStart.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture);
            string line = $"{DateTime.Now:HH:mm:ss} t={seconds} {what} {details.ToString(CultureInfo.InvariantCulture)}";
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", MARK + line);
            _writer?.WriteLine(line);
        }

        public void Close() {
            _writer?.Dispose();
            _writer = null;
        }

        // The names sort by date.
        private static void RemoveOldest(string folder) {
            foreach (string path in Directory.GetFiles(folder, NAME_PREFIX + "*" + NAME_SUFFIX)
                         .OrderByDescending(Path.GetFileName, StringComparer.Ordinal).Skip(KEPT_COUNT))
                File.Delete(path);
        }
    }
}
