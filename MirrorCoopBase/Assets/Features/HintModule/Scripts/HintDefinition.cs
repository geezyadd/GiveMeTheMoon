using System;
using Features.HintModule.Contracts;
using UnityEngine;

namespace Features.HintModule {
    [Serializable]
    public sealed class HintDefinition {
        [SerializeField] private HintType _type;
        [Tooltip("Two or three words; the button is shown next to them.")]
        [SerializeField] private string _text;
        [SerializeField] private HintInput _input;

        public HintType Type => _type;
        public string Text => _text;
        public HintInput Input => _input;

        public HintDefinition(HintType type, string text, HintInput input) {
            _type = type;
            _text = text;
            _input = input;
        }
    }
}
