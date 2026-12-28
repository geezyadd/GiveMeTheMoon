using UnityEngine;
using UnityEngine.UI;

namespace Features.MenuModule.Scripts {
    // The menu's debug panel (host and join over the local network), behind a small button. Only in the editor and in
    // development builds: players join by a Steam invite.
    public sealed class MenuDebugPanel : MonoBehaviour {
        [SerializeField] private Button _button;
        [SerializeField] private GameObject _panel;

        private void Awake() {
            _button.gameObject.SetActive(Debug.isDebugBuild);
            _panel.SetActive(false);
            _button.onClick.AddListener(Toggle);
        }

        private void OnDestroy() =>
            _button.onClick.RemoveListener(Toggle);

        private void Toggle() =>
            _panel.SetActive(_panel.activeSelf == false);
    }
}
