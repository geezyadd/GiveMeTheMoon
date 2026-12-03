using UnityEngine;

namespace Features.ShipModule.Scripts {
    // Server: something holding the flying ship in place (a tentacle). While held the engines push nothing: the cruise
    // speed brakes to 0 at the holder's rate. The helm still turns the ship as far as the holder's turn limit lets it,
    // and knockbacks still move it.
    public interface IShipHold {
        public bool IsHeld { get; }
        public void Hold(float brakeAcceleration, IShipTurnLimit turnLimit);
        public void Release();
    }

    // Server: how far a holder lets the held ship turn. Asked before every turn step of the helm.
    public interface IShipTurnLimit {
        // position: the ship's flight position; from / to: its heading now and after this step.
        public bool AllowsTurn(Vector3 position, Quaternion from, Quaternion to);
    }
}
