using System;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine.InputSystem;

namespace Features.HintModule {
    // The short name of the key bound to a hint's button. It is read from the binding's path, not from the display
    // name, which follows the keyboard's language.
    public sealed class HintKeyLabelService : IHintKeyLabelService {
        private const string KEYBOARD_GROUP = "Keyboard and Mouse";
        private const string LEFT_MOUSE_PATH = "<Mouse>/leftButton";
        private const string RIGHT_MOUSE_PATH = "<Mouse>/rightButton";
        private const string MIDDLE_MOUSE_PATH = "<Mouse>/middleButton";

        private readonly InputActions _inputActions;

        public HintKeyLabelService(InputActions inputActions) =>
            _inputActions = inputActions;

        public string GetLabel(HintInput input) =>
            input switch {
                HintInput.None => string.Empty,
                HintInput.Interact => ReadLabel(_inputActions.MovementMap.Grab),
                HintInput.Fire => ReadLabel(_inputActions.MovementMap.Fire),
                HintInput.Release => ReadLabel(_inputActions.MovementMap.Release),
                _ => throw new ArgumentOutOfRangeException(nameof(input), input, "No key label for this hint input.")
            };

        private static string ReadLabel(InputAction action) {
            int bindingIndex = action.GetBindingIndex(InputBinding.MaskByGroup(KEYBOARD_GROUP));
            return bindingIndex < 0 ? string.Empty : ToLabel(action.bindings[bindingIndex].effectivePath);
        }

        private static string ToLabel(string path) =>
            path switch {
                LEFT_MOUSE_PATH => "LMB",
                RIGHT_MOUSE_PATH => "RMB",
                MIDDLE_MOUSE_PATH => "MMB",
                _ => path.Substring(path.LastIndexOf('/') + 1).ToUpperInvariant()
            };
    }
}
