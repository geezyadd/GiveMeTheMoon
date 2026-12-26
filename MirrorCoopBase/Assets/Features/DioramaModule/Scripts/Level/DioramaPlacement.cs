using System;
using Features.CharacterMovableModule.Scripts;
using Features.GameCoreModule.Contracts;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // Server: puts a player at a place of the level or before the television.
    public static class DioramaPlacement {
        // The body is turned by as much as the player's look is off the place's forward: the look is local to the body, so
        // the player comes out looking along it.
        public static void ServerPlace(NetworkIdentity player, Transform place) {
            if (player.TryGetComponent(out IPlayerBodyPlacement placement) == false
                || player.TryGetComponent(out CharacterMovableBase movable) == false)
                throw new InvalidOperationException($"{player.name} cannot be placed.");

            float turn = Mathf.DeltaAngle(movable.LookYaw, place.eulerAngles.y);
            float yaw = player.transform.eulerAngles.y + turn;
            placement.ServerPlace(new Pose(place.position, Quaternion.Euler(0f, yaw, 0f)));
        }
    }
}
