using UnityEngine;

namespace Features.ShipModule.Scripts.Overboard {
    // The ball around everything the overboard rule counts to an area: its floors' bounds widened by the volume's edge
    // and band of heights, and a margin, so a body is known before the rule has to decide about it.
    public static class OverboardBodyZoneShape {
        public static BoundingSphere Around(Bounds floors, ShipOverboardConfiguration configuration) {
            Vector3 edge = new(configuration.VolumeEdgeMeters, 0f, configuration.VolumeEdgeMeters);
            Bounds space = floors;
            space.Encapsulate(floors.min - edge + Vector3.up * configuration.VolumeMinHeightMeters);
            space.Encapsulate(floors.max + edge + Vector3.up * configuration.VolumeMaxHeightMeters);
            return new BoundingSphere(space.center, space.extents.magnitude + configuration.BodyZoneMarginMeters);
        }
    }
}
