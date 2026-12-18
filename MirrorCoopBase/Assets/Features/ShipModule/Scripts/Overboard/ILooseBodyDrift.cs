using UnityEngine;

namespace Features.ShipModule.Scripts.Overboard {
    // Server: puts a loose body under the weightless drift right away, for one spawned out in open space; otherwise it
    // would fall until the next check of the overboard items. Over a floor the next check gives it its gravity back.
    public interface ILooseBodyDrift {
        public void ServerStartDrift(Rigidbody body);
    }
}
