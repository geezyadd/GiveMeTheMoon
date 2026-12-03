using Features.ConstellationModule.Scripts.Core;
using UnityEngine;

namespace Features.PoiFakeCardsModule {
    // One plate's chart: the constellation's lines and stars (the HUD chart's textures) on two quads over the dark
    // plate, turned about its normal. Owns the textures and materials it is given and destroys them when cleared.
    public sealed class PoiFakeCardsChart : MonoBehaviour {
        [Tooltip("Turns the two quads about the plate's normal (its local forward).")]
        [SerializeField] private Transform _turn;
        [SerializeField] private Renderer _lines;
        [SerializeField] private Renderer _stars;

        private Material _linesMaterial;
        private Material _starsMaterial;
        private ConstellationChart _chart;

        private void OnDestroy() =>
            Clear();

        public void Show(ConstellationChart chart, float turnDegrees, Material linesTemplate, Material starsTemplate) {
            Clear();
            _chart = chart;
            _linesMaterial = new Material(linesTemplate) { mainTexture = chart.Lines };
            _starsMaterial = new Material(starsTemplate) { mainTexture = chart.Stars };
            _lines.sharedMaterial = _linesMaterial;
            _stars.sharedMaterial = _starsMaterial;
            _turn.localRotation = Quaternion.Euler(0f, 0f, turnDegrees);
            _turn.gameObject.SetActive(true);
        }

        public void Clear() {
            _turn.gameObject.SetActive(false);
            DestroyOwned(_linesMaterial);
            DestroyOwned(_starsMaterial);
            DestroyOwned(_chart.Lines);
            DestroyOwned(_chart.Stars);
            _linesMaterial = null;
            _starsMaterial = null;
            _chart = default;
        }

        private static void DestroyOwned(Object owned) {
            if (owned != null)
                Destroy(owned);
        }
    }
}
