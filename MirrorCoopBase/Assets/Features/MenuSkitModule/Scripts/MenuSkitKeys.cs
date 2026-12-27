using UnityEngine;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
#endif

namespace Features.MenuSkitModule {
    // For judging the skits: the digit keys 1-9 in the menu play the skit of that number. Does nothing in a release build.
    // The menu has no debug window, so this is the one place with keys instead of a debug action.
    public sealed class MenuSkitKeys : MonoBehaviour {
        [SerializeField] private MenuSkitStage _stage;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const int MAX_KEYS = 9;

        private void Update() {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || IsTyping())
                return;

            for (int i = 0; i < Mathf.Min(_stage.Count, MAX_KEYS); i++)
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame || keyboard[Key.Numpad1 + i].wasPressedThisFrame)
                    _stage.Play(i);
        }

        // The address field takes digits too.
        private static bool IsTyping() {
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            return selected != null && selected.TryGetComponent(out TMP_InputField field) && field.isFocused;
        }
#endif
    }
}
