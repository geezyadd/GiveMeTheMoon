using System;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // One card, a threat or a positive one: its numbers are data, its code is the handler a module registered under the same id.
    [Serializable]
    public sealed class ThreatDefinition {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [Tooltip("How heavy the card is, 0..1: what it costs from the phase's budget, how far it raises the tension when it starts, and it never comes above the phase's or the contract's limit.")]
        [SerializeField, Range(0f, 1f)] private float _tension = 0.2f;
        [Tooltip("The handler's own amount: enemies in a wave, and so on.")]
        [SerializeField, Min(0)] private int _amount = 1;
        [SerializeField, Min(0f)] private float _weight = 1f;
        [Tooltip("Curves over signals that scale the weight (e.g. more often while a parcel is on board).")]
        [SerializeField] private ThreatWeightModifier[] _weightModifiers = Array.Empty<ThreatWeightModifier>();
        [SerializeField, Min(0f)] private float _cooldownSeconds = 20f;
        [Tooltip("The first loop (station) the card may come at.")]
        [SerializeField, Min(0)] private int _minLoop;
        [SerializeField] private DirectorCondition[] _conditions = Array.Empty<DirectorCondition>();
        [Tooltip("A reward for the crew (a trader...), not a threat: it comes only in the relief, by its own chance per relief, and uses no budget and adds no tension.")]
        [SerializeField] private bool _isPositive;

        public string Id => _id;
        public string DisplayName => string.IsNullOrEmpty(_displayName) ? _id : _displayName;
        public float Tension => _tension;
        public int Amount => _amount;
        public float Weight => _weight;
        public ThreatWeightModifier[] WeightModifiers => _weightModifiers;
        public float CooldownSeconds => _cooldownSeconds;
        public int MinLoop => _minLoop;
        public DirectorCondition[] Conditions => _conditions;
        public bool IsPositive => _isPositive;
    }
}
