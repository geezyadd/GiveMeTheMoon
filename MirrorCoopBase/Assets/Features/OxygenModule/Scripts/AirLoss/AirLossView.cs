using UnityEngine;
using UnityEngine.Rendering;

namespace Features.OxygenModule.Scripts {
    // Darkens the picture with two volumes over the scene's own.
    public sealed class AirLossView : MonoBehaviour {
        [Tooltip("A vignette only.")]
        [SerializeField] private Volume _edges;
        [Tooltip("The whole picture to black.")]
        [SerializeField] private Volume _blackout;

        public void Show(float edges, float blackout) {
            _edges.weight = edges;
            _edges.enabled = edges > 0f;
            _blackout.weight = blackout;
            _blackout.enabled = blackout > 0f;
        }
    }
}
