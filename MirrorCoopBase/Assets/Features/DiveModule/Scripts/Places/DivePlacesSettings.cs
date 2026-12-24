using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // The field as separate places with empty space between them (DivePlacesLayout), part of the field's configuration.
    [Serializable]
    public sealed class DivePlacesSettings {
        [Tooltip("On: the field is made of the places below. Off: the spirals of the chains.")]
        [SerializeField] private bool _isOn;
        [Tooltip("On: every run has another field. Off: the field's Seed lays the same one out.")]
        [SerializeField] private bool _isNewEveryRun = true;
        [Tooltip("The empty space from a place to its nearest neighbour nearer to the platform, edge to edge, metres: never less than x, and " +
            "not more than y where the field has room, so the next place is always in sight.")]
        [SerializeField] private Vector2 _emptySpace = new(35f, 60f);
        [Tooltip("This share of the unbreakable kinds' rocks hangs in the empty space, for the rope.")]
        [SerializeField, Range(0f, 1f)] private float _greyShare = 0.4f;
        [Tooltip("Single crystal rocks strewn over the empty space, so it is not bare.")]
        [SerializeField] private DivePlaceRocks[] _strewnRocks = Array.Empty<DivePlaceRocks>();
        [Tooltip("How far from the platform's middle the strewn rocks lie, metres.")]
        [SerializeField] private Vector2 _strewnDistance = new(40f, 430f);
        [Tooltip("Single rocks and props strewn round the platform, on top of their classes' counts: unbreakable ones stay as anchors for the rope once the small rocks there are gone.")]
        [SerializeField] private DivePlaceRocks[] _nearRocks = Array.Empty<DivePlaceRocks>();
        [Tooltip("How far from the platform's middle they lie, metres.")]
        [SerializeField] private Vector2 _nearDistance = new(26f, 120f);
        [SerializeField] private DivePlaceKind[] _kinds = Array.Empty<DivePlaceKind>();
        [Header("Islands with air")]
        [SerializeField, Min(0)] private int _islandCount = 4;
        [Tooltip("How far from the platform's middle they lie, metres.")]
        [SerializeField] private Vector2 _islandDistance = new(140f, 380f);
        [Tooltip("No rock nearer to an island's middle than this, metres: outside its bubble and its gravity.")]
        [SerializeField, Min(1f)] private float _islandRadius = 24f;

        public bool IsOn => _isOn;
        public bool IsNewEveryRun => _isNewEveryRun;
        public Vector2 EmptySpace => _emptySpace;
        public IReadOnlyList<DivePlaceRocks> StrewnRocks => _strewnRocks;
        public IReadOnlyList<DivePlaceRocks> NearRocks => _nearRocks;
        public Vector2 NearDistance => _nearDistance;
        public Vector2 StrewnDistance => _strewnDistance;
        public float GreyShare => _greyShare;
        public IReadOnlyList<DivePlaceKind> Kinds => _kinds;
        public int IslandCount => _islandCount;
        public Vector2 IslandDistance => _islandDistance;
        public float IslandRadius => _islandRadius;
    }
}
