using UnityEngine;

namespace Features.PlayerLifeModule.Scripts {
    // Where a scene brings dead players back.
    public interface IPlayerRespawnPlace {
        public Pose TakePose(PlayerLifeBody body);
    }
}
