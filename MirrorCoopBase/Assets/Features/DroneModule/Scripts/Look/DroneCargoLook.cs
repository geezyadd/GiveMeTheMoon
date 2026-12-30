using UnityEngine;

namespace Features.DroneModule.Look {
    // The collector's body for how full it is: one of three models is shown.
    public sealed class DroneCargoLook : MonoBehaviour {
        [Tooltip("The models by DroneCargoLevel: empty, half, full.")]
        [SerializeField] private GameObject[] _bodies;

        public void Show(DroneCargoLevel level) {
            for (int i = 0; i < _bodies.Length; i++)
                if (_bodies[i].activeSelf != (i == (int)level))
                    _bodies[i].SetActive(i == (int)level);
        }
    }
}
