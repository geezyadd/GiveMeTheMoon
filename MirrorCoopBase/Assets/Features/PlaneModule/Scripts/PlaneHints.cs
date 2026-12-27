using System;
using System.Collections.Generic;
using Features.HintModule.Contracts;

namespace Features.PlaneModule {
    // The pilot's keys in the corner of the screen: only what the plane has and, with a wing gone, only the way out.
    public sealed class PlaneHints {
        private readonly FlightHintModel _model;
        private bool _isFlying;
        private bool _canSteer;
        private bool _hasRockets;
        private bool _hasBoost;

        public PlaneHints(FlightHintModel model) =>
            _model = model;

        public void Show(bool canSteer, bool hasRockets, bool hasBoost) {
            if (_isFlying && _canSteer == canSteer && _hasRockets == hasRockets && _hasBoost == hasBoost)
                return;

            _isFlying = true;
            _canSteer = canSteer;
            _hasRockets = hasRockets;
            _hasBoost = hasBoost;
            _model.SetVehicleHints(ListOf(canSteer, hasRockets, hasBoost));
        }

        public void Hide() {
            if (_isFlying)
                _model.SetVehicleHints(Array.Empty<HintType>());

            _isFlying = false;
        }

        public static IReadOnlyList<HintType> ListOf(bool canSteer, bool hasRockets, bool hasBoost) {
            List<HintType> hints = new();
            if (canSteer) {
                hints.Add(HintType.PlaneGun);
                if (hasRockets)
                    hints.Add(HintType.PlaneRockets);
                if (hasBoost)
                    hints.Add(HintType.PlaneBoost);
                hints.Add(HintType.PlaneRoll);
            }

            hints.Add(HintType.PlaneLeave);
            return hints;
        }
    }
}
