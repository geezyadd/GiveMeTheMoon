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
    // reach from the centre to every breakable rock around on every peer, the wave drags the rocks together, and a moment
    // later each takes the slam's damage on the server.
    public sealed class DiveBindingGrip : NetworkBehaviour {
        [Tooltip("The explosion the binding bomb sets off; only this one grips.")]
        [SerializeField] private ExplosionPreset _bindingPreset;
        [Tooltip("A rope drawn from the centre to one gripped rock (DiveBindingRope).")]
        [SerializeField] private DiveBindingRope _ropePrefab;
        [Tooltip("The damage each gripped rock takes when they slam together.")]
        [SerializeField, Min(0f)] private float _slamDamage = 150f;
        [Tooltip("How long after the grip the rocks slam, seconds.")]
        [SerializeField, Min(0f)] private float _slamDelaySeconds = 0.6f;
        [Tooltip("How long the ropes are seen, seconds.")]
        [SerializeField, Min(0.05f)] private float _ropeSeconds = 0.8f;

        private readonly List<DiveAsteroidHealth> _gripped = new();
        private IExplosionService _explosions;
        private DiveRockRegistry _rocks;

        [Inject]
        private void InjectDependencies(IExplosionService explosions, DiveRockRegistry rocks) {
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

        // The rocks are the server's bodies and their drift dies down fast, so the server throws them at the centre
        // to arrive just as they slam.
        private IEnumerator SlamLater(Vector3 center, List<DiveAsteroidHealth> gripped) {
            for (int i = 0; i < gripped.Count; i++)
                if (gripped[i].TryGetComponent(out Rigidbody body) && body.isKinematic == false)
                    body.linearVelocity = (center - body.position) / Mathf.Max(_slamDelaySeconds, 0.1f);

            yield return new WaitForSeconds(_slamDelaySeconds);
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

                Instantiate(_ropePrefab, center, Quaternion.identity).Hold(center, rock.transform, _ropeSeconds);
            }
        }
    }
}
