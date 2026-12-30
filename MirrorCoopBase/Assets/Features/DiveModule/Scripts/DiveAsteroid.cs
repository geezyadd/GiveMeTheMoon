using Features.DiveModule.Pooling;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // A loose rock floating around the platform. Its size class (small, medium, large) sets its mass, the same for
    // every rock of the class whatever its width, and how fast its drift and spin die down off the platforms. The
    // server sets the class before the spawn, which carries it to every peer, so every peer has the same mass (a
    // rope's pull uses it on the puller's peer too). Its OverboardDriftBody makes it fall on a platform and drift
    // weightless off it, like an item. The server simulates it; clients see it by its network body. While no rope
    // holds it, the server keeps it turning slowly around a random axis (its idle spin); a rope on it (the grapple
    // calls ServerHoldSpin / ServerReleaseSpin) stops that, and the drift's spin damping calms it.
    public sealed class DiveAsteroid : NetworkBehaviour, IDiveRockPart {
        // A push older than this is not made up for in full.
        private const float MOST_LAG_SECONDS = 0.3f;

        [SerializeField] private Rigidbody _body;
        [SerializeField] private OverboardDriftBody _driftBody;

        [SyncVar] private int _sizeClass;

        private DiveAsteroidFieldConfiguration _configuration;
        private Vector3 _idleSpin;
        private int _spinHolds;
        private DiveRockBodyStart _bodyStart;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        private void Awake() =>
            _bodyStart = new DiveRockBodyStart(_body);

        public void ResetToNew() {
            _bodyStart.PutBack(_body);
            _spinHolds = 0;
            enabled = true;
        }

        // Server: a rope holds the rock.
        public bool IsSpinHeld => _spinHolds > 0;

        public int SizeClassIndex => _sizeClass;
        // Server: which of the size class's prefabs the rock was made from.
        public int ServerShapeIndex { get; private set; }

        [Server]
        public void ServerSetKind(int sizeClass, int shapeIndex) {
            _sizeClass = sizeClass;
            ServerShapeIndex = shapeIndex;
        }

        public override void OnStartServer() {
            float speed = Random.Range(_configuration.MinIdleSpinDegreesPerSecond, _configuration.MaxIdleSpinDegreesPerSecond);
            _idleSpin = Random.onUnitSphere * (speed * Mathf.Deg2Rad);
            if (TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            _body.mass = sizeClass.Mass;
            _driftBody.SetDriftDamping(sizeClass.DriftLinearDamping, sizeClass.DriftAngularDamping);
        }

        // A rope took hold of the rock: its idle spin stops until every rope on it let go.
        [Server]
        public void ServerHoldSpin() =>
            _spinHolds++;

        [Server]
        public void ServerReleaseSpin() =>
            _spinHolds = Mathf.Max(_spinHolds - 1, 0);

        // Something fast knocked it away this long ago: it is already that far on its way. It flies off as easily as any
        // loose rock, however hard its kind is to move.
        [Server]
        public void ServerPush(Vector3 velocity, Vector3 spin, float secondsAgo) {
            if (_body.isKinematic)
                return;

            _driftBody.SetDriftDamping(_configuration.PushedDriftDamping, _driftBody.DriftAngularDamping);
            // It drifts already and got its damping as it began to.
            if (_body.useGravity == false)
                _body.linearDamping = _configuration.PushedDriftDamping;

            Vector3 way = velocity * Mathf.Clamp(secondsAgo, 0f, MOST_LAG_SECONDS);
            bool isFree = way == Vector3.zero || _body.SweepTest(way.normalized, out _, way.magnitude, QueryTriggerInteraction.Ignore) == false;
            if (isFree)
                _body.position += way;
            _body.linearVelocity = velocity;
            _body.angularVelocity = spin;
        }

        private void FixedUpdate() {
            if (isServer == false || _spinHolds > 0 || _body.isKinematic)
                return;

            float step = _configuration.IdleSpinRecovery * Mathf.Deg2Rad * Time.fixedDeltaTime;
            _body.angularVelocity = Vector3.MoveTowards(_body.angularVelocity, _idleSpin, step);
        }

        public override void OnStartClient() {
            // Only the server turns the rock.
            if (isServer == false)
                enabled = false;
            if (TryGetSizeClass(out DiveAsteroidSizeClass sizeClass))
                _body.mass = sizeClass.Mass;
        }

        public bool TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) {
            DiveAsteroidSizeClass[] classes = _configuration.SizeClasses;
            bool isKnown = _sizeClass >= 0 && _sizeClass < classes.Length;
            sizeClass = isKnown ? classes[_sizeClass] : default;
            return isKnown;
        }
    }
}
