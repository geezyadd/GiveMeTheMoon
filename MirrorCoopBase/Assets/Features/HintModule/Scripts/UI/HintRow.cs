using TMPro;
using UnityEngine;

namespace Features.HintModule.UI {
    // One hint: the text and the key next to it.
    public sealed class HintRow : MonoBehaviour {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private GameObject _keyBadge;
        [SerializeField] private TMP_Text _keyLabel;

        public void Show(HintLine line) {
            _text.text = line.Text;
            _keyLabel.text = line.Key;
            _keyBadge.SetActive(line.Key.Length > 0);
        }
    }
}
