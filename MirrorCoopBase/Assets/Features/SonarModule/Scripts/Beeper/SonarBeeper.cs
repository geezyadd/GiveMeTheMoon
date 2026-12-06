using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.SonarModule.Contracts;
using Features.SonarModule.Scripts.Configurations;
using Features.SonarModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.SonarModule.Scripts.Beeper {
    // The beeper module, the cheapest radar: no screen, a lamp on top. It blinks fast while the ship's heading is on
    // course to its target and very slowly once the heading strays a few degrees off (SonarConfiguration's
    // BeeperCourseDegrees), so the helm can steer by it. The target is the nearest open contract point while the
    // contract has one; with no contract, or every point done, it is the next station. Every peer works it out for
    // itself from its own data, so everyone sees the same lamp. No target (at a station, no contract): dark.
    public sealed class SonarBeeper : MonoBehaviour {
        private const float LANDMARK_SEARCH_SECONDS = 0.25f;
        private const float OFF_COURSE = 180f;

        [Tooltip("Its forward is the heading the beeper checks; empty: the ship it stands on, else the beeper itself.")]
        [SerializeField] private Transform _nose;
        [SerializeField] private Renderer _lamp;
        [SerializeField] private Color _lampOnColor = new Color(0.2f, 1f, 0.4f);
        [SerializeField] private Color _lampOffColor = new Color(0.05f, 0.12f, 0.06f);
        [Tooltip("How long the lamp stays lit in each blink, s.")]
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.08f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private readonly List<SonarContact> _contacts = new();
        private ISonarContactService _sonarContactService;
        private SonarConfiguration _sonarConfiguration;
        private MaterialPropertyBlock _block;
        private bool _hasLandmark;
        private Vector3 _landmark;
        private float _searchLeft;
        private float _blinkPhase;
        private bool _isLampLit = true;

        [Inject]
        private void InjectDependencies(ISonarContactService sonarContactService, SonarConfiguration sonarConfiguration) {
            _sonarContactService = sonarContactService;
            _sonarConfiguration = sonarConfiguration;
        }

        private void Awake() {
            _block = new MaterialPropertyBlock();
            if (_nose == null) {
                ShipBase ship = GetComponentInParent<ShipBase>();
                _nose = ship != null ? ship.transform : transform;
            }

            SetLamp(false);
        }

        private void Update() {
            if (_sonarContactService == null)
                return;

            _searchLeft -= Time.deltaTime;
            if (_searchLeft <= 0f) {
                _searchLeft = LANDMARK_SEARCH_SECONDS;
                _hasLandmark = TryFindTarget(out _landmark);
            }

            if (_hasLandmark == false) {
                SetLamp(false);
                return;
            }

            float blinksPerSecond = GetBlinksPerSecond();
            _blinkPhase = (_blinkPhase + Time.deltaTime * blinksPerSecond) % 1f;
            SetLamp(_blinkPhase * (1f / blinksPerSecond) < _flashSeconds);
        }

        // Fast within the on-course angle, slow beyond the off-course angle: a few degrees off and it nearly stops.
        private float GetBlinksPerSecond() {
            Vector3 forward = Vector3.ProjectOnPlane(_nose.forward, Vector3.up);
            Vector3 toLandmark = Vector3.ProjectOnPlane(_landmark - _nose.position, Vector3.up);
            float angle = forward.sqrMagnitude > 0f && toLandmark.sqrMagnitude > 0f ? Vector3.Angle(forward, toLandmark) : OFF_COURSE;
            Vector2 degrees = _sonarConfiguration.BeeperCourseDegrees;
            float onCourse = Mathf.InverseLerp(degrees.y, degrees.x, angle);
            Vector2 rates = _sonarConfiguration.BeeperBlinksPerSecond;
            return Mathf.Lerp(rates.x, rates.y, onCourse);
        }

        // Landmarks are shown beyond any range, so their sources give them whatever the radius: a zero radius keeps the
        // rock and balloon queries empty. An open contract point (a landmark that is not the station) comes first.
        private bool TryFindTarget(out Vector3 target) {
            Vector3 position = transform.position;
            _sonarContactService.CollectContacts(position, 0f, _contacts);
            return TryFindNearest(position, false, out target) || TryFindNearest(position, true, out target);
        }

        private bool TryFindNearest(Vector3 position, bool isStation, out Vector3 landmark) {
            SonarContactKind stationKind = _sonarConfiguration.StationKind;
            landmark = default;
            float nearest = float.MaxValue;
            bool isFound = false;
            foreach (SonarContact contact in _contacts) {
                if (contact.Kind == null || contact.Kind.IsLandmark == false || (contact.Kind == stationKind) != isStation)
                    continue;

                Vector3 offset = contact.Position - position;
                offset.y = 0f;
                float distance = offset.sqrMagnitude;
                if (distance >= nearest)
                    continue;

                nearest = distance;
                landmark = contact.Position;
                isFound = true;
            }

            return isFound;
        }

        private void SetLamp(bool isLit) {
            if (_lamp == null || isLit == _isLampLit)
                return;

            _isLampLit = isLit;
            Color color = isLit ? _lampOnColor : _lampOffColor;
            _lamp.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, color);
            _block.SetColor(EmissionColorId, isLit ? color * 3f : Color.black);
            _lamp.SetPropertyBlock(_block);
        }
    }
}
