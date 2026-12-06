using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ContractModule.Scripts.UI.Tasks {
    // One line of the task bar: a marker, the text and a background that pulses for an urgent task.
    public sealed class CrewTaskRow : MonoBehaviour {
        [SerializeField] private Image _background;
        [SerializeField] private Image _marker;
        [SerializeField] private TextMeshProUGUI _label;

        public CrewTaskKind Kind { get; private set; }

        public void Show(CrewTask task, Color markerColor, Color textColor, Color backgroundColor) {
            Kind = task.Kind;
            _label.text = task.Text;
            _label.color = textColor;
            _marker.color = markerColor;
            _background.color = backgroundColor;
            gameObject.SetActive(true);
        }

        public void Hide() =>
            gameObject.SetActive(false);

        public void SetBackgroundAlpha(float alpha) {
            Color color = _background.color;
            color.a = alpha;
            _background.color = color;
        }
    }
}
