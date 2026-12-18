using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;

namespace Features.DiveModule {
    // Where in a player the crystals go. The body moves in physics steps; its speed carries the point on to this frame,
    // so what follows it does not shake.
    public static class DiveCrystalTarget {
        public static Vector3 Point(CharacterMovableBase player) {
            IMovableBody body = player.DrivenBody;
            return body.Position + body.Velocity * (Time.time - Time.fixedTime);
        }
    }
}
