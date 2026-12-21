using System;
using System.IO;
using UnityEngine;

namespace Features.RunLogModule {
    // Where the lines go: the game's own log, marked [Run], and a file per run, which later launches do not overwrite
    // (RunLogs in the persistent data folder). A file that cannot be written leaves only the game's log.
    public sealed class RunLogFile {
        private const string FOLDER = "RunLogs";
        private const string MARK = "[Run] ";

        private StreamWriter _writer;

        public void Open(DateTime startedAt, string role) {
            try {
                string folder = Path.Combine(Application.persistentDataPath, FOLDER);
                Directory.CreateDirectory(folder);
                _writer = new StreamWriter(Path.Combine(folder, $"run_{startedAt:yyyy-MM-dd_HH-mm-ss}_{role}.log")) { AutoFlush = true };
            } catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
                Debug.LogWarning(MARK + "no file for this run: " + exception.Message);
            }
        }

        public void WriteLine(string line) {
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", MARK + line);
            _writer?.WriteLine(line);
        }

        public void Close() {
            _writer?.Dispose();
            _writer = null;
        }
    }
}
