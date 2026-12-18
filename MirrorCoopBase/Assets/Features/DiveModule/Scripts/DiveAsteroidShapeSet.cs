using System;
using UnityEngine;

namespace Features.DiveModule {
    // The rock prefabs of one size class that has its own look (a crystal rock's tier).
    [Serializable]
    public struct DiveAsteroidShapeSet {
        [Tooltip("The name of the size class in the field configuration.")]
        [SerializeField] private string _sizeClassName;
        [SerializeField] private DiveAsteroid[] _shapes;

        public string SizeClassName => _sizeClassName;
        public DiveAsteroid[] Shapes => _shapes;
    }
}
