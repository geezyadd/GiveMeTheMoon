using UnityEngine;

namespace Features.DioramaModule {
    // Turns a part of the diorama evenly round its own up axis.
    public sealed class DioramaTurntable : MonoBehaviour {
        [SerializeField] private float _degreesPerSecond = 40f;

        private void Update() =>
            transform.Rotate(0f, _degreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }
}
