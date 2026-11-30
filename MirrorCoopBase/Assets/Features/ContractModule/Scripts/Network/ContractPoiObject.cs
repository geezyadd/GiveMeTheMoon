using UnityEngine;

namespace Features.ContractModule.Scripts.Network {
    // A Mirror object the server spawns for a contract's point (a platform, a trap, a hint): it has no transform sync,
    // so a world shift moves it on every peer by this mark.
    public sealed class ContractPoiObject : MonoBehaviour {
    }
}
