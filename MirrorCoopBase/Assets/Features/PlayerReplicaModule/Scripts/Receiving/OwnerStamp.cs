using System;

namespace Features.PlayerReplicaModule.Receiving {
    // When a client owner took its packet, on the server's clock. The owner stamps the packet itself, from Mirror's
    // synced clock at the physics step it sampled the body, so the stamps step as evenly as the body moves. The server's
    // own estimate (the arrival minus half the round trip) carries the network's jitter and the server's frame time:
    // at drift speed (about 26 m/s) every 10 ms of it moved a copy's target by a quarter of a metre, and the copy
    // jerked toward it. The owner's stamp is taken unless it is far from the server's estimate (the owner's clock is not
    // synced yet, or the value is broken), and it is never later than the server's now.
    public static class OwnerStamp {
        public static double Choose(double ownerStamp, double serverEstimate, double serverNow, double maxSkewSeconds) {
            if (double.IsNaN(ownerStamp) || double.IsInfinity(ownerStamp))
                return serverEstimate;

            if (Math.Abs(ownerStamp - serverEstimate) > maxSkewSeconds)
                return serverEstimate;

            return Math.Min(ownerStamp, serverNow);
        }
    }
}
