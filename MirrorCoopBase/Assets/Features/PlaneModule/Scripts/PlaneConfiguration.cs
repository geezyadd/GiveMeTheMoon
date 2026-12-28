using System;
using System.Collections.Generic;
using Features.PlaneModule.Yellow;
using UnityEngine;

namespace Features.PlaneModule {
    // The planes a player calls with a key: which there are, how they are seen by their pilot and how often their pose is sent.
    [CreateAssetMenu(menuName = "Configurations/Plane/PlaneConfiguration", fileName = "PlaneConfiguration_Default")]
    public sealed class PlaneConfiguration : ScriptableObject {
        [Tooltip("From the worst to the best: the best one the player has bought comes for them.")]
        [SerializeField] private PlaneModel[] _models = Array.Empty<PlaneModel>();
        [SerializeField] private PlanePilotFigure _pilotPrefab;
        [SerializeField] private PlaneSkillSettings _skill = new();
        [SerializeField] private PlaneRocketSettings _rockets = new();
        [SerializeField] private PlaneDamageSettings _damage = new();
        [SerializeField] private PlaneBurstSettings _burst = new();
        [SerializeField] private PlaneDissolveSettings _dissolve = new();
        [Header("Aim")]
        [Tooltip("What the crosshair stops at.")]
        [SerializeField] private LayerMask _aimLayers = 833;
        [Tooltip("The crosshair looks this far, metres; past it the shots go at that point.")]
        [SerializeField, Min(1f)] private float _aimRange = 400f;
        [Tooltip("The crosshair's look starts this far ahead of the plane, metres: past its nose.")]
        [SerializeField, Min(0f)] private float _aimStartAhead = 12f;
        [Header("Getting in and out")]
        [SerializeField] private PlaneBoardingSettings _boarding = new();
        [Tooltip("The share of the plane's speed the player keeps on leaving it.")]
        [SerializeField, Range(0f, 1f)] private float _exitSpeedShare = 0.4f;
        [Header("Pilot's view")]
        [Tooltip("How far behind the plane the camera stands, metres.")]
        [SerializeField, Min(1f)] private float _viewDistance = 24f;
        [Tooltip("How much above the plane's middle the camera looks, metres, so that the plane does not hide where it flies.")]
        [SerializeField] private float _viewHeight = 5f;
        [SerializeField] private PlaneViewLeanSettings _viewLean = new();
        [SerializeField] private PlaneViewFollowSettings _viewFollow = new();
        [SerializeField] private PlaneNearMissSettings _nearMiss = new();
        [Header("The yellow plane nobody flies")]
        [SerializeField] private YellowPlaneSettings _yellow = new();
        [SerializeField] private YellowPlaneCallSettings _yellowCalls = new();
        [Header("Network")]
        [Tooltip("The pilot sends the plane's pose this many times a second.")]
        [SerializeField, Min(1f)] private float _posesPerSecond = 20f;
        [Tooltip("How fast another player's plane closes in on the pose it was sent, per second.")]
        [SerializeField, Min(0.1f)] private float _copyCatchUpPerSecond = 8f;
        [Tooltip("Another player's plane farther than this from its sent pose jumps there, metres.")]
        [SerializeField, Min(0f)] private float _copySnapDistance = 30f;

        public IReadOnlyList<PlaneModel> Models => _models;
        public PlanePilotFigure PilotPrefab => _pilotPrefab;
        public PlaneSkillSettings Skill => _skill;
        public PlaneRocketSettings Rockets => _rockets;
        public PlaneDamageSettings Damage => _damage;
        public PlaneBurstSettings Burst => _burst;
        public PlaneDissolveSettings Dissolve => _dissolve;
        public LayerMask AimLayers => _aimLayers;
        public float AimRange => _aimRange;
        public float AimStartAhead => _aimStartAhead;
        public PlaneBoardingSettings Boarding => _boarding;
        public float ExitSpeedShare => _exitSpeedShare;
        public float ViewDistance => _viewDistance;
        public float ViewHeight => _viewHeight;
        public PlaneViewLeanSettings ViewLean => _viewLean;
        public PlaneViewFollowSettings ViewFollow => _viewFollow;
        public PlaneNearMissSettings NearMiss => _nearMiss;
        public YellowPlaneSettings Yellow => _yellow;
        public YellowPlaneCallSettings YellowCalls => _yellowCalls;
        public float PoseInterval => 1f / _posesPerSecond;
        public float CopyCatchUpPerSecond => _copyCatchUpPerSecond;
        public float CopySnapDistance => _copySnapDistance;
    }
}
