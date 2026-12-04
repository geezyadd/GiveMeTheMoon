using System;
using System.Collections.Generic;
using Features.DirectorModule.Data;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // The director's tension, pacing and budget and every threat card. A new card is a new entry here plus a handler
    // registered by its module; the director's code does not change.
    [CreateAssetMenu(fileName = nameof(DirectorConfiguration) + "_Default", menuName = "Configurations/Director/" + nameof(DirectorConfiguration))]
    public sealed class DirectorConfiguration : ScriptableObject {
        [SerializeField] private bool _isEnabled = true;
        [Tooltip("Multiplies every budget: the one knob for the whole difficulty (the debug window can change it in play).")]
        [SerializeField, Min(0f)] private float _difficultyMultiplier = 1f;
        [Tooltip("Seconds between two sensor samples.")]
        [SerializeField, Min(0.1f)] private float _sampleIntervalSeconds = 1f;

        [Header("Tension (0..1)")]
        [Tooltip("The build-up turns into the peak when the tension reaches this.")]
        [SerializeField, Range(0f, 1f)] private float _peakTension = 0.7f;
        [Tooltip("The relief ends (after its min seconds) when the tension falls to this.")]
        [SerializeField, Range(0f, 1f)] private float _reliefEndTension = 0.25f;
        [Tooltip("A started card raises the tension by its own tension times this.")]
        [SerializeField, Min(0f)] private float _tensionOnCardStart = 0.5f;
        [Tooltip("Damage to the hull raises the tension by the lost share of the max hull times this (2: losing 10 % of the hull = +0.2).")]
        [SerializeField, Min(0f)] private float _tensionPerHullShare = 2f;
        [Tooltip("The tension starts falling this many seconds after it last rose.")]
        [SerializeField, Min(0f)] private float _decayDelaySeconds = 3f;
        [Tooltip("How much the tension falls per second once it falls.")]
        [SerializeField, Min(0f)] private float _decayPerSecond = 0.03f;

        [Header("Phases, in this order, round and round while the ship cruises")]
        [SerializeField] private DirectorPhaseSettings _calm = new();
        [SerializeField] private DirectorPhaseSettings _buildUp = new();
        [SerializeField] private DirectorPhaseSettings _peak = new();
        [SerializeField] private DirectorPhaseSettings _relief = new();

        [Tooltip("Calm and relief last this many times longer by the living crew: a lone player steers, shoots and patches alone and needs longer rests.")]
        [SerializeField] private AnimationCurve _restSecondsByLivingPlayers = AnimationCurve.Constant(1f, 4f, 1f);

        [Header("Budget = base by loop x every modifier x difficulty, in card tension")]
        [Tooltip("The full budget by the loop (station) index, in card tension (a card of 0.3 costs 0.3).")]
        [SerializeField] private AnimationCurve _baseBudgetByLoop = AnimationCurve.Linear(0f, 1f, 6f, 3f);
        [SerializeField] private BudgetModifier[] _modifiers = Array.Empty<BudgetModifier>();

        [Header("Pressure holds: any of them active = relief, no new threats")]
        [SerializeField] private DirectorHold[] _holds = Array.Empty<DirectorHold>();

        [Header("Positive cards: only in the relief, at most one per relief")]
        [Tooltip("The chance, rolled once when a relief begins, that this relief brings a positive card.")]
        [SerializeField, Range(0f, 1f)] private float _positiveCardChancePerRelief = 0.5f;

        [Header("Threat cards")]
        [SerializeField] private ThreatDefinition[] _threats = Array.Empty<ThreatDefinition>();

        public bool IsEnabled => _isEnabled;
        public float DifficultyMultiplier => _difficultyMultiplier;
        public float SampleIntervalSeconds => _sampleIntervalSeconds;
        public float PeakTension => _peakTension;
        public float ReliefEndTension => _reliefEndTension;
        public float TensionOnCardStart => _tensionOnCardStart;
        public float TensionPerHullShare => _tensionPerHullShare;
        public float DecayDelaySeconds => _decayDelaySeconds;
        public float DecayPerSecond => _decayPerSecond;
        public AnimationCurve BaseBudgetByLoop => _baseBudgetByLoop;
        public AnimationCurve RestSecondsByLivingPlayers => _restSecondsByLivingPlayers;
        public IReadOnlyList<BudgetModifier> Modifiers => _modifiers;
        public float PositiveCardChancePerRelief => _positiveCardChancePerRelief;
        public IReadOnlyList<ThreatDefinition> Threats => _threats;
        public IReadOnlyList<DirectorHold> Holds => _holds;

        public DirectorPhaseSettings GetPhase(TensionPhase phase) =>
            phase switch {
                TensionPhase.Calm => _calm,
                TensionPhase.BuildUp => _buildUp,
                TensionPhase.Peak => _peak,
                TensionPhase.Relief => _relief,
                _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, null)
            };
    }
}
