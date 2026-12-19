using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.ExplosionModule.Darkness {
    // Thins the scene's fog while a huge explosion burns, so one far off is seen through it, and gives the fog back.
    // The fog belongs to the active scene: once another scene is active it is left alone.
    public sealed class ExplosionFogThinner {
        private Scene _scene;
        private float _sceneDensity;
        private bool _isThinning;

        // A blast during another keeps the density the scene had before the first.
        public void Begin() {
            if (_isThinning)
                return;

            _isThinning = true;
            _scene = SceneManager.GetActiveScene();
            _sceneDensity = RenderSettings.fogDensity;
        }

        // Weight 1: the fog's density is this share of the scene's; 0: the scene's own.
        public void Thin(float weight, float share) {
            if (_isThinning && SceneManager.GetActiveScene() == _scene)
                RenderSettings.fogDensity = _sceneDensity * Mathf.Lerp(1f, share, weight);
        }

        public void End() {
            Thin(0f, 1f);
            _isThinning = false;
        }
    }
}
