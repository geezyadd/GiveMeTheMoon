using System.Collections.Generic;
using Features.DiveModule;
using UnityEngine;

namespace Features.AbilityModule {
    // Shows the local player where the ability being aimed will go off: a line to the place, a mark on it, and whatever
    // it will take lit up. Nothing else in its reach is lit: the ground is not taken.
    public sealed class AbilityAimPreview : MonoBehaviour {
        // The mark is of the same size on the screen however far it is (AbilityAimMark.shader); its mesh only has to hold it.
        private const float MARK_MESH_PER_METER = 0.06f;
        private const float MARK_MESH_EXTRA_METERS = 8f;

        private static readonly int _colorId = Shader.PropertyToID("_Color");
        private static readonly int _shownId = Shader.PropertyToID("_Shown");

        [SerializeField] private Renderer _mark;
        [SerializeField] private LineRenderer _line;
        [Tooltip("Drawn over every rock the ability will take.")]
        [SerializeField] private Material _rockGlow;
        [Tooltip("A press shorter than this throws at once and shows nothing, seconds.")]
        [SerializeField, Min(0f)] private float _delaySeconds = 0.12f;
        [Tooltip("The light comes up over this long, seconds.")]
        [SerializeField, Min(0.01f)] private float _growSeconds = 0.18f;
        [Tooltip("The line begins this far from the body, metres.")]
        [SerializeField, Min(0f)] private float _lineStartMeters = 1.2f;
        [Tooltip("How often the rocks in reach are looked for, seconds.")]
        [SerializeField, Min(0f)] private float _lookSeconds = 0.08f;

        private readonly AbilityAimRocks _finder = new();
        private readonly AbilityAimGlow _glow = new();
        private readonly List<DiveAsteroidHealth> _rocks = new();
        private MaterialPropertyBlock _properties;
        private float _shownSeconds;
        private float _nextLook;

        public void Show(in AbilityAim aim, in AbilityReach reach, Color color) {
            if (gameObject.activeSelf == false) {
                _shownSeconds = 0f;
                _nextLook = 0f;
                gameObject.SetActive(true);
            }

            _shownSeconds += Time.deltaTime;
            float shown = Mathf.Clamp01((_shownSeconds - _delaySeconds) / _growSeconds);
            shown = 1f - (1f - shown) * (1f - shown);
            _mark.enabled = shown > 0f;
            _line.enabled = shown > 0f && aim.Distance > _lineStartMeters;
            if (shown <= 0f)
                return;

            transform.position = aim.Point;
            _mark.transform.localScale = Vector3.one * ((aim.Distance + MARK_MESH_EXTRA_METERS) * MARK_MESH_PER_METER);
            _line.SetPosition(0, aim.Origin + aim.Direction * Mathf.Min(_lineStartMeters, aim.Distance));
            _line.SetPosition(1, aim.Point);

            _properties ??= new MaterialPropertyBlock();
            _properties.SetColor(_colorId, color);
            _properties.SetFloat(_shownId, shown);
            _mark.SetPropertyBlock(_properties);
            _line.SetPropertyBlock(_properties);
            LightRocks(aim.Point, reach);
        }

        public void Hide() =>
            gameObject.SetActive(false);

        private void LightRocks(Vector3 center, in AbilityReach reach) {
            if (Time.time >= _nextLook) {
                _nextLook = Time.time + _lookSeconds;
                _finder.Collect(center, reach, _rocks);
                _glow.SetRocks(_rocks);
            }

            _glow.Draw(_rockGlow, _properties);
        }
    }
}
