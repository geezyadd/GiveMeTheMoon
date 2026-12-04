using System;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // How long a phase lasts and what it may start. Calm: its length. Build-up: the longest it waits for the tension
    // to reach the peak (then the peak comes anyway). Peak: its length. Relief: at least the min, then until the tension
    // falls, at most the max.
    [Serializable]
    public sealed class DirectorPhaseSettings {
        [SerializeField, Min(1f)] private float _minSeconds = 15f;
        [SerializeField, Min(1f)] private float _maxSeconds = 25f;
        [Tooltip("The heaviest card (its tension) this phase may start; 0 = no threats. The contract's ceiling limits it further.")]
        [SerializeField, Range(0f, 1f)] private float _maxCardTension;
        [Tooltip("The share of the run's budget this phase may spend.")]
        [SerializeField, Min(0f)] private float _budgetShare;
        [Tooltip("The phase gets at least this much budget, however small the run's budget (0 for a quiet phase).")]
        [SerializeField, Min(0f)] private float _minBudget;
        [Tooltip("Seconds between two threat starts inside the phase.")]
        [SerializeField, Min(0.5f)] private float _startIntervalSeconds = 5f;

        public float MinSeconds => _minSeconds;
        public float MaxSeconds => Mathf.Max(_minSeconds, _maxSeconds);
        public float MaxCardTension => _maxCardTension;
        public float BudgetShare => _budgetShare;
        public float MinBudget => _minBudget;
        public float StartIntervalSeconds => _startIntervalSeconds;
    }
}
