using System;

namespace Features.DiveModule.Backdrop {
    // Whether this peer sees the light far behind the rocks. On from the start; the debug window turns it over.
    public sealed class DiveBackdropLightModel {
        private bool _isOn = true;

        public event Action Changed;

        public bool IsOn {
            get => _isOn;
            set {
                if (_isOn == value)
                    return;

                _isOn = value;
                Changed?.Invoke();
            }
        }
    }
}
