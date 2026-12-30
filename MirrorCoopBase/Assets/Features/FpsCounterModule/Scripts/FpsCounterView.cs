using TMPro;
using UnityEngine;

namespace Features.FpsCounterModule {
    // The frames per second and the milliseconds a frame takes in the screen's top left corner, in every build: the average
    // since the text last changed.
    [DisallowMultipleComponent]
    public sealed class FpsCounterView : MonoBehaviour {
        private const string FORMAT = "{0} FPS  {1:1} ms";

        [SerializeField] private TMP_Text _text;
        [Tooltip("Seconds between two changes of the text.")]
        [SerializeField, Min(0.05f)] private float _refreshSeconds = 0.5f;

        private int _frames;
        private float _seconds;

        private void Update() {
            _frames++;
            _seconds += Time.unscaledDeltaTime;
            if (_seconds < _refreshSeconds)
                return;

            _text.SetText(FORMAT, Mathf.RoundToInt(_frames / _seconds), _seconds / _frames * 1000f);
            _frames = 0;
            _seconds = 0f;
        }
    }
}
