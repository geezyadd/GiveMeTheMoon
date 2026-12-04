using Features.CharacterMovableModule.Scripts;
using Features.FloatingControllerModule;
using Features.ShipModule.Scripts.Riding;
using Mirror;
using UnityEngine;

namespace Features.TelescopeModule.Core {
    // Holds the observer at the telescope's seat point, as a turret holds its gunner: out of the physics and placed
    // there every frame, so they go round with the tube. Every peer does it from the synced observer and the aim it
    // shows; nothing more is sent.
    public sealed class TelescopeSeat {
        private readonly Transform _seatPoint;

        private NetworkIdentity _observer;
        private CharacterMovableBase _movable;
        private ShipRideBody _body;
        private Vector3 _offset;

        public bool IsTaken => _body != null;

        public TelescopeSeat(Transform seatPoint) =>
            _seatPoint = seatPoint;

        // Every frame, after the tube has turned (null: nobody). A player who is gone is simply forgotten.
        public void Refresh(NetworkIdentity observer) {
            if (IsTaken && (_observer == null || observer != _observer))
                Release();
            if (IsTaken == false && observer != null)
                Take(observer);
            if (IsTaken)
                _body.PlaceAt(_seatPoint, _offset);
        }

        private void Take(NetworkIdentity observer) {
            FloatingController floating = observer.GetComponent<FloatingController>();
            _observer = observer;
            _movable = observer.GetComponent<CharacterMovableBase>();
            _offset = Vector3.up * floating.StandHeight;
            _body = new ShipRideBody(observer.transform, _movable.Body, floating);
            _body.Attach(_seatPoint, _offset);
            // A telescope on something that moves (a carrier among its parents) takes its observer along.
            _movable.SetHeld(true, _seatPoint.GetComponentInParent<ICarrier>());
        }

        private void Release() {
            if (_observer != null) {
                _body.Detach(false, Vector3.zero);
                _movable.SetHeld(false);
            }

            _observer = null;
            _movable = null;
            _body = null;
        }
    }
}
