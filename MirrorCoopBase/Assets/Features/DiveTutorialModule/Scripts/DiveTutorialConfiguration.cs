using System;
using System.Collections.Generic;
using Features.HintModule.Contracts;
using UnityEngine;

namespace Features.DiveTutorialModule {
    [CreateAssetMenu(
        fileName = nameof(DiveTutorialConfiguration) + "_Default",
        menuName = "Configurations/DiveTutorialModule/" + nameof(DiveTutorialConfiguration))]
    public sealed class DiveTutorialConfiguration : ScriptableObject {
        [SerializeField] private DiveTutorialStepDefinition[] _steps = { };
        [Tooltip("Rocks narrower than this are not shown to the player, metres.")]
        [SerializeField, Min(0f)] private float _minRockSize = 6f;
        [Tooltip("The nearest rock is looked for this often, seconds.")]
        [SerializeField, Min(0.05f)] private float _rockSearchSeconds = 0.5f;
        [Tooltip("Another rock takes the marker only when it is at most this share of the marked one's distance away.")]
        [SerializeField, Range(0f, 1f)] private float _rockSwitchShare = 0.8f;
        [Tooltip("This near a rock's surface the player is told to stand on it, metres.")]
        [SerializeField, Min(0f)] private float _nearRockDistance = 6f;
        [Tooltip("A rope hooked this long without flying to the rock: the player only clicked and is told to hold, seconds.")]
        [SerializeField, Min(0f)] private float _clickOnlySeconds = 0.7f;
        [Tooltip("The crosshair may slip off a rock for this long before the player is told to aim again, seconds.")]
        [SerializeField, Min(0f)] private float _aimLostSeconds = 0.3f;
        [Tooltip("The walk over a rock is learned after this long, seconds.")]
        [SerializeField, Min(0f)] private float _walkSeconds = 1.5f;
        [Tooltip("How far from the screen's edge the marker of a rock out of view stops, a share of the screen's height.")]
        [SerializeField, Range(0f, 0.4f)] private float _markerEdgeMarginShare = 0.1f;
        [Tooltip("A marker that is no longer needed fades for this long, seconds.")]
        [SerializeField, Min(0f)] private float _markerFadeSeconds = 0.4f;
        [Header("Gathering on the platform")]
        [Tooltip("The crew is called to the platform once the first player is this near it, metres.")]
        [SerializeField, Min(0f)] private float _gatheringStartDistance = 300f;
        [Tooltip("On the cartridge's island: the crew is counted on the HUD once the first player is this near it, metres.")]
        [SerializeField, Min(0f)] private float _islandGatheringStartDistance = 60f;
        [Tooltip("Everyone must be on the platform together for this long, seconds.")]
        [SerializeField, Min(0f)] private float _gatheringTogetherSeconds = 1f;
        [Tooltip("How long the full count stays on the HUD, seconds.")]
        [SerializeField, Min(0f)] private float _gatheredShownSeconds = 2f;
        [Tooltip("The lines next to the marker on the platform.")]
        [SerializeField] private HintType[] _gatheringHints = { };
        [Header("Place of death")]
        [Tooltip("The mark on the place the player died at goes once they are this near it, metres.")]
        [SerializeField, Min(0f)] private float _deathMarkArrivedDistance = 12f;
        [Tooltip("The place is marked only while crystals hang this near it, metres.")]
        [SerializeField, Min(0f)] private float _deathMarkDropDistance = 8f;
        [Tooltip("The mark goes after the player has not flown toward the place for this long, seconds.")]
        [SerializeField, Min(0f)] private float _deathMarkIdleSeconds = 60f;
        [Tooltip("Flying within this many degrees of the way to the place counts as flying there.")]
        [SerializeField, Range(0f, 180f)] private float _deathMarkHeadingDegrees = 40f;

        public float MinRockSize => _minRockSize;
        public float RockSearchSeconds => _rockSearchSeconds;
        public float RockSwitchShare => _rockSwitchShare;
        public float NearRockDistance => _nearRockDistance;
        public float ClickOnlySeconds => _clickOnlySeconds;
        public float AimLostSeconds => _aimLostSeconds;
        public float WalkSeconds => _walkSeconds;
        public float MarkerEdgeMarginShare => _markerEdgeMarginShare;
        public float MarkerFadeSeconds => _markerFadeSeconds;
        public float GatheringStartDistance => _gatheringStartDistance;
        public float IslandGatheringStartDistance => _islandGatheringStartDistance;
        public float GatheringTogetherSeconds => _gatheringTogetherSeconds;
        public float GatheredShownSeconds => _gatheredShownSeconds;
        public IReadOnlyList<HintType> GatheringHints => _gatheringHints;
        public float DeathMarkArrivedDistance => _deathMarkArrivedDistance;
        public float DeathMarkDropDistance => _deathMarkDropDistance;
        public float DeathMarkIdleSeconds => _deathMarkIdleSeconds;
        public float DeathMarkHeadingDegrees => _deathMarkHeadingDegrees;
        public IReadOnlyList<DiveTutorialStepDefinition> Steps => _steps;

        public DiveTutorialStepDefinition Get(DiveTutorialStep step) =>
            Array.Find(_steps, definition => definition.Step == step)
            ?? throw new ArgumentException($"The dive tutorial has no definition of the step {step}.");
    }
}
