using UnityEngine;

namespace Features.ShipModule.Scripts.Throttle {
    public interface IShipThrottlePullRule {
        // How much of the mouse's look (x right, y up) pulls the handle toward Full: the handle goes along
        // handleForward, the player looks along viewForward and up is the deck's.
        public float Pull(Vector2 look, Vector3 handleForward, Vector3 viewForward, Vector3 up);
    }
}
