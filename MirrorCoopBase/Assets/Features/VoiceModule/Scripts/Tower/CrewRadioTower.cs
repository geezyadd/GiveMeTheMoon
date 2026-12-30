using Features.UpgradeModule;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Tower {
    // The crew's radio tower by the shop: one lamp lights for each level of the radio the crew has bought, and the top
    // one blinks once any is, so the tower shows how far the crew hears each other.
    public sealed class CrewRadioTower : MonoBehaviour {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [Tooltip("The lamps from the bottom up; the first level bought lights the first.")]
        [SerializeField] private Renderer[] _lamps = System.Array.Empty<Renderer>();
        [Tooltip("The light at the top: it blinks while any level is bought.")]
        [SerializeField] private Renderer _beacon;
        [SerializeField] private Color _litColor = new(0.55f, 1f, 0.9f, 1f);
        [SerializeField] private Color _darkColor = new(0.12f, 0.14f, 0.18f, 1f);
        [SerializeField, Min(0f)] private float _litGlow = 3f;
        [SerializeField, Min(0.1f)] private float _blinkPerSecond = 1.2f;

        private OwnUpgradesModel _upgrades;
        private VoiceConfiguration _configuration;
        private MaterialPropertyBlock _block;
        private int _shownLevel = -1;

        [Inject]
        private void InjectDependencies(OwnUpgradesModel upgrades, VoiceConfiguration configuration) {
            _upgrades = upgrades;
            _configuration = configuration;
        }

        private void Update() {
            if (_upgrades == null || _configuration.RadioUpgrade == null)
                return;

            int level = _upgrades.Levels.LevelOf(_configuration.RadioUpgrade);
            if (level != _shownLevel) {
                _shownLevel = level;
                for (int i = 0; i < _lamps.Length; i++)
                    Paint(_lamps[i], i < level ? 1f : 0f);
            }

            if (_beacon != null)
                Paint(_beacon, level > 0 ? 0.5f + 0.5f * Mathf.Sin(Time.time * _blinkPerSecond * Mathf.PI * 2f) : 0f);
        }

        private void Paint(Renderer lamp, float light) {
            if (lamp == null)
                return;

            _block ??= new MaterialPropertyBlock();
            lamp.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, Color.Lerp(_darkColor, _litColor, light));
            _block.SetColor(EmissionColorId, _litColor * (_litGlow * light));
            lamp.SetPropertyBlock(_block);
        }
    }
}
