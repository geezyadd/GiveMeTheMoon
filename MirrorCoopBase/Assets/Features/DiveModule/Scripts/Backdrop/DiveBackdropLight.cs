using UnityEngine;
using Zenject;

namespace Features.DiveModule.Backdrop {
    // Shows the light far behind the rocks while its model has it on.
    public sealed class DiveBackdropLight : MonoBehaviour {
        [SerializeField] private Renderer _light;

        private DiveBackdropLightModel _model;

        [Inject]
        private void InjectDependencies(DiveBackdropLightModel model) {
            _model = model;
            _model.Changed += Show;
            Show();
        }

        private void OnDestroy() {
            if (_model != null)
                _model.Changed -= Show;
        }

        private void Show() =>
            _light.enabled = _model.IsOn;
    }
}
