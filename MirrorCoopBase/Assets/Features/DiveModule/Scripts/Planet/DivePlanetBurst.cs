using System;
using Features.VfxModule;
using UnityEngine;

namespace Features.DiveModule.Planet {
    // One kind of explosion in the blast that takes the whole planet: how many of it, how big, how deep and when.
    [Serializable]
    public sealed class DivePlanetBurst {
        [SerializeField] private VfxDefinition _effect;
        [SerializeField, Min(0)] private int _count = 1;
        [Tooltip("The effect's size; 1 is its prefab's own.")]
        [SerializeField, Min(0.01f)] private float _scale = 10f;
        [Tooltip("How deep they go off, as a share of the planet's radius, from and to: 0 the centre, 1 the surface.")]
        [SerializeField] private Vector2 _depth = new(0f, 1f);
        [Tooltip("How far from the line to the viewer they may be, degrees: 90 the seen side, 180 all round.")]
        [SerializeField, Range(0f, 180f)] private float _maxDegrees = 180f;
        [Tooltip("When each goes off after the planet's blast, seconds, from and to.")]
        [SerializeField] private Vector2 _delay;

        public VfxDefinition Effect => _effect;
        public int Count => _count;
        public float Scale => _scale;
        public Vector2 Depth => _depth;
        public float MaxDegrees => _maxDegrees;
        public Vector2 Delay => _delay;
    }
}
