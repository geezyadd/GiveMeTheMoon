using System;
using System.Linq;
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
        private const string MOUSE_MOVE_PATH = "<Mouse>/delta";

        private const string LEFT_SHIFT_PATH = "<Keyboard>/leftShift";

        private static readonly string[] SIDE_PARTS = { "left", "right" };
        private static readonly string[] MOVE_PARTS = { "up", "left", "down", "right" };

        private readonly InputActions _inputActions;

        public HintKeyLabelService(InputActions inputActions) =>
            _inputActions = inputActions;

        public string GetLabel(HintInput input) =>
            input switch {
                HintInput.None => string.Empty,
                HintInput.Interact => ReadLabel(_inputActions.MovementMap.Grab),
                HintInput.Fire => ReadLabel(_inputActions.MovementMap.Fire),
                HintInput.Release => ReadLabel(_inputActions.MovementMap.Release),
                HintInput.Grapple => ReadLabel(_inputActions.MovementMap.HandHold),
                HintInput.ReleaseRope => ReadLabel(_inputActions.MovementMap.Reload),
                HintInput.Jump => ReadLabel(_inputActions.MovementMap.Jump),
                HintInput.Ability1 => ReadLabel(_inputActions.MovementMap.Ability1),
                HintInput.Ability2 => ReadLabel(_inputActions.MovementMap.Ability2),
                HintInput.Ability3 => ReadLabel(_inputActions.MovementMap.Ability3),
                HintInput.Look => ReadLabel(_inputActions.MovementMap.Look),
                HintInput.Move => ReadPartsLabel(_inputActions.MovementMap.Movement, MOVE_PARTS),
                HintInput.Sides => ReadPartsLabel(_inputActions.MovementMap.Movement, SIDE_PARTS),
                HintInput.Sprint => ReadLabel(_inputActions.MovementMap.Sprint),
                _ => throw new ArgumentOutOfRangeException(nameof(input), input, "No key label for this hint input.")
            };

        private static string ReadLabel(InputAction action) {
            int bindingIndex = action.GetBindingIndex(InputBinding.MaskByGroup(KEYBOARD_GROUP));
            return bindingIndex < 0 ? string.Empty : ToLabel(action.bindings[bindingIndex].effectivePath);
        }

        // Several of the move keys as one word.
        private static string ReadPartsLabel(InputAction action, string[] parts) =>
            string.Concat(parts.Select(part => ReadPartLabel(action, part)));

        private static string ReadPartLabel(InputAction action, string part) {
            int bindingIndex = action.bindings.IndexOf(binding => binding.isPartOfComposite && binding.name == part);
            return bindingIndex < 0 ? string.Empty : ToLabel(action.bindings[bindingIndex].effectivePath);
        }

        private static string ToLabel(string path) =>
            path switch {
                LEFT_MOUSE_PATH => "LMB",
                RIGHT_MOUSE_PATH => "RMB",
                MIDDLE_MOUSE_PATH => "MMB",
                MOUSE_MOVE_PATH => "MOUSE",
                LEFT_SHIFT_PATH => "SHIFT",
                _ => path.Substring(path.LastIndexOf('/') + 1).ToUpperInvariant()
            };
    }
}
