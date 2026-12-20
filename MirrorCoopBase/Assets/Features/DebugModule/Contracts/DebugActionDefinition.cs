using System;

namespace Features.DebugModule.Contracts {
    // One button of the debug window, or one checkbox (an action that is on or off). The availability check returns why the action cannot run now (host only, not in
    // flight...) or null when it can; it is asked every frame while the window is open, so it must not allocate.
    public sealed class DebugActionDefinition {
        private readonly Func<string> _readUnavailableReason;
        private readonly Action _run;
        private readonly Action<float> _runWithValue;
        private readonly Func<bool> _readIsOn;
        private readonly Action<bool> _setOn;

        public string Section { get; }
        public string Label { get; }
        public string Description { get; }
        public DebugActionValue Value { get; }
        public bool HasValue => Value != null;
        public bool IsToggle => _readIsOn != null;
        public bool IsOn => IsToggle && _readIsOn();

        public DebugActionDefinition(string section, string label, string description, Func<string> readUnavailableReason, Action run) {
            Section = section;
            Label = label;
            Description = description;
            _readUnavailableReason = readUnavailableReason;
            _run = run;
        }

        public DebugActionDefinition(string section, string label, string description, Func<string> readUnavailableReason, DebugActionValue value, Action<float> run) {
            Section = section;
            Label = label;
            Description = description;
            _readUnavailableReason = readUnavailableReason;
            Value = value;
            _runWithValue = run;
        }

        public DebugActionDefinition(string section, string label, string description, Func<string> readUnavailableReason, Func<bool> readIsOn, Action<bool> setOn) {
            Section = section;
            Label = label;
            Description = description;
            _readUnavailableReason = readUnavailableReason;
            _readIsOn = readIsOn;
            _setOn = setOn;
        }

        public string ReadUnavailableReason() =>
            _readUnavailableReason();

        // A checkbox turns over whatever the value.
        public void Run(float value) {
            if (IsToggle)
                _setOn(_readIsOn() == false);
            else if (HasValue)
                _runWithValue(value);
            else
                _run();
        }
    }
}
