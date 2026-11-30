using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    [CreateAssetMenu(fileName = nameof(ContractBoardConfiguration) + "_Default", menuName = "Configurations/ContractModule/" + nameof(ContractBoardConfiguration))]
    public sealed class ContractBoardConfiguration : ScriptableObject {
        [Tooltip("How close to the board a player must stand to open it.")]
        [SerializeField, Min(0f)] private float _openDistance = 5f;

        [Tooltip("The open board window closes once the player is farther than this from the board. Above the open distance so the window does not flicker at the edge.")]
        [SerializeField, Min(0f)] private float _keepOpenDistance = 6f;

        [Tooltip("How close to the board the server accepts a take or a decline: the keep-open distance plus slack for latency.")]
        [SerializeField, Min(0f)] private float _requestDistance = 7f;

        public float OpenDistance =>
            _openDistance;

        public float KeepOpenDistance =>
            _keepOpenDistance;

        public float RequestDistance =>
            _requestDistance;
    }
}
