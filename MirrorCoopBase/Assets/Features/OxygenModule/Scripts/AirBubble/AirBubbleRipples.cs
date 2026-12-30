using System;
using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // Sends a wave over the bubble of air from where a player goes through it, stronger the faster they go, or where a
    // craft does. Only a look: every peer watches what it shows itself, nothing goes over the network.
    public sealed class AirBubbleRipples : MonoBehaviour {
        // The size of the shader's arrays.
        private const int MAX_RIPPLES = 6;

        private static readonly int RIPPLES = Shader.PropertyToID("_Ripples");
        private static readonly int STRENGTHS = Shader.PropertyToID("_RippleStrengths");

        private sealed class Crosser {
            public Vector3 Position;
            public float NextRippleTime;
        }

        [SerializeField] private Renderer _renderer;
        [Tooltip("How long a wave lives, seconds; the shader's Ripple Seconds must be the same.")]
        [SerializeField, Min(0.1f)] private float _seconds = 1.4f;
        [Tooltip("A wave's strength for a slow and for a fast player.")]
        [SerializeField] private Vector2 _strength = new(0.5f, 1.2f);
        [Tooltip("The speed the strongest wave needs, m/s.")]
        [SerializeField, Min(0.1f)] private float _fullSpeed = 14f;
        [Tooltip("One player hanging on the surface makes a wave this often at most, seconds.")]
        [SerializeField, Min(0f)] private float _pauseSeconds = 0.35f;
        [Tooltip("A longer step in one frame is a respawn, not a flight: no wave, meters.")]
        [SerializeField, Min(0.1f)] private float _longestStepMeters = 6f;
        [SerializeField] private AirBubbleCraft[] _crafts = Array.Empty<AirBubbleCraft>();

        private readonly Vector4[] _ripples = new Vector4[MAX_RIPPLES];
        private readonly float[] _strengths = new float[MAX_RIPPLES];
        private readonly Dictionary<PlayerLifeBody, Crosser> _crossers = new();
        private Vector3?[] _craftPositions;
        private IPlayerBodyRegistry _playerBodyRegistry;
        private MaterialPropertyBlock _block;
        private int _next;

        private float Radius => _renderer.bounds.extents.x;

        [Inject]
        private void InjectDependencies(IPlayerBodyRegistry playerBodyRegistry) {
            _playerBodyRegistry = playerBodyRegistry;
            _playerBodyRegistry.OnClientBodiesChanged += OnBodiesChanged;
        }

        private void Awake() {
            _block = new MaterialPropertyBlock();
            _craftPositions = new Vector3?[_crafts.Length];
            for (int i = 0; i < MAX_RIPPLES; i++)
                _ripples[i].w = _seconds;
            Show();
        }

        private void OnDestroy() {
            if (_playerBodyRegistry != null)
                _playerBodyRegistry.OnClientBodiesChanged -= OnBodiesChanged;
        }

        private void LateUpdate() {
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ClientBodies;
            for (int i = 0; i < bodies.Count; i++)
                if (bodies[i] != null)
                    Watch(bodies[i]);

            for (int i = 0; i < _crafts.Length; i++)
                WatchCraft(i);

            bool isAnyAlive = false;
            for (int i = 0; i < MAX_RIPPLES; i++) {
                if (_ripples[i].w >= _seconds)
                    continue;

                _ripples[i].w = Mathf.Min(_seconds, _ripples[i].w + Time.deltaTime);
                isAnyAlive = true;
            }

            if (isAnyAlive)
                Show();
        }

        private void Watch(PlayerLifeBody body) {
            Vector3 position = body.transform.position;
            if (_crossers.TryGetValue(body, out Crosser crosser) == false) {
                _crossers.Add(body, new Crosser { Position = position });
                return;
            }

            Vector3 before = crosser.Position;
            crosser.Position = position;
            float step = Vector3.Distance(before, position);
            if (step > _longestStepMeters || Time.time < crosser.NextRippleTime ||
                AirBubbleCrossing.TryFind(transform.position, Radius, before, position, out Vector3 direction) == false)
                return;

            crosser.NextRippleTime = Time.time + _pauseSeconds;
            float speed = step / Mathf.Max(Time.deltaTime, 0.0001f);
            StartRipple(direction, Mathf.Lerp(_strength.x, _strength.y, speed / _fullSpeed));
        }

        // Not there yet (the van before its flight): where it appears is not a way through.
        private void WatchCraft(int index) {
            AirBubbleCraft craft = _crafts[index];
            if (craft.Craft.gameObject.activeInHierarchy == false) {
                _craftPositions[index] = null;
                return;
            }

            Vector3 position = craft.Craft.position;
            Vector3? before = _craftPositions[index];
            _craftPositions[index] = position;
            if (before.HasValue == false)
                return;

            TryRippleCraft(craft, Radius + craft.Radius, before.Value, position);
            TryRippleCraft(craft, Radius - craft.Radius, before.Value, position);
        }

        private void TryRippleCraft(AirBubbleCraft craft, float radius, Vector3 from, Vector3 to) {
            if (AirBubbleCrossing.TryFind(transform.position, radius, from, to, out Vector3 direction))
                StartRipple(direction, craft.Strength);
        }

        private void StartRipple(Vector3 direction, float strength) {
            _ripples[_next] = new Vector4(direction.x, direction.y, direction.z, 0f);
            _strengths[_next] = strength;
            _next = (_next + 1) % MAX_RIPPLES;
        }

        private void Show() {
            _block.SetVectorArray(RIPPLES, _ripples);
            _block.SetFloatArray(STRENGTHS, _strengths);
            _renderer.SetPropertyBlock(_block);
        }

        private void OnBodiesChanged() =>
            _crossers.Clear();
    }
}
