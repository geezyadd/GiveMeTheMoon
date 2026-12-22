using System.Collections;
using System.Collections.Generic;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Binding {
    // The binding bomb's grip on the rocks: when its pulling wave goes off (an explosion preset that pulls in), ropes
    // reach from the centre to every breakable rock around on every peer, they jerk the rocks together (DiveBindingTug),
    // and each takes the slam's damage on the server.
    public sealed class DiveBindingGrip : NetworkBehaviour {
        [Tooltip("The explosion the binding bomb sets off; only this one grips.")]
        [SerializeField] private ExplosionPreset _bindingPreset;
        [Tooltip("A rope drawn from the centre to one gripped rock (DiveBindingRope).")]
        [SerializeField] private DiveBindingRope _ropePrefab;
        [Tooltip("The damage each gripped rock takes when they slam together.")]
        [SerializeField, Min(0f)] private float _slamDamage = 150f;
        [Tooltip("The ropes reach the rocks and go taut for this long before the jerk, seconds.")]
        [SerializeField, Min(0f)] private float _tautSeconds = 0.12f;
        [Tooltip("The jerk brings every rock in within this time, seconds.")]
        [SerializeField, Min(0.05f)] private float _tugSeconds = 0.4f;
        [Tooltip("Then the rocks are held pressed together for this long before they take the damage, seconds.")]
        [SerializeField, Min(0f)] private float _squeezeSeconds = 0.12f;
        [Tooltip("No rock is jerked faster than this, m/s.")]
        [SerializeField, Min(1f)] private float _maxTugSpeed = 70f;

        private readonly List<DiveAsteroidHealth> _gripped = new();
        private IExplosionService _explosions;
        private DiveRockRegistry _rocks;
        private FarRocks.DiveFarRockWaker _farRocks;

        [Inject]
        private void InjectDependencies(IExplosionService explosions, DiveRockRegistry rocks,
            FarRocks.DiveFarRockWaker farRocks) {
            _farRocks = farRocks;
            _explosions = explosions;
            _rocks = rocks;
        }

        public override void OnStartServer() =>
            _explosions.ServerExploded += OnServerExploded;

        public override void OnStopServer() =>
            _explosions.ServerExploded -= OnServerExploded;

        private void OnServerExploded(Vector3 center, ExplosionPreset preset) {
            if (preset != _bindingPreset)
                return;

            _farRocks.ServerKeepAwake(center, preset.Radius, _tautSeconds + _tugSeconds + _squeezeSeconds + 1f);
            List<DiveAsteroidHealth> gripped = new();
            DiveBindingRule.CollectInReach(_rocks.Rocks, center, preset.Radius, gripped);
            if (gripped.Count == 0)
                return;

            uint[] ids = new uint[gripped.Count];
            for (int i = 0; i < gripped.Count; i++)
                ids[i] = gripped[i].netId;

            RpcShowRopes(center, ids);
            StartCoroutine(SlamLater(center, gripped));
        }

        // The ropes go taut, then jerk every rock in at once and hold them pressed together for a moment. The rocks are the
        // server's bodies and their drift dies down fast, so the server leads them the whole way.
        private IEnumerator SlamLater(Vector3 center, List<DiveAsteroidHealth> gripped) {
            yield return new WaitForSeconds(_tautSeconds);
            Vector3[] firstOffsets = new Vector3[gripped.Count];
            for (int i = 0; i < gripped.Count; i++)
                if (gripped[i] != null)
                    firstOffsets[i] = gripped[i].transform.position - center;

            WaitForFixedUpdate step = new();
            for (float t = 0f; t < _tugSeconds + _squeezeSeconds; t += Time.fixedDeltaTime) {
                for (int i = 0; i < gripped.Count; i++)
                    if (gripped[i] != null && gripped[i].TryGetComponent(out Rigidbody body) && body.isKinematic == false)
                        body.linearVelocity = DiveBindingTug.VelocityAt(firstOffsets[i], body.position - center, t, _tugSeconds, _maxTugSpeed);

                yield return step;
            }

            for (int i = 0; i < gripped.Count; i++) {
                DiveAsteroidHealth rock = gripped[i];
                if (rock == null || rock.IsAlive == false)
                    continue;

                Vector3 point = rock.transform.position;
                rock.ServerReceiveHit(new WeaponHit(rock.TargetId, point, (center - point).normalized, _slamDamage,
                    default, "binding-bomb"));
            }
        }

        [ClientRpc]
        private void RpcShowRopes(Vector3 center, uint[] rocks) {
            for (int i = 0; i < rocks.Length; i++) {
                if (NetworkClient.spawned.TryGetValue(rocks[i], out NetworkIdentity rock) == false)
                    continue;

                Instantiate(_ropePrefab, center, Quaternion.identity).Hold(center, rock.transform, _tautSeconds, _tautSeconds + _tugSeconds + _squeezeSeconds);
            }
        }
    }
}
