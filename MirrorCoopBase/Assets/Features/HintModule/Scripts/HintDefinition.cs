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
        [Tooltip("Shown before the key when a click and a hold of the button do different things.")]
        [SerializeField] private HintPress _press;
        [SerializeField] private HintSpot _spot;

        public HintType Type => _type;
        public string Text => _text;
        public HintInput Input => _input;
        public HintPress Press => _press;
        public HintSpot Spot => _spot;

        public HintDefinition(HintType type, string text, HintInput input, HintPress press = HintPress.Unspecified) {
            _type = type;
            _text = text;
            _input = input;
            _press = press;
        }
    }
}
