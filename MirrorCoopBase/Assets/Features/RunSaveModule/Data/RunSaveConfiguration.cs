using UnityEngine;

namespace Features.RunSaveModule.Data {
    [CreateAssetMenu(
        fileName = nameof(RunSaveConfiguration) + "_Default",
        menuName = "Configurations/RunSaveModule/" + nameof(RunSaveConfiguration))]
    public sealed class RunSaveConfiguration : ScriptableObject {
        [Tooltip("The run is written this often, seconds.")]
        [SerializeField, Min(5f)] private float _saveEverySeconds = 60f;
        [Tooltip("And this long after a purchase, seconds.")]
        [SerializeField, Min(0f)] private float _saveAfterPurchaseSeconds = 2f;

        public float SaveEverySeconds => _saveEverySeconds;
        public float SaveAfterPurchaseSeconds => _saveAfterPurchaseSeconds;
    }
}
