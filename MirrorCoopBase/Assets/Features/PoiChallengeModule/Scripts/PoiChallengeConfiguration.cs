using Mirror;
using UnityEngine;

namespace Features.PoiChallengeModule {
    [CreateAssetMenu(fileName = nameof(PoiChallengeConfiguration) + "_Default", menuName = "Configurations/PoiChallengeModule/" + nameof(PoiChallengeConfiguration))]
    public sealed class PoiChallengeConfiguration : ScriptableObject {
        [Tooltip("The plain item a lobby dome gives once it opens instead of a contract's card; registered on every client.")]
        [SerializeField] private NetworkIdentity _testItemPrefab;

        public NetworkIdentity TestItemPrefab =>
            _testItemPrefab;
    }
}
