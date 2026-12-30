using System.Collections.Generic;
using UnityEngine;

namespace Features.PlaneModule {
    // Dissolves the parts under a root, in or out. They wear the dissolving materials only meanwhile.
    public sealed class PlaneDissolve {
        private static readonly int DISSOLVE = Shader.PropertyToID("_Dissolve");

        private readonly struct Part {
            public readonly Renderer Renderer;
            public readonly Material[] Usual;

            public Part(Renderer renderer, Material[] usual) {
                Renderer = renderer;
                Usual = usual;
            }
        }

        private readonly List<Part> _parts = new();
        private readonly MaterialPropertyBlock _block = new();
        private readonly bool _isAppearing;
        private readonly float _seconds;
        private float _passed;

        public bool IsOver => _passed >= _seconds;

        public PlaneDissolve(Transform root, PlaneDissolveSettings settings, bool isAppearing, float passed = 0f) {
            _isAppearing = isAppearing;
            _seconds = isAppearing ? settings.AppearSeconds : settings.VanishSeconds;
            _passed = passed;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                Wear(renderer, settings);

            Show();
        }

        public void Step(float deltaTime) {
            _passed += deltaTime;
            Show();
            if (IsOver && _isAppearing)
                WearUsual();
        }

        private void Wear(Renderer renderer, PlaneDissolveSettings settings) {
            Material[] usual = renderer.sharedMaterials;
            Material[] dissolving = new Material[usual.Length];
            for (int i = 0; i < usual.Length; i++) {
                dissolving[i] = settings.DissolvingOf(usual[i]);
                if (dissolving[i] == null)
                    return;
            }

            renderer.sharedMaterials = dissolving;
            _parts.Add(new Part(renderer, usual));
        }

        private void Show() {
            float share = Mathf.Clamp01(_passed / _seconds);
            _block.SetFloat(DISSOLVE, _isAppearing ? 1f - share : share);
            foreach (Part part in _parts)
                part.Renderer.SetPropertyBlock(_block);
        }

        // Also for a root that is used again after it has vanished.
        public void WearUsual() {
            foreach (Part part in _parts) {
                part.Renderer.sharedMaterials = part.Usual;
                part.Renderer.SetPropertyBlock(null);
            }

            _parts.Clear();
        }
    }
}
