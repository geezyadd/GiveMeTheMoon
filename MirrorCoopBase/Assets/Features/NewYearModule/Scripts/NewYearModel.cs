using System;

namespace Features.NewYearModule {
    // Whether the game is dressed for the New Year on this peer. On from the start; the host's checkbox turns it off for
    // the whole crew.
    public sealed class NewYearModel {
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
