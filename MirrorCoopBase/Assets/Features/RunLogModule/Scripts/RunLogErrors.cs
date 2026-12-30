using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.RunLogModule {
    // The game's own errors while a run is written: a line for the first few of each, all of them in the summary.
    public sealed class RunLogErrors {
        private const int LINES_PER_ERROR = 3;
        private const int TEXT_LENGTH = 300;

        private readonly RunLog _log;
        private readonly RunLogProblemTally _problems;
        private readonly Dictionary<string, int> _counts = new();
        private bool _isListening;

        public RunLogErrors(RunLog log, RunLogProblemTally problems) {
            _log = log;
            _problems = problems;
        }

        public void Begin() {
            _counts.Clear();
            if (_isListening)
                return;

            _isListening = true;
            Application.logMessageReceived += OnMessage;
        }

        public void End() {
            if (_isListening == false)
                return;

            _isListening = false;
            Application.logMessageReceived -= OnMessage;
        }

        private void OnMessage(string message, string stack, LogType type) {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)
                return;

            string text = OneLine(message);
            _counts.TryGetValue(text, out int count);
            _counts[text] = ++count;
            _problems.Add("error");
            if (count <= LINES_PER_ERROR)
                _log.Write("error", $"type={type} times={count} text=\"{text}\" at=\"{OneLine(FirstLine(stack))}\"");
        }

        private static string FirstLine(string text) {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            int end = text.IndexOf('\n');
            return end > 0 ? text.Substring(0, end) : text;
        }

        private static string OneLine(string text) {
            string line = text.Replace('\r', ' ').Replace('\n', ' ').Replace('"', '\'').Trim();
            return line.Length > TEXT_LENGTH ? line.Substring(0, TEXT_LENGTH) : line;
        }
    }
}
