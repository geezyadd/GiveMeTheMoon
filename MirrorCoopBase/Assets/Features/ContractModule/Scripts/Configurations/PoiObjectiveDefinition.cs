using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // What the crew must do on a POI for it to count as done. Each objective type is its own asset class with its
    // own server logic (added in a later stage), never a branch on the type.
    public abstract class PoiObjectiveDefinition : ScriptableObject {
        [SerializeField] private string _id;

        public string Id =>
            _id;
    }
}
