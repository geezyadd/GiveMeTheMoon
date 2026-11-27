using Mirror;
using UnityEngine;

namespace Features.PirateModule.Configuration {
    // The lobby pirates: their prefab, how many the server spawns on the pirate island and the colour of their body.
    [CreateAssetMenu(fileName = nameof(PirateConfiguration) + "_Default", menuName = "Configurations/Pirate/" + nameof(PirateConfiguration))]
    public sealed class PirateConfiguration : ScriptableObject {
        [Tooltip("The pirate's body: the player's body, movement, ragdoll and animator without the human player's parts.")]
        [SerializeField] private NetworkIdentity _prefab;
        [Tooltip("Pirates the server spawns on the island, each at its own walk point; at most as many as the island has points.")]
        [SerializeField, Min(0)] private int _count = 3;
        [Tooltip("The colour of the pirate's body, so it does not look like a player.")]
        [SerializeField] private Color _bodyColor = new Color(0.55f, 0.12f, 0.1f);

        public NetworkIdentity Prefab => _prefab;
        public int Count => _count;
        public Color BodyColor => _bodyColor;
    }
}
