using System;
using UnityEngine;

namespace Features.DiveModule {
    // One kind of asteroid by size: how many the field gets and how wide each one is, metres.
    [Serializable]
    public struct DiveAsteroidSizeClass {
        [SerializeField, Min(0)] private int _count;
        [SerializeField, Min(0.1f)] private float _minSize;
        [SerializeField, Min(0.1f)] private float _maxSize;

        public DiveAsteroidSizeClass(int count, float minSize, float maxSize) {
            _count = count;
            _minSize = minSize;
            _maxSize = maxSize;
        }

        public int Count => _count;
        public float MinSize => _minSize;
        public float MaxSize => _maxSize;
    }
}
