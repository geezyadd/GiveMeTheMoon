using System;
using System.Collections.Generic;
using Features.HintModule.Contracts;
using UnityEngine;

namespace Features.HintModule {
    // The text and the button of every hint.
    [CreateAssetMenu(
        fileName = nameof(HintCatalog) + "_Default",
        menuName = "Configurations/HintModule/" + nameof(HintCatalog))]
    public sealed class HintCatalog : ScriptableObject {
        [SerializeField] private List<HintDefinition> _hints = new();

        public IReadOnlyList<HintDefinition> Hints => _hints;

        public HintDefinition Get(HintType type) {
            foreach (HintDefinition hint in _hints) {
                if (hint.Type == type)
                    return hint;
            }

            throw new ArgumentOutOfRangeException(nameof(type), type, "The hint catalog has no such hint.");
        }
    }
}
