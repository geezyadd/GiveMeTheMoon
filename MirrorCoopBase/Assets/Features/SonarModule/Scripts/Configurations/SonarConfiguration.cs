using System;
using System.Collections.Generic;
using Features.SonarModule.Contracts;
using UnityEngine;

namespace Features.SonarModule.Scripts.Configurations {
    // Every number of the navigator's sonar: the ping game, the marks, the console and the contact sources.
    [CreateAssetMenu(fileName = nameof(SonarConfiguration) + "_Default", menuName = "Configurations/Sonar/" + nameof(SonarConfiguration))]
    public sealed class SonarConfiguration : ScriptableObject {
        [Header("Scope")]
        [Tooltip("The range when the ship's SonarRange stat is lower, in metres.")]
        [SerializeField] private float _minRangeMeters = 1000f;
        [SerializeField] private int _rangeRingCount = 4;

        [Header("Ping")]
        [SerializeField] private float _pingCooldownSeconds = 2.5f;
        [Tooltip("How long the wave takes from the ship to the edge of the scope.")]
        [SerializeField] private float _pingWaveSeconds = 1.2f;
        [Tooltip("How long a contact the wave lit stays on the scope while it fades.")]
        [SerializeField] private float _echoFadeSeconds = 4f;

        [Header("Radar tiers")]
        [Tooltip("The scope of a radar module without a profile of its own (the plain radar).")]
        [SerializeField] private SonarRadarProfile _defaultProfile = new SonarRadarProfile();
        [SerializeField] private SonarRadarProfile[] _radarProfiles = Array.Empty<SonarRadarProfile>();
        [Tooltip("A remembered echo (KeepsEchoes) never fades below this alpha.")]
        [SerializeField, Range(0f, 1f)] private float _echoMemoryAlpha = 0.3f;
        [Tooltip("The course line reaches where the ship will be in this many seconds at its speed now.")]
        [SerializeField, Min(1f)] private float _courseSeconds = 20f;

        [Header("Beeper module")]
        [Tooltip("The beeper's lamp blinks this often off course (x) and this often on course (y), per second.")]
        [SerializeField] private Vector2 _beeperBlinksPerSecond = new Vector2(0.4f, 8f);
        [Tooltip("On course: the ship's heading within x degrees of the target. Off course: beyond y degrees. In between the rate falls from fast to slow.")]
        [SerializeField] private Vector2 _beeperCourseDegrees = new Vector2(4f, 12f);

        [Header("Marks")]
        [Tooltip("Marks the crew may have at once; one more takes the oldest one's place.")]
        [SerializeField] private int _markLimit = 3;
        [Tooltip("A mark of a kind without its own reach goes out once the ship or a player is this close to the object's edge, m.")]
        [SerializeField, Min(0f)] private float _markEdgeReachMeters = 20f;
        [Tooltip("How often the server drops marks that were reached or ran out, or whose object broke.")]
        [SerializeField] private float _serverCheckSeconds = 0.25f;
        [Tooltip("How far a world marker keeps from the screen edge while it points at a contact off screen, in pixels.")]
        [SerializeField] private float _markerEdgeMarginPixels = 56f;

        [Header("Console")]
        [Tooltip("The navigator leaves the console once their body is farther than this from it, in metres.")]
        [SerializeField] private float _consoleKeepOpenMeters = 3f;

        [Header("Contacts")]
        [SerializeField] private SonarContactKind[] _kinds = Array.Empty<SonarContactKind>();
        [SerializeField] private SonarContactKind _stationKind;
        [Tooltip("The giants of the field (a footprint of many cells).")]
        [SerializeField] private SonarContactKind _largeRockKind;
        [Tooltip("A debris rock at least BigRockMinDiameterMeters across, one contact each.")]
        [SerializeField] private SonarContactKind _bigRockKind;
        [Tooltip("A patch of smaller debris rocks.")]
        [SerializeField] private SonarContactKind _debrisKind;
        [Tooltip("The balloons by their reward: a balloon is the kind of the highest tier its reward reaches.")]
        [SerializeField] private SonarTargetTier[] _targetTiers = Array.Empty<SonarTargetTier>();
        [SerializeField] private float _bigRockMinDiameterMeters = 40f;
        [Tooltip("Small rocks are counted in square cells of this size; a cell with enough of them is one debris contact.")]
        [SerializeField] private float _debrisCellMeters = 120f;
        [SerializeField] private int _debrisMinRocks = 6;
        [Tooltip("A debris cell reaches this far above and below the world's zero height when the server looks it up again.")]
        [SerializeField] private float _debrisCellHalfHeightMeters = 2000f;

        public float MinRangeMeters => _minRangeMeters;
        public int RangeRingCount => _rangeRingCount;
        public float PingCooldownSeconds => _pingCooldownSeconds;
        public float PingWaveSeconds => _pingWaveSeconds;
        public float EchoFadeSeconds => _echoFadeSeconds;
        public SonarRadarProfile DefaultProfile => _defaultProfile;
        public IReadOnlyList<SonarRadarProfile> RadarProfiles => _radarProfiles;
        public float EchoMemoryAlpha => _echoMemoryAlpha;
        public float CourseSeconds => _courseSeconds;
        public Vector2 BeeperBlinksPerSecond => _beeperBlinksPerSecond;
        public Vector2 BeeperCourseDegrees => _beeperCourseDegrees;
        public int MarkLimit => _markLimit;
        public float MarkEdgeReachMeters => _markEdgeReachMeters;
        public float ServerCheckSeconds => _serverCheckSeconds;
        public float MarkerEdgeMarginPixels => _markerEdgeMarginPixels;
        public float ConsoleKeepOpenMeters => _consoleKeepOpenMeters;
        public IReadOnlyList<SonarContactKind> Kinds => _kinds;
        public SonarContactKind StationKind => _stationKind;
        public SonarContactKind LargeRockKind => _largeRockKind;
        public SonarContactKind BigRockKind => _bigRockKind;
        public SonarContactKind DebrisKind => _debrisKind;
        public IReadOnlyList<SonarTargetTier> TargetTiers => _targetTiers;
        public float BigRockMinDiameterMeters => _bigRockMinDiameterMeters;
        public float DebrisCellMeters => _debrisCellMeters;
        public int DebrisMinRocks => _debrisMinRocks;
        public float DebrisCellHalfHeightMeters => _debrisCellHalfHeightMeters;
    }
}
