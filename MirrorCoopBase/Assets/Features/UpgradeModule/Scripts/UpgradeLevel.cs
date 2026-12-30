using System;
using UnityEngine;

namespace Features.UpgradeModule {
    // One level of an upgrade: what it costs and what the upgrade is worth with it.
    [Serializable]
    public struct UpgradeLevel {
        [Tooltip("What this level costs; the first level is the one every run starts with, so its price is not used.")]
        [SerializeField, Min(0)] private long _price;
        [SerializeField] private float _value;

        public long Price => _price;
        public float Value => _value;
    }
}
