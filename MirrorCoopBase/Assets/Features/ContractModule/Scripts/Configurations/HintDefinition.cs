using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // A hint the crew finds on a POI: the text shown to everyone, its icon and the prefab lying on the platform.
    [CreateAssetMenu(fileName = "Hint_", menuName = "Configurations/ContractModule/" + nameof(HintDefinition))]
    public sealed class HintDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [SerializeField, TextArea] private string _text;
        [SerializeField] private Sprite _icon;
        [SerializeField] private GameObject _prefab;

        public string Id =>
            _id;

        public string Text =>
            _text;

        public Sprite Icon =>
            _icon;

        public GameObject Prefab =>
            _prefab;
    }
}
