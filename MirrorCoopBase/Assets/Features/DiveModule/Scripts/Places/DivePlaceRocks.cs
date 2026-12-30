using System;
using UnityEngine;

namespace Features.DiveModule.Places {
    // So many rocks of one size class in a place.
    [Serializable]
    public struct DivePlaceRocks {
        [Tooltip("The name of the field's size class.")]
        [SerializeField] private string _className;
        [Tooltip("How many, at random in this range, both ends too.")]
        [SerializeField] private Vector2Int _count;

        public string ClassName => _className;
        public Vector2Int Count => _count;

        public DivePlaceRocks(string className, Vector2Int count) {
            _className = className;
            _count = count;
        }
    }
}
