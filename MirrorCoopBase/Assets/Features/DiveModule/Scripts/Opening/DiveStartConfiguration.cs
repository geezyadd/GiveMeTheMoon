using UnityEngine;

namespace Features.DiveModule.Opening {
    // How a run starts. The host's copy decides for the whole crew.
    [CreateAssetMenu(
        fileName = nameof(DiveStartConfiguration) + "_Default",
        menuName = "Configurations/DiveModule/" + nameof(DiveStartConfiguration))]
    public sealed class DiveStartConfiguration : ScriptableObject {
        [Tooltip("On: the crew starts in front of the trader's shop, with no opening shot and the planet already blown up " +
            "(for testing). Off: the normal start on the far platform with the opening.")]
        [SerializeField] private bool _startsAtShop;
        [Tooltip("On: like at the shop, but the crew stands on the yellow plane's island, where the first cartridge already is " +
            "(for testing).")]
        [SerializeField] private bool _startsAtCartridgeIsland;

        public bool StartsAtShop => _startsAtShop;
        public bool StartsAtCartridgeIsland => _startsAtCartridgeIsland;
    }
}
