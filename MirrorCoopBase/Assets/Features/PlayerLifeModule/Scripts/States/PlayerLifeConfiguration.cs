using UnityEngine;

namespace Features.PlayerLifeModule.Scripts {
    [CreateAssetMenu(
        fileName = nameof(PlayerLifeConfiguration) + "_Default",
        menuName = "Configurations/PlayerLifeModule/" + nameof(PlayerLifeConfiguration))]
    public sealed class PlayerLifeConfiguration : ScriptableObject {
        [SerializeField, Min(0f)] private float _allDeadReturnDelay = 3f;

        [Tooltip("In a scene with a respawn place: a dead player comes back this long after the death, seconds.")]
        [SerializeField, Min(0f)] private float _respawnDelay = 3f;

        public float AllDeadReturnDelay =>
            _allDeadReturnDelay;

        public float RespawnDelay =>
            _respawnDelay;
    }
}
