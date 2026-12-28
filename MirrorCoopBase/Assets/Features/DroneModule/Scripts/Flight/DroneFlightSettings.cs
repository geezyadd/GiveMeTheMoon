using System;
using UnityEngine;

namespace Features.DroneModule.Flight {
    // How the crew's drones find their way round what stands between them and their target.
    [Serializable]
    public sealed class DroneFlightSettings {
        [Tooltip("What a drone does not fly through. Triggers never stop it.")]
        [SerializeField] private LayerMask _solid = ~0;
        [Tooltip("The drone as a ball that touches nothing, its radius in metres.")]
        [SerializeField, Min(0.1f)] private float _bodyRadius = 0.65f;
        [Tooltip("The room a way round leaves on every side of its middle, metres; wider than the body.")]
        [SerializeField, Min(0.1f)] private float _wayRadius = 0.95f;
        [Tooltip("How often a drone looks whether its way is still free, seconds.")]
        [SerializeField, Min(0.02f)] private float _checkSeconds = 0.15f;
        [Tooltip("The step a way is looked for with: the least and the most, metres. The farther the target, the longer.")]
        [SerializeField] private Vector2 _searchStep = new(2f, 6f);
        [Tooltip("How many places a drone looks at in one frame while it searches.")]
        [SerializeField, Min(1)] private int _placesPerFrame = 60;
        [Tooltip("With this many places looked at there is no way.")]
        [SerializeField, Min(10)] private int _maxPlaces = 3000;
        [Tooltip("A target with no way to it is left alone this long, seconds.")]
        [SerializeField, Min(0f)] private float _unreachableSeconds = 20f;
        [Tooltip("A drone that gets nowhere this long gives its target up as one with no way to it, seconds.")]
        [SerializeField, Min(1f)] private float _stuckSeconds = 5f;

        public LayerMask Solid => _solid;
        public float BodyRadius => _bodyRadius;
        public float WayRadius => _wayRadius;
        public float CheckSeconds => _checkSeconds;
        public Vector2 SearchStep => _searchStep;
        public int PlacesPerFrame => _placesPerFrame;
        public int MaxPlaces => _maxPlaces;
        public float UnreachableSeconds => _unreachableSeconds;
        public float StuckSeconds => _stuckSeconds;
    }
}
