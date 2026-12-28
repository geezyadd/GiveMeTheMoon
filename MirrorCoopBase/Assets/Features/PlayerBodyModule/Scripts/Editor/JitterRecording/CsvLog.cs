using System;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.JitterRecording {
    // A table in a file, written with no garbage, so the recording itself causes no hitches.
    public sealed class CsvLog : IDisposable {
        private readonly StreamWriter _writer;
        private readonly char[] _number = new char[32];
        private bool _hasCells;

        public CsvLog(string path, string header) {
            _writer = new StreamWriter(path);
            _writer.WriteLine(header);
        }

        public CsvLog Add(float value) {
            Separate();
            if (value.TryFormat(_number, out int length, "0.#####", CultureInfo.InvariantCulture))
                _writer.Write(_number, 0, length);

            return this;
        }

        public CsvLog Add(bool value) =>
            Add(value ? 1f : 0f);

        public CsvLog Add(Vector3 value) =>
            Add(value.x).Add(value.y).Add(value.z);

        public CsvLog Add(Quaternion value) =>
            Add(value.x).Add(value.y).Add(value.z).Add(value.w);

        // Commas would split the cell.
        public CsvLog Add(string value) {
            Separate();
            foreach (char letter in value ?? string.Empty)
                _writer.Write(letter == ',' ? ' ' : letter);

            return this;
        }

        public void EndLine() {
            _writer.WriteLine();
            _hasCells = false;
        }

        public void Flush() =>
            _writer.Flush();

        public void Dispose() =>
            _writer.Dispose();

        private void Separate() {
            if (_hasCells)
                _writer.Write(',');

            _hasCells = true;
        }
    }
}
