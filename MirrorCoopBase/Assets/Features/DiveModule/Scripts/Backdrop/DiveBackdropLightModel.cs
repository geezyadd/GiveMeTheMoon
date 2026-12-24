using System;

namespace Features.DiveModule.Backdrop {
    // Whether this peer sees the light far behind the rocks. Off until it is decided on; the debug window turns it over.
    public sealed class DiveBackdropLightModel {
        private bool _isOn;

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
