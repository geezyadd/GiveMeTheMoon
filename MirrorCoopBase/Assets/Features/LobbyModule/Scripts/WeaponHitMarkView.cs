using System;
using Features.WeaponModule.Contracts;
using UnityEngine;
using UnityEngine.UI;

namespace Features.LobbyModule.Scripts {
    // The crosshair's ring answers a hit: a faint white glow on plain stone; on a weak spot the ring itself turns hot, opens a
    // little and sends soft waves out. A drill hits ten times a second, so the glow eases in and out and does not flicker.
    public sealed class WeaponHitMarkView : WeaponHitMarkViewBase {
        [Serializable]
        private struct Look {
            public Color Color;
            [Tooltip("How bright the soft glow round the ring is.")]
            [Range(0f, 1f)] public float GlowAlpha;
            [Tooltip("How bright the coloured ring over the crosshair's own is; 0: it keeps its colour.")]
            [Range(0f, 1f)] public float RingAlpha;
            [Tooltip("How much the ring opens, 1: not at all.")]
            [Min(0.1f)] public float Scale;
            [Tooltip("How bright a wave is when it leaves the ring; 0: no waves.")]
            [Range(0f, 1f)] public float WaveAlpha;
        }

        [Tooltip("The crosshair's own ring: it gives way to the hot one.")]
        [SerializeField] private CanvasGroup _crosshair;
        [SerializeField] private Image _ring;
        [SerializeField] private Image _glow;
        [SerializeField] private Image _wave;
        [SerializeField] private Look _plain;
        [SerializeField] private Look _weakSpot;
        [Tooltip("How long the mark stays after a hit before it fades, seconds: longer than the pause between two of the drill's bites.")]
        [SerializeField, Min(0f)] private float _holdSeconds = 0.13f;
        [SerializeField, Min(0.01f)] private float _riseSeconds = 0.05f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.14f;
        [Tooltip("How long a wave runs, seconds; the next one starts with the first hit after it.")]
        [SerializeField, Min(0.01f)] private float _waveSeconds = 0.4f;
        [Tooltip("How far a wave runs, a share of the ring's size.")]
        [SerializeField, Min(1f)] private float _waveScale = 2f;

        private Look _look;
        private float _sinceHit = float.MaxValue;
        private float _sinceWave = float.MaxValue;
        private Color _color;
        private float _ringAlpha;
        private float _glowAlpha;
        private float _scale = 1f;

        private void Awake() =>
            Refresh();

        public override void ShowHit(WeaponHitKind kind) {
            bool wasDark = _glowAlpha <= 0.01f;
            _look = kind == WeaponHitKind.WeakSpot ? _weakSpot : _plain;
            _sinceHit = 0f;
            if (wasDark)
                _color = _look.Color;
            if (_look.WaveAlpha > 0f && _sinceWave >= _waveSeconds)
                _sinceWave = 0f;
        }

        private void Update() {
            _sinceHit += Time.deltaTime;
            _sinceWave += Time.deltaTime;

            bool isOn = _sinceHit < _holdSeconds;
            float step = 1f - Mathf.Exp(-Time.deltaTime / (isOn ? _riseSeconds : _fadeSeconds));
            _color = Color.Lerp(_color, _look.Color, step);
            _ringAlpha = Mathf.Lerp(_ringAlpha, isOn ? _look.RingAlpha : 0f, step);
            _glowAlpha = Mathf.Lerp(_glowAlpha, isOn ? _look.GlowAlpha : 0f, step);
            _scale = Mathf.Lerp(_scale, isOn ? _look.Scale : 1f, step);
            Refresh();
        }

        private void Refresh() {
            float run = Mathf.Clamp01(_sinceWave / _waveSeconds);
            float eased = 1f - (1f - run) * (1f - run);
            _crosshair.alpha = 1f - _ringAlpha;
            Show(_ring, _color, _ringAlpha, _scale);
            Show(_glow, _color, _glowAlpha, _scale);
            Show(_wave, _weakSpot.Color, _weakSpot.WaveAlpha * (1f - run), Mathf.Lerp(1f, _waveScale, eased));
        }

        private static void Show(Image image, Color color, float alpha, float scale) {
            bool isSeen = alpha > 0.004f;
            image.enabled = isSeen;
            if (isSeen == false)
                return;

            color.a = alpha;
            image.color = color;
            image.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
