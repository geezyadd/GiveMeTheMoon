using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.PoiPathModule.Core;
using UnityEngine;

namespace Features.PoiPathModule {
    public interface IPoiPathBodyProbe {
        // What the server's own copy of the body shows this physics step, in the path's axes; on its feet only when the
        // nearest thing under it is one of the path's floors.
        public PoiPathObservation Observe(PlayerLifeBody body, PoiPathFrame frame, IReadOnlyList<Collider> floors);

        // Forgets a body that is gone.
        public void Forget(PlayerLifeBody body);
    }
}
