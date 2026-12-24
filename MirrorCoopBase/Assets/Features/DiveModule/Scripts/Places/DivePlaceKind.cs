using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // One kind of place in the field: a group of rocks of mixed sizes in a shape, mostly round one big rock.
    [Serializable]
    public sealed class DivePlaceKind {
        [Tooltip("A name to tell the kinds apart in the inspector.")]
        [SerializeField] private string _name;
        [SerializeField] private DivePlaceShape _shape;
        [Tooltip("The size class of its one big rock; empty: none.")]
        [SerializeField] private string _bigRock;
        [Tooltip("The other rocks, mixed together.")]
        [SerializeField] private DivePlaceRocks[] _rocks = Array.Empty<DivePlaceRocks>();
        [Tooltip("From rock to rock, edge to edge, metres.")]
        [SerializeField, Min(1f)] private float _gap = 6f;
        [Tooltip("How far the rocks lie off the clean line of the shape, metres: the line itself bends that much, and every rock lies up to " +
            "that much beside it. 0: drawn with a ruler. The big rock stays.")]
        [SerializeField, Min(0f)] private float _spread = 8f;
        [Tooltip("How far from the platform's middle the place's middle lies, metres.")]
        [SerializeField] private Vector2 _distance = new(50f, 100f);
        [Tooltip("How many such places a crew of up to two gets.")]
        [SerializeField, Min(0)] private int _count = 1;
        [Tooltip("How many more for every player past two; 0.5 is one more for four players.")]
        [SerializeField, Min(0f)] private float _countPerExtraPlayer;

        public DivePlaceShape Shape => _shape;
        public string Name => _name;
        public string BigRock => _bigRock;
        public IReadOnlyList<DivePlaceRocks> Rocks => _rocks;
        public float Gap => _gap;
        public float Spread => _spread;
        public Vector2 Distance => _distance;

        public DivePlaceKind(string name, DivePlaceShape shape, string bigRock, DivePlaceRocks[] rocks, float gap,
            Vector2 distance, int count, float countPerExtraPlayer = 0f, float spread = 0f) {
            _spread = spread;
            _name = name;
            _shape = shape;
            _bigRock = bigRock;
            _rocks = rocks;
            _gap = gap;
            _distance = distance;
            _count = count;
            _countPerExtraPlayer = countPerExtraPlayer;
        }

        public int CountFor(int players) =>
            _count + Mathf.FloorToInt(_countPerExtraPlayer * Mathf.Max(players - 2, 0));
    }
}
