using System.Collections.Generic;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Configurations {
    // The ready colours the customization window offers for the hero's skin and suit, and the colours a player who
    // never picked one wears (the hero's authored look).
    [CreateAssetMenu(fileName = "CustomizationPaletteConfiguration", menuName = "Configurations/Customization/Palette")]
    public sealed class CustomizationPaletteConfiguration : ScriptableObject {
        [SerializeField] private Color[] _skinColors = new Color[0];
        [SerializeField] private Color[] _suitColors = new Color[0];
        [SerializeField] private Color _defaultSkinColor = Color.white;
        [SerializeField] private Color _defaultSuitColor = Color.white;
        [Tooltip("How close (per channel, 0..1) a colour must be to a swatch for the window to mark that swatch.")]
        [SerializeField, Min(0f)] private float _swatchMatchTolerance = 0.002f;
        [Tooltip("The shortest time between two colour updates sent to the server while a slider is dragged.")]
        [SerializeField, Min(0f)] private float _sendIntervalSeconds = 0.1f;

        public IReadOnlyList<Color> SkinColors => _skinColors;
        public IReadOnlyList<Color> SuitColors => _suitColors;
        public Color DefaultSkinColor => _defaultSkinColor;
        public Color DefaultSuitColor => _defaultSuitColor;
        public float SwatchMatchTolerance => _swatchMatchTolerance;
        public float SendIntervalSeconds => _sendIntervalSeconds;
    }
}
