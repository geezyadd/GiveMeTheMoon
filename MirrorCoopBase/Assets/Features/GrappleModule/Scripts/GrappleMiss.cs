using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // A shot of the rope that hooks nothing: too far, or into the empty. The rope flies out to its length, hangs and is
    // sucked back, so the player sees it does not reach; every peer sees it. A rope already hooked stays hooked. Looks
    // only: nothing is kept, a late joiner misses nothing.
    public sealed class GrappleMiss : NetworkBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private LineRenderer _line;
        [Tooltip("The limb the rope is drawn from, inside the body (the chest).")]
        [SerializeField] private Transform _drawnBody;

        private GrappleConfiguration _configuration;
        private IRunLog _runLog;
        private float _shotTime = float.NegativeInfinity;
        private Vector3 _direction;
        private float _length;

        // The rope is out: no new shot until it is back.
        public bool IsOut =>
            _configuration != null && Time.time < _shotTime + GrappleMissMotion.Seconds(_configuration);

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, IRunLog runLog) {
            _configuration = configuration;
            _runLog = runLog;
        }

        private void Awake() {
            _line.useWorldSpace = true;
            _line.enabled = false;
        }

        // The owner's peer shows it at once; the others get it through the server.
        public void Shoot(Vector3 direction) {
            float length = Mathf.Min(_grapple.Reach, _configuration.MissMaxLength);
            Show(direction, length);
            CmdShoot(direction, length);
        }

        [Command]
        private void CmdShoot(Vector3 direction, float length) {
            _runLog.Count("rope_misses", connectionToClient);
            if (direction.sqrMagnitude > 0.0001f)
                RpcShoot(direction.normalized, Mathf.Min(length, _configuration.MissMaxLength));
        }

        [ClientRpc(includeOwner = false)]
        private void RpcShoot(Vector3 direction, float length) =>
            Show(direction, length);

        private void Show(Vector3 direction, float length) {
            _direction = direction;
            _length = length;
            _shotTime = Time.time;
        }

        private void LateUpdate() {
            _line.enabled = IsOut;
            if (_line.enabled == false)
                return;

            float age = Time.time - _shotTime;
            float extent = GrappleMissMotion.Extent(_configuration, age);
            float back = GrappleMissMotion.BackShare(_configuration, age);
            Vector3 origin = _drawnBody.position;
            Vector3 end = origin + _direction * (_length * extent);
            Vector3 sagDirection = GrappleLineShape.SagDirection(_direction, 0f);
            Vector3 waveDirection = Vector3.Cross(_direction, sagDirection);
            float hanging = Mathf.Clamp01(age / (_configuration.MissFlySeconds + _configuration.MissHangSeconds));
            float sag = Mathf.Min(_length * _configuration.MissSagShare, _configuration.MissMaxSag) * hanging * extent;
            float wave = _configuration.MissBackWave * Mathf.Sin(back * Mathf.PI);
            float phase = age * _configuration.LineWaveFrequency * 2f * Mathf.PI;

            int count = _configuration.LinePoints;
            if (_line.positionCount != count)
                _line.positionCount = count;

            for (int i = 0; i < count; i++)
                _line.SetPosition(i, GrappleLineShape.Point(origin, end, (float)i / (count - 1), sagDirection, sag,
                    waveDirection, wave, _configuration.LineWaveBends, phase));
        }
    }
}
