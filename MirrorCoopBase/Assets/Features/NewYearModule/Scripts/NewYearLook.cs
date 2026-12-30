using System;
using UnityEngine;
using Zenject;

namespace Features.NewYearModule {
    // What is there only for the New Year (the tree, the hat) and what it takes the place of (the cap). Whole objects go
    // on and off: the renderers' own switches belong to whoever hides the body.
    public sealed class NewYearLook : MonoBehaviour {
        [SerializeField] private GameObject[] _festive = Array.Empty<GameObject>();
        [SerializeField] private GameObject[] _usual = Array.Empty<GameObject>();

        private NewYearModel _model;

        [Inject]
        private void InjectDependencies(NewYearModel model) =>
            _model = model;

        private void Start() {
            _model.Changed += Show;
            Show();
        }

        private void OnDestroy() {
            if (_model != null)
                _model.Changed -= Show;
        }

        private void Show() {
            foreach (GameObject festive in _festive)
                festive.SetActive(_model.IsOn);
            foreach (GameObject usual in _usual)
                usual.SetActive(_model.IsOn == false);
        }
    }
}
