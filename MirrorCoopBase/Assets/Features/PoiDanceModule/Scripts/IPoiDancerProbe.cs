using System.Collections.Generic;
using Features.PoiDanceModule.Core;
using UnityEngine;

namespace Features.PoiDanceModule {
    public interface IPoiDancerProbe {
        // Every player the server has a body for, as the dance sees them on this floor now; the bodies' middles go into
        // positions in the same order.
        public void Observe(PoiDanceFloorArea floor, List<PoiDancer> dancers, List<Vector3> positions);
    }
}
