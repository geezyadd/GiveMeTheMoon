using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // Where the living players are, for the yellow plane and its note. Only on the server.
    public static class YellowPlaneCrew {
        public static bool IsAnybodyNear(Vector3 place, float distance) =>
            FindNearest(place, distance) != null;

        // The nearest player no farther than this from the place, metres; null: nobody.
        public static CharacterMovableBase FindNearest(Vector3 place, float distance) {
            CharacterMovableBase nearest = null;
            foreach (CharacterMovableBase player in Living()) {
                float away = Vector3.Distance(player.DrivenBody.Position, place);
                if (away > distance)
                    continue;

                nearest = player;
                distance = away;
            }

            return nearest;
        }

        private static IEnumerable<CharacterMovableBase> Living() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out CharacterMovableBase movable)
                    && (connection.identity.TryGetComponent(out PlayerLifeBody life) == false || life.LifeState != PlayerLifeState.Dead))
                    yield return movable;
        }
    }
}
