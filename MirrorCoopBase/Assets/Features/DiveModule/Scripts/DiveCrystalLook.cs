using UnityEngine;

namespace Features.DiveModule {
    // Shows the beat of a flying crystal (DiveCrystalBeat): its bounce in its scale and its pulse in its glow. The prefab's
    // own renderer only says what a crystal looks like: DiveCrystalDrawer draws them all together.
    public sealed class DiveCrystalLook : MonoBehaviour {
        [SerializeField] private Renderer _crystal;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveCrystalDrawer _drawer;
        private int _look;

        public Renderer Renderer => _crystal;

        // Look: the drawer's number of this crystal's prefab.
        public void Attach(DiveCrystalDrawer drawer, int look, DiveAsteroidFieldConfiguration configuration) {
            _drawer = drawer;
            _look = look;
            _configuration = configuration;
            _crystal.enabled = false;
        }

        // For this frame. Length: how long the crystal is now without its bounce, metres.
        public void Show(Vector3 position, Quaternion rotation, float length, float age, float progress) {
            float stretch = DiveCrystalBeat.Stretch(age, _configuration.CrystalBounceStretch,
                _configuration.CrystalBouncesPerSecond, _configuration.CrystalBounceSettleSeconds);
            float glow = DiveCrystalBeat.Glow(age, progress, _configuration.CrystalBouncesPerSecond,
                _configuration.CrystalBounceSettleSeconds);
            _drawer.Add(_look, position, rotation, DiveCrystalBeat.Scale(stretch) * length, glow);
        }
    }
}
