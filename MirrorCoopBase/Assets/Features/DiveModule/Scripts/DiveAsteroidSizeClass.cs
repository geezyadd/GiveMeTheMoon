using System;
using UnityEngine;

namespace Features.DiveModule {
    // One kind of asteroid by size (small, medium, large): how many the field gets, how wide each one is, metres, and
    // how it moves on a rope: one mass for every rock of the kind whatever its width, and how fast its drift and spin
    // die down off the platforms. A kind can also fall apart when it breaks: into smaller rocks of another kind and
    // loose crystals.
    [Serializable]
    public struct DiveAsteroidSizeClass {
        [Tooltip("A name to tell the kinds apart in the inspector: small, medium, large.")]
        [SerializeField] private string _name;
        [SerializeField, Min(0)] private int _count;
        [SerializeField, Min(0.1f)] private float _minSize;
        [SerializeField, Min(0.1f)] private float _maxSize;
        [Tooltip("Where in the field the kind lies, as shares of the way from its inner radius (0) to its outer (1): evenly " +
            "over the range in the chains, mostly in its middle between them. Ranges of two kinds may overlap.")]
        [SerializeField] private Vector2 _distanceShare;
        [Tooltip("The kind lies in the chains that lead out of the platform; off: scattered to all sides between them.")]
        [SerializeField] private bool _isInChains;
        [Tooltip("The mass of every rock of this kind, kg, whatever its width. The player's body weighs about 305.")]
        [SerializeField, Min(1f)] private float _mass;
        [Tooltip("How fast the rock's drift dies down off the platforms (the rigidbody's linear damping there).")]
        [SerializeField, Min(0f)] private float _driftLinearDamping;
        [Tooltip("How fast the rock's spin dies down off the platforms (the rigidbody's angular damping there).")]
        [SerializeField, Min(0f)] private float _driftAngularDamping;
        [Tooltip("The health of every rock of this kind, whatever its width. The drill does 10 a second (10 bites " +
            "of 1) before its upgrades, so 30 breaks in 3 s of drilling. 0: by width (the field's Health Per Meter).")]
        [SerializeField, Min(0f)] private float _health;
        [Tooltip("The health of a rock of this kind that fell out of a bigger one: it has no veins to break it by. 0: the same Health.")]
        [SerializeField, Min(0f)] private float _healthWithoutVeins;
        [Tooltip("The name of the kind a broken rock falls apart into; empty: it leaves no smaller rocks.")]
        [SerializeField] private string _shardClassName;
        [Tooltip("How many smaller rocks a broken rock falls apart into.")]
        [SerializeField, Min(0)] private int _shardCount;
        [Tooltip("How many crystals fall out of a broken rock.")]
        [SerializeField, Min(0)] private int _crystalCount;
        [Tooltip("How long a crystal out of this rock is, metres: a random length in this range.")]
        [SerializeField] private Vector2 _crystalLength;
        [Tooltip("What the trader pays for one crystal out of this rock.")]
        [SerializeField, Min(0)] private int _crystalPrice;

        [Tooltip("How many veins glow on the rock, unless it fell out of a bigger one: hitting one breaks it much faster (DiveRockVeinConfiguration). 0: none.")]
        [SerializeField, Min(0)] private int _veinCount;
        [Tooltip("The health of one vein: this much damage uses it up and opens it, and hits there are plain ones from then on. The drill does 10 a second before its upgrades.")]
        [SerializeField, Min(0f)] private float _veinHealth;
        [Tooltip("The damage the rock takes while one vein is drilled open, spread evenly over Vein Health: each hit does this / Vein Health times its own damage. If all the veins together do less than Health, the rest is broken on the plain stone.")]
        [SerializeField, Min(0f)] private float _veinDamage;
        [Tooltip("What the crew learns from breaking one: experience opens the shop's stock (DiveProgress).")]
        [SerializeField, Min(0)] private int _experience;
        [Tooltip("A grey anchor nothing breaks: it only hangs there for the rope (field's Unbreakable Color).")]
        [SerializeField] private bool _isUnbreakable;

        public DiveAsteroidSizeClass(int count, float minSize, float maxSize) :
            this(count, minSize, maxSize, new Vector2(0f, 1f)) { }

        public DiveAsteroidSizeClass(int count, float minSize, float maxSize, Vector2 distanceShare) :
            this(string.Empty, count, minSize, maxSize, 1f, 0f, 0f) =>
            _distanceShare = distanceShare;

        public DiveAsteroidSizeClass(int count, float minSize, float maxSize, Vector2 distanceShare, bool isInChains) :
            this(count, minSize, maxSize, distanceShare) =>
            _isInChains = isInChains;

        public DiveAsteroidSizeClass(string name, int count, float minSize, float maxSize, float mass,
            float driftLinearDamping, float driftAngularDamping) {
            _name = name;
            _count = count;
            _minSize = minSize;
            _maxSize = maxSize;
            _distanceShare = new Vector2(0f, 1f);
            _isInChains = false;
            _mass = mass;
            _driftLinearDamping = driftLinearDamping;
            _driftAngularDamping = driftAngularDamping;
            _health = 0f;
            _healthWithoutVeins = 0f;
            _shardClassName = string.Empty;
            _shardCount = 0;
            _crystalCount = 0;
            _crystalLength = Vector2.zero;
            _crystalPrice = 0;
            _veinCount = 0;
            _veinHealth = 0f;
            _veinDamage = 0f;
            _experience = 0;
            _isUnbreakable = false;
        }

        public string Name => _name;
        public int Count => _count;
        public float MinSize => _minSize;
        public float MaxSize => _maxSize;
        public Vector2 DistanceShare => _distanceShare;
        public bool IsInChains => _isInChains;
        public float Mass => _mass;
        public float DriftLinearDamping => _driftLinearDamping;
        public float DriftAngularDamping => _driftAngularDamping;
        public float Health => _health;
        public float HealthWithoutVeins => _healthWithoutVeins;
        public string ShardClassName => _shardClassName;
        public int ShardCount => _shardCount;
        public int CrystalCount => _crystalCount;
        public Vector2 CrystalLength => _crystalLength;
        public int CrystalPrice => _crystalPrice;
        public int VeinCount => _veinCount;
        public float VeinHealth => _veinHealth;
        public float VeinDamage => _veinDamage;
        public int Experience => _experience;
        public bool IsUnbreakable => _isUnbreakable;
    }
}
