using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.GrappleModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // On the server: where the living players are, for the yellow plane.
    public static class YellowPlaneCrew {
        // How many are this near to the place, metres.
        public static int CountNear(Vector3 place, float distance) {
            int near = 0;
            foreach (CharacterMovableBase player in Living())
                near += IsNear(player, place, distance) ? 1 : 0;

            return near;
        }

        // How many stand on the plane; only those this near to the place count.
        public static int CountAboard(YellowPlane plane, Vector3 place, float distance) {
            int aboard = 0;
            foreach (CharacterMovableBase player in Living())
                if (IsNear(player, place, distance) && TryGetRope(player, plane, out GrappleAnchor rope) && rope.IsPlanted)
                    aboard++;

            return aboard;
        }

        // On it, flying to it or hanging on the rope behind it.
        public static bool IsAnybodyHooked(YellowPlane plane) {
            foreach (CharacterMovableBase player in Living())
                if (TryGetRope(player, plane, out _))
                    return true;

            return false;
        }

        private static bool TryGetRope(CharacterMovableBase player, YellowPlane plane, out GrappleAnchor rope) {
            rope = player.TryGetComponent(out PlayerGrapple grapple) ? grapple.Anchor : GrappleAnchor.None;
            return rope.IsHooked && rope.TargetNetId == plane.netId;
        }

        private static bool IsNear(CharacterMovableBase player, Vector3 place, float distance) =>
            Vector3.Distance(player.DrivenBody.Position, place) <= distance;

        private static IEnumerable<CharacterMovableBase> Living() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out CharacterMovableBase movable)
                    && (connection.identity.TryGetComponent(out PlayerLifeBody life) == false || life.LifeState != PlayerLifeState.Dead))
                    yield return movable;
        }
    }
}
