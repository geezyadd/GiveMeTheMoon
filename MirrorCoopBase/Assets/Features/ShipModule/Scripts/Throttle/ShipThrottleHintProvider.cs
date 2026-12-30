using System;
using System.Collections.Generic;
using Features.HintModule.Contracts;
using Features.ShipModule.Scripts.Generated;

namespace Features.ShipModule.Scripts.Throttle {
    // At a station the throttle's hint says how to take off, or why the ship cannot; in flight the handle's own hint
    // is shown.
    public sealed class ShipThrottleHintProvider : IHintStateProvider {
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyShipSocketsModel _shipSocketsModel;

        public ShipThrottleHintProvider(IReadOnlyShipRunModel shipRunModel, IReadOnlyShipSocketsModel shipSocketsModel) {
            _shipRunModel = shipRunModel;
            _shipSocketsModel = shipSocketsModel;
        }

        public event Action OnStateChanged {
            add {
                _shipRunModel.OnChanged += value;
                _shipSocketsModel.OnStatesChanged += value;
            }
            remove {
                _shipRunModel.OnChanged -= value;
                _shipSocketsModel.OnStatesChanged -= value;
            }
        }

        public bool TrySelect(InteractionHint hint, List<HintType> selected) {
            if (hint.TryGetComponent(out ShipThrottleInteractable throttle) == false)
                return false;

            switch (throttle.LaunchReadiness) {
                case ShipLaunchReadiness.Ready:
                    selected.Add(HintType.TakeOff);
                    return true;
                case ShipLaunchReadiness.MissingRequiredModule:
                    selected.Add(HintType.MissingModule);
                    return true;
                case ShipLaunchReadiness.RouteEnded:
                    selected.Add(HintType.RouteEnded);
                    return true;
                case ShipLaunchReadiness.NotAtStation:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException(nameof(hint), throttle.LaunchReadiness, "A launch readiness the throttle has no hint for.");
            }
        }
    }
}
